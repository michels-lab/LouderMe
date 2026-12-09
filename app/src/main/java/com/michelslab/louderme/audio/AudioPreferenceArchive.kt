package com.michelslab.louderme.audio

import java.io.InputStream
import java.nio.charset.StandardCharsets
import java.security.MessageDigest

/** Portable settings only: never runtime attachment, boot consent, route IDs or audio. */
internal data class PortableAudioSettings(val percent: Int, val eq: SavedEqualizer)
internal data class SavedEqualizer(val preset: EqualizerPreset, val gains: List<Float>)

internal object AudioPreferenceArchive {
    const val MAX_BYTES = 4096
    private const val MAGIC = "LOUDERME-AUDIO-PREFERENCES/1/"
    private val number = Regex("-?(?:0|[1-9][0-9]*)(?:\\.[0-9]+)?(?:[eE][+-]?[0-9]+)?")
    private val digestPattern = Regex("[0-9a-f]{64}")

    fun readBounded(input: InputStream, limit: Int = MAX_BYTES): ByteArray {
        val out = java.io.ByteArrayOutputStream()
        val buffer = ByteArray(1024)
        while (true) {
            val n = input.read(buffer)
            if (n < 0) break
            require(n > 0 && out.size() + n <= limit) { "Invalid or oversized preference file" }
            out.write(buffer, 0, n)
        }
        return out.toByteArray()
    }

    private fun hash(bytes: ByteArray): String =
        MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") {
            "%02x".format(java.util.Locale.ROOT, it.toInt() and 255)
        }

    private fun encode(kind: String, fields: List<String>): ByteArray {
        val body = (listOf(MAGIC + kind) + fields).joinToString("\n", postfix = "\n")
        val bytes = body.toByteArray(StandardCharsets.US_ASCII)
        return (body + "sha256=" + hash(bytes) + "\n").toByteArray(StandardCharsets.US_ASCII)
    }

    private fun decode(bytes: ByteArray, kind: String, fields: Int): List<String> {
        require(bytes.size in 1..MAX_BYTES && bytes.all { b ->
            val v = b.toInt() and 255
            v == 10 || v in 32..126
        }) { "Invalid preference file encoding or size" }
        val lines = bytes.toString(StandardCharsets.US_ASCII).split('\n')
        require(lines.size == fields + 3 && lines.last().isEmpty() &&
            lines.first() == MAGIC + kind) { "Wrong product, version, record type or field count" }
        val checksum = lines[lines.lastIndex - 1]
        require(checksum.startsWith("sha256=") && digestPattern.matches(checksum.substring(7)))
        val body = lines.take(lines.size - 2).joinToString("\n", postfix = "\n")
        require(hash(body.toByteArray(StandardCharsets.US_ASCII)) == checksum.substring(7)) {
            "Preference checksum mismatch"
        }
        return lines.subList(1, lines.size - 2)
    }

    fun percent(raw: String): Int {
        require(Regex("[1-3][0-9]{2}").matches(raw))
        return raw.toInt().also { require(it in 100..300) }
    }

    fun equalizer(preset: String, raw: String): SavedEqualizer {
        val selected = EqualizerPreset.valueOf(preset)
        val tokens = raw.split(',')
        require(tokens.size == 7)
        val gains = tokens.map {
            require(number.matches(it))
            it.toFloat().also { v -> require(v.isFinite() && v in -10f..10f) }
        }
        return SavedEqualizer(selected, gains)
    }

    private fun eqFields(eq: SavedEqualizer): List<String> {
        val raw = eq.gains.joinToString(",")
        equalizer(eq.preset.name, raw)
        return listOf(eq.preset.name, raw)
    }

    fun encodeBoost(value: Int): ByteArray = encode("BOOST", listOf(percent(value.toString()).toString()))
    fun decodeBoost(bytes: ByteArray): Int = percent(decode(bytes, "BOOST", 1).single())
    fun encodeEq(value: SavedEqualizer): ByteArray = encode("EQ", eqFields(value))
    fun decodeEq(bytes: ByteArray): SavedEqualizer = decode(bytes, "EQ", 2).let {
        equalizer(it[0], it[1])
    }
    fun encodePortable(value: PortableAudioSettings): ByteArray =
        encode("PORTABLE", listOf(percent(value.percent.toString()).toString()) + eqFields(value.eq))
    fun decodePortable(bytes: ByteArray): PortableAudioSettings = decode(bytes, "PORTABLE", 3).let {
        PortableAudioSettings(percent(it[0]), equalizer(it[1], it[2]))
    }
}
