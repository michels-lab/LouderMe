package com.michelslab.louderme.audio

import org.junit.Assert.assertEquals
import org.junit.Test

class EqualizerStorageResilienceTest {
    @Test
    fun malformedTokensDoNotShiftFrequencyBands() {
        assertEquals(
            listOf(6f, 0f, 3f, 0f, 0f, -10f, 10f),
            EqualizerPresets.fromStoredString(
                "6,not-a-number,3,NaN,Infinity,-20,12",
                EqualizerPreset.CUSTOM,
            ),
        )
        assertEquals(
            listOf(2f, 0f, 4f, 0f, 0f, 0f, 0f),
            EqualizerPresets.fromStoredString("2,,4", EqualizerPreset.BASS),
        )
    }

    @Test
    fun uninitializedStoreKeepsSelectedPresetAndSafeLevels() {
        assertEquals(
            EqualizerPresets.gainsFor(EqualizerPreset.DIALOGUE),
            EqualizerPresets.fromStoredString(null, EqualizerPreset.DIALOGUE),
        )
        assertEquals(
            listOf(0f, 0f, 0f, 0f, 0f, 0f, 0f),
            EqualizerPresets.sanitize(
                listOf(Float.NaN, Float.POSITIVE_INFINITY, Float.NEGATIVE_INFINITY),
            ),
        )
    }
    @Test fun malformedPreferenceTypesDisableRatherThanCrashOrRestoreGain() {
        for (values in listOf<Map<String, Any>>(
            mapOf("enabled" to "true", "preset" to "DEEP_BASS"),
            mapOf("enabled" to true, "gains_db" to 999),
            mapOf("enabled" to true, "preset" to "unknown")
        )) {
            val recovered = EqualizerStateStore.decode(values)
            org.junit.Assert.assertFalse(recovered.enabled)
            assertEquals(EqualizerPreset.FLAT, recovered.preset)
            assertEquals(List(7) { 0f }, recovered.gainsDb)
            assertEquals(EqualizerStatus.DISABLED, recovered.status)
        }
        val valid = EqualizerStateStore.decode(mapOf("enabled" to true, "preset" to "BASS"))
        org.junit.Assert.assertTrue(valid.enabled)
        assertEquals(EqualizerPresets.gainsFor(EqualizerPreset.BASS), valid.gainsDb)
    }
}
