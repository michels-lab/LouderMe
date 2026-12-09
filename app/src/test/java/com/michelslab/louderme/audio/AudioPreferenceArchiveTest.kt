package com.michelslab.louderme.audio

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.File
import java.io.IOException
import java.nio.file.Files
import java.security.MessageDigest

class AudioPreferenceArchiveTest {
    private val eq = SavedEqualizer(EqualizerPreset.CUSTOM, listOf(-10f, -4.5f, -0.0f, 0.5f, 3f, 5f, 10f))
    private fun signed(body: String): ByteArray {
        val bytes = body.toByteArray(Charsets.US_ASCII)
        val hash = MessageDigest.getInstance("SHA-256").digest(bytes)
            .joinToString("") { "%02x".format(it.toInt() and 255) }
        return (body + "sha256=" + hash + "\n").toByteArray(Charsets.US_ASCII)
    }

    @Test fun roundTripAndStrictKinds() {
        for (gain in listOf(100, 150, 275, 300)) {
            val value = PortableAudioSettings(gain, eq)
            assertEquals(value, AudioPreferenceArchive.decodePortable(AudioPreferenceArchive.encodePortable(value)))
            assertEquals(gain, AudioPreferenceArchive.decodeBoost(AudioPreferenceArchive.encodeBoost(gain)))
        }
        assertEquals(eq, AudioPreferenceArchive.decodeEq(AudioPreferenceArchive.encodeEq(eq)))
        assertThrows(IllegalArgumentException::class.java) {
            AudioPreferenceArchive.decodePortable(AudioPreferenceArchive.encodeBoost(300))
        }
        // C# produces integral floats without .0; this is a cross-platform wire fixture.
        val cross = signed("LOUDERME-AUDIO-PREFERENCES/1/PORTABLE\n275\nCUSTOM\n-10,-4.5,-0,0.5,3,5,10\n")
        assertEquals(PortableAudioSettings(275, eq), AudioPreferenceArchive.decodePortable(cross))
    }

    @Test fun rejectsEvenCorrectlyHashedMalformedOrForeignRecords() {
        val prefix = "LOUDERME-AUDIO-PREFERENCES/1/PORTABLE\n"
        val cases = listOf(
            "FOAMLENS-AUDIO-PREFERENCES/1/PORTABLE\n300\nFLAT\n0,0,0,0,0,0,0\n",
            "LOUDERME-AUDIO-PREFERENCES/2/PORTABLE\n300\nFLAT\n0,0,0,0,0,0,0\n",
            prefix + "301\nFLAT\n0,0,0,0,0,0,0\n",
            prefix + "099\nFLAT\n0,0,0,0,0,0,0\n",
            prefix + "300\nUNKNOWN\n0,0,0,0,0,0,0\n",
            prefix + "300\nCUSTOM\n0,0,0,0,0,0\n",
            prefix + "300\nCUSTOM\n0,NaN,0,0,0,0,0\n",
            prefix + "300\nCUSTOM\n0,Infinity,0,0,0,0,0\n",
            prefix + "300\nCUSTOM\n0,11,0,0,0,0,0\n",
            prefix + "300\nCUSTOM\n0,0,0,0,0,0,0,0\n",
            prefix + "300\nCUSTOM\n0,0,0,0,0,0,0\nstatus=ATTACHED\n",
            prefix + "300\nCUSTOM\n0,0,0,0,0,0,0\n../file\n",
        )
        for (body in cases) assertThrows(IllegalArgumentException::class.java) {
            AudioPreferenceArchive.decodePortable(signed(body))
        }
        val encoded = AudioPreferenceArchive.encodePortable(PortableAudioSettings(300, eq))
        val tampered = encoded.clone().also { it[32] = (it[32].toInt() xor 1).toByte() }
        assertThrows(IllegalArgumentException::class.java) { AudioPreferenceArchive.decodePortable(tampered) }
        assertThrows(IllegalArgumentException::class.java) {
            AudioPreferenceArchive.readBounded(ByteArrayInputStream(ByteArray(4097)))
        }
        assertArrayEquals(encoded, AudioPreferenceArchive.readBounded(ByteArrayInputStream(encoded)))
    }

    @Test fun recoveryRotationCorruptionAndInterruptedPublication() {
        val directory = Files.createTempDirectory("louderme-preferences-").toFile()
        try {
            val store = AudioRecoveryGenerations(directory, "boost",
                AudioPreferenceArchive::encodeBoost, AudioPreferenceArchive::decodeBoost)
            val newest = File(directory, "boost-1.pref")
            val older = File(directory, "boost-2.pref")
            assertNull(store.recover())
            store.remember(150)
            assertEquals(150, AudioPreferenceArchive.decodeBoost(older.readBytes()))
            store.remember(300)
            store.remember(275)
            assertEquals(275, store.recover())
            assertEquals(300, AudioPreferenceArchive.decodeBoost(older.readBytes()))
            assertThrows(IOException::class.java) { store.remember(200) { throw IOException("injected") } }
            assertEquals(275, store.recover())
            assertFalse(directory.listFiles()!!.any { it.name.endsWith(".tmp") })
            store.remember(300)
            val broken = "damaged generation".toByteArray()
            newest.writeBytes(broken)
            assertEquals(275, store.recover())
            assertArrayEquals(broken, newest.readBytes())
            store.remember(250)
            assertArrayEquals(broken, File(directory, "boost-1.pref.unreadable").readBytes())
            assertEquals(250, store.recover())
            newest.writeText("another damaged generation")
            assertThrows(IOException::class.java) { store.remember(100) }
            assertEquals("another damaged generation", newest.readText())
            assertEquals(275, store.recover())
            val notDirectory = File(directory, "blocked").apply { writeText("owner file") }
            assertThrows(IOException::class.java) {
                AudioRecoveryGenerations(notDirectory, "boost",
                    AudioPreferenceArchive::encodeBoost, AudioPreferenceArchive::decodeBoost).remember(300)
            }
            assertEquals("owner file", notDirectory.readText())
        } finally { directory.deleteRecursively() }
    }
}
