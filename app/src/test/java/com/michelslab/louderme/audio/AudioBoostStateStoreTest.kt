package com.michelslab.louderme.audio

import com.michelslab.louderme.startup.BootResumePolicy
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Test

class AudioBoostStateStoreTest {
    @Test fun validHighGainAndExplicitOffSurviveDecoding() {
        for (level in listOf(275, 300)) {
            val decoded = AudioBoostStateStore.decode(mapOf(
                "status" to "ATTACHED", "percent" to level, "gain_db" to 0f))
            assertEquals(level, decoded.percent)
            assertEquals(BoostLevelPolicy.targetGainDb(level), decoded.gainDb, 0.000001)
            assertEquals(level, BootResumePolicy.percentToRestore(true, decoded))
            assertNull(BootResumePolicy.percentToRestore(false, decoded))
            val off = AudioBoostStateStore.decode(mapOf("status" to "OFF", "percent" to level))
            assertEquals(level, off.percent)
            assertFalse(off.isRunning)
            assertNull(BootResumePolicy.percentToRestore(true, off))
        }
    }

    @Test fun corruptOrMissingRunningGainFailsClosedRatherThanCrashingOrAmplifying() {
        for (bad in listOf<Any>("300", 300L, true, -1, 999)) {
            val decoded = AudioBoostStateStore.decode(mapOf("status" to "ATTACHED", "percent" to bad))
            assertEquals(100, decoded.percent)
            assertEquals(AudioEngineStatus.OFF, decoded.status)
            assertEquals(0.0, decoded.gainDb, 0.000001)
            assertNull(BootResumePolicy.percentToRestore(true, decoded))
        }
        for (status in listOf("STARTING", "ATTACHED", "DEGRADED")) {
            val decoded = AudioBoostStateStore.decode(mapOf("status" to status))
            assertEquals(AudioEngineStatus.OFF, decoded.status)
            assertNull(BootResumePolicy.percentToRestore(true, decoded))
        }
    }

    @Test fun malformedTextDoesNotCrashAndInvalidStatusNeverRevivesBoost() {
        val decoded = AudioBoostStateStore.decode(mapOf(
            "status" to 2, "percent" to 300, "route" to 1,
            "implementation" to true, "message" to 5))
        assertEquals(AudioEngineStatus.OFF, decoded.status)
        assertEquals(300, decoded.percent)
        assertEquals("System output", decoded.outputRoute)
        assertEquals("Not attached", decoded.implementation)
        assertNull(BootResumePolicy.percentToRestore(true, decoded))
        val fresh = AudioBoostStateStore.decode(emptyMap<String, Any>())
        assertEquals(AudioEngineStatus.OFF, fresh.status)
        assertEquals(150, fresh.percent)
        for (status in listOf("ERROR", "UNSUPPORTED")) {
            assertNull(BootResumePolicy.percentToRestore(true,
                AudioBoostStateStore.decode(mapOf("status" to status, "percent" to 300))))
        }
    }
    @Test fun invalidRuntimeWriteNeverBecomesAnActiveMaximumGain() {
        val invalid = AudioBoostStateStore.normalizeForWrite(
            AudioEngineUiState(status = AudioEngineStatus.ATTACHED, percent = 999))
        assertEquals(AudioEngineStatus.OFF, invalid.status)
        assertEquals(100, invalid.percent)
        assertEquals(0.0, invalid.gainDb, 0.0)
        for (level in listOf(275, 300)) {
            val valid = AudioBoostStateStore.normalizeForWrite(
                AudioEngineUiState(status = AudioEngineStatus.ATTACHED, percent = level, gainDb = Double.NaN))
            assertEquals(level, valid.percent)
            assertEquals(AudioEngineStatus.ATTACHED, valid.status)
            assertEquals(BoostLevelPolicy.targetGainDb(level), valid.gainDb, 0.000001)
        }
    }
}
