package com.michelslab.louderme.startup

import com.michelslab.louderme.audio.AudioEngineUiState
import com.michelslab.louderme.audio.BoostLevelPolicy

/** Restore only a user-opted-in, previously running Boost session. */
internal object BootResumePolicy {
    fun percentToRestore(enabled: Boolean, saved: AudioEngineUiState): Int? =
        saved.percent.takeIf {
            enabled && saved.isRunning &&
                it in BoostLevelPolicy.MIN_PERCENT..BoostLevelPolicy.MAX_PERCENT
        }
}
