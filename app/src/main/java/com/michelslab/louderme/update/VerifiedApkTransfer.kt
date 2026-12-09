package com.michelslab.louderme.update

import java.io.File
import java.io.InputStream
import java.io.OutputStream
import java.nio.file.Files
import java.nio.file.StandardCopyOption
import java.security.MessageDigest

internal enum class AutoUpdateAction { INSTALL_IN_PROGRESS, CACHE_READY, DOWNLOAD_NEW }

/** Bounded, exact-byte staging used for both cached APKs and installer sessions. */
internal object VerifiedApkTransfer {
    const val MAX_BYTES = 256L * 1024 * 1024
    private val owned = Regex("louderme-update-[1-9][0-9]*-[a-f0-9]{64}\\.apk")

    fun cacheName(versionCode: Long, sha256: String): String {
        require(versionCode > 0 && sha256.matches(Regex("[a-fA-F0-9]{64}")))
        return "louderme-update-$versionCode-${sha256.lowercase(java.util.Locale.ROOT)}.apk"
    }

    fun isOwnedCacheName(name: String): Boolean =
        name == "louderme-update.apk" || owned.matches(name)

    // Activity recreation is not authorization to reopen the same installer.
    fun autoAction(cacheVerified: Boolean, sessionPending: Boolean): AutoUpdateAction =
        when {
            sessionPending -> AutoUpdateAction.INSTALL_IN_PROGRESS
            cacheVerified -> AutoUpdateAction.CACHE_READY
            else -> AutoUpdateAction.DOWNLOAD_NEW
        }

    fun sameCurrentSigners(installed: Set<String>, candidate: Set<String>): Boolean =
        installed.isNotEmpty() && installed == candidate

    fun copyChecked(input: InputStream, output: OutputStream, declared: Long,
                    sha256: String, checkActive: () -> Unit, progress: (Int) -> Unit) {
        require(declared == -1L || declared in 1..MAX_BYTES) { "Invalid APK length." }
        require(sha256.matches(Regex("[a-fA-F0-9]{64}"))) { "Invalid APK digest." }
        val digest = MessageDigest.getInstance("SHA-256")
        val buffer = ByteArray(64 * 1024)
        var copied = 0L
        var last = -1
        while (true) {
            checkActive()
            val n = input.read(buffer)
            if (n < 0) break
            require(n > 0 && copied + n <= MAX_BYTES && (declared < 0 || copied + n <= declared)) {
                "APK exceeds safe or declared byte count."
            }
            output.write(buffer, 0, n)
            digest.update(buffer, 0, n)
            copied += n
            if (declared > 0) {
                val percent = (copied * 100 / declared).toInt().coerceAtMost(99)
                if (percent != last) { last = percent; progress(percent) }
            }
        }
        require(copied > 0 && (declared < 0 || copied == declared)) { "Empty or truncated APK." }
        require(digest.digest().joinToString("") { "%02x".format(it) }.equals(sha256, true)) {
            "APK checksum mismatch."
        }
        checkActive()
    }

    fun save(input: InputStream, target: File, declared: Long, sha256: String,
             checkActive: () -> Unit, progress: (Int) -> Unit, verify: (File) -> Unit) {
        val stage = File.createTempFile("louderme-", ".apk", requireNotNull(target.parentFile))
        try {
            stage.outputStream().use { output ->
                copyChecked(input, output, declared, sha256, checkActive, progress)
                output.fd.sync()
            }
            verify(stage)
            checkActive()
            // No fallback to a non-atomic copy that would truncate prior verified bytes.
            Files.move(stage.toPath(), target.toPath(), StandardCopyOption.ATOMIC_MOVE,
                StandardCopyOption.REPLACE_EXISTING)
            progress(100)
        } finally {
            stage.delete()
        }
    }
}
