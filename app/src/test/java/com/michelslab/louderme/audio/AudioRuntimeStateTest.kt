package com.michelslab.louderme.audio

import org.junit.Assert.*
import org.junit.Test

class AudioRuntimeStateTest {
    @Test fun savedActiveStateNeverProvesLiveAttachment() {
        for (status in listOf(AudioEngineStatus.STARTING, AudioEngineStatus.ATTACHED, AudioEngineStatus.DEGRADED)) {
            val saved = AudioEngineUiState(status = status, percent = 300)
            val display = AudioRuntimeState.displayBoost(saved, null)
            assertFalse(display.isRunning)
            assertEquals(300, display.percent)
            assertTrue(saved.isRunning) // restore intent is unchanged
            assertEquals(saved, AudioRuntimeState.displayBoost(saved, saved))
        }
    }

    @Test fun stoppedBoostInvalidatesOldEqualizerAttachment() {
        val saved = EqualizerUiState(enabled = true)
        val live = saved.copy(status = EqualizerStatus.APPLYING)
        val off = AudioEngineUiState()
        val attached = off.copy(status = AudioEngineStatus.ATTACHED)
        assertEquals(EqualizerStatus.READY, AudioRuntimeState.displayEqualizer(saved, live, off).status)
        assertEquals(EqualizerStatus.APPLYING, AudioRuntimeState.displayEqualizer(saved, live, attached).status)
        assertEquals(EqualizerStatus.DISABLED, AudioRuntimeState.displayEqualizer(saved.copy(enabled = false), live, off).status)
    }
    @Test fun invalidSavedEqualizerRetainsRecoveryNoticeInInactiveUi() {
        val saved = EqualizerStateStore.decode(mapOf(
            "enabled" to true, "preset" to "CUSTOM", "gains_db" to "1,2,NaN"))
        val display = AudioRuntimeState.displayEqualizer(saved, null, AudioEngineUiState())
        assertFalse(display.enabled)
        assertEquals(EqualizerStatus.DISABLED, display.status)
        assertEquals("Invalid saved EQ. Enable manually.", display.message)
    }
}
