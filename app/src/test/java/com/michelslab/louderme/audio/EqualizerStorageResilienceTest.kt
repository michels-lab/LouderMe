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
    @Test fun damagedGainPayloadDoesNotAutomaticallyEnableAudio() {
        val invalid = listOf(
            "", "1,2,3", "1,2,3,4,5,6,7,8",
            "1,2,NaN,4,5,6,7", "1,2,Infinity,4,5,6,7",
            "1,2,11,4,5,6,7", "1,2,,4,5,6,7", "1,2,invalid,4,5,6,7",
        )
        for (raw in invalid) {
            val restored = EqualizerStateStore.decode(mapOf(
                "enabled" to true, "preset" to "CUSTOM", "gains_db" to raw))
            org.junit.Assert.assertFalse(restored.enabled)
            assertEquals(EqualizerStatus.DISABLED, restored.status)
            assertEquals(List(7) { 0f }, restored.gainsDb)
        }
        org.junit.Assert.assertFalse(EqualizerStateStore.decode(mapOf(
            "enabled" to true, "preset" to "CUSTOM")).enabled)
        val gains = listOf(-10f, -5f, 0f, 1f, 2f, 5f, 10f)
        val restored = EqualizerStateStore.decode(mapOf(
            "enabled" to true, "preset" to "CUSTOM", "gains_db" to gains.joinToString(",")))
        org.junit.Assert.assertTrue(restored.enabled)
        assertEquals(EqualizerPreset.CUSTOM, restored.preset)
        assertEquals(gains, restored.gainsDb)
        val off = EqualizerStateStore.decode(mapOf(
            "enabled" to false, "preset" to "CUSTOM", "gains_db" to gains.joinToString(",")))
        org.junit.Assert.assertFalse(off.enabled)
        assertEquals(gains, off.gainsDb)
    }
}
