package com.michelslab.louderme.audio

import java.io.File
import java.io.IOException
import java.nio.channels.FileChannel
import java.nio.file.Files
import java.nio.file.StandardCopyOption
import java.nio.file.StandardOpenOption
import java.nio.ByteBuffer

/** Two bounded generations of previously committed selections, not a second primary store. */
internal class AudioRecoveryGenerations<T>(
    private val directory: File,
    private val key: String,
    private val encode: (T) -> ByteArray,
    private val decode: (ByteArray) -> T,
) {
    private fun file(generation: Int) = File(directory, "$key-$generation.pref")
    fun exists(): Boolean = AtomicPreferenceFile.present(file(1)) || AtomicPreferenceFile.present(file(2))

    private fun read(file: File): T? = runCatching {
        AtomicPreferenceFile.read(file)?.let(decode)
    }.getOrNull()

    fun recover(): T? = read(file(1)) ?: read(file(2))

    /** Only called under the normal stores' shared process lock for committed selections. */
    fun remember(value: T, beforeCommitForTest: (() -> Unit)? = null) {
        val bytes = encode(value)
        check(decode(bytes) == value)
        val first = file(1)
        val second = file(2)
        val recent = read(first)
        if (recent == value) {
            // The first commit seeds both slots; distinct later commits rotate.
            if (read(second) == null) {
                if (AtomicPreferenceFile.present(second)) AtomicPreferenceFile.preserve(second)
                AtomicPreferenceFile.publish(second, bytes)
            }
            return
        }
        // Protect incompatible/corrupt generations rather than silently dropping them.
        if (AtomicPreferenceFile.present(first) && recent == null) AtomicPreferenceFile.preserve(first)
        val older = read(second)
        if (AtomicPreferenceFile.present(second) && older == null) AtomicPreferenceFile.preserve(second)
        // Stage/flush and validate the new bytes before rotating any old copy.
        val stage = AtomicPreferenceFile.stage(first, bytes)
        try {
            if (recent != null) AtomicPreferenceFile.publish(second, encode(recent))
            else if (older == null) AtomicPreferenceFile.publish(second, bytes)
            beforeCommitForTest?.invoke()
            AtomicPreferenceFile.commit(stage, first)
        } finally {
            stage.delete()
        }
    }
}

internal object AtomicPreferenceFile {
    private const val EVIDENCE_LIMIT = 64 * 1024

    fun present(file: File): Boolean =
        !Files.notExists(file.toPath(), java.nio.file.LinkOption.NOFOLLOW_LINKS)

    fun read(file: File, limit: Int = AudioPreferenceArchive.MAX_BYTES): ByteArray? {
        val path = file.toPath()
        if (Files.notExists(path, java.nio.file.LinkOption.NOFOLLOW_LINKS)) return null
        if (!Files.isRegularFile(path, java.nio.file.LinkOption.NOFOLLOW_LINKS))
            throw IOException("Not an ordinary preference file")
        return Files.newInputStream(path).use { AudioPreferenceArchive.readBounded(it, limit) }
    }

    fun stage(target: File, bytes: ByteArray): File {
        val directory = target.parentFile ?: throw IOException("No preference directory")
        if (!directory.isDirectory && !directory.mkdirs())
            throw IOException("Cannot create private preference directory")
        val temp = File.createTempFile(".louderme-pref-", ".tmp", directory)
        try {
            FileChannel.open(temp.toPath(), StandardOpenOption.WRITE).use { channel ->
                val source = ByteBuffer.wrap(bytes)
                while (source.hasRemaining()) {
                    if (channel.write(source) <= 0) throw IOException("Incomplete preference write")
                }
                channel.force(true)
            }
            if (!read(temp, EVIDENCE_LIMIT)!!.contentEquals(bytes))
                throw IOException("Preference staging mismatch")
            return temp
        } catch (e: Exception) {
            temp.delete()
            throw e
        }
    }

    fun commit(stage: File, target: File) {
        if (Files.isSymbolicLink(target.toPath())) throw IOException("Invalid preference target")
        Files.move(stage.toPath(), target.toPath(), StandardCopyOption.ATOMIC_MOVE,
            StandardCopyOption.REPLACE_EXISTING)
    }

    fun publish(target: File, bytes: ByteArray) {
        val temp = stage(target, bytes)
        try { commit(temp, target) } finally { temp.delete() }
    }

    /** Bounded evidence: never overwrite a different damaged original. */
    fun preserve(file: File, evidence: File = File(file.parentFile, file.name + ".unreadable")) {
        val raw = read(file, EVIDENCE_LIMIT) ?: return
        val prior = read(evidence, EVIDENCE_LIMIT)
        if (prior == null) publish(evidence, raw)
        else if (!prior.contentEquals(raw)) throw IOException("Different damaged preferences retained")
    }
}
