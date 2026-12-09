package com.michelslab.louderme.audio

/** Activity and non-exported service share the application process.
 * Saved preferences are restore intent, never evidence of a live effect.
 * No route IDs or raw audio retained here.
 */
internal object AudioRuntimeState {
    @Volatile var boost: AudioEngineUiState? = null
    @Volatile var equalizer: EqualizerUiState? = null

    fun clear() {
        boost = null
        equalizer = null
    }

    fun displayBoost(saved: AudioEngineUiState, live: AudioEngineUiState?): AudioEngineUiState =
        live ?: if (saved.isRunning) saved.copy(
            status = AudioEngineStatus.OFF,
            implementation = "Not attached",
            message = "Saved Boost is not yet confirmed in this process.",
        ) else saved

    fun displayEqualizer(saved: EqualizerUiState, live: EqualizerUiState?,
                         observedBoost: AudioEngineUiState): EqualizerUiState =
        if (observedBoost.isRunning && live != null) live else saved.copy(
            status = if (saved.enabled) EqualizerStatus.READY else EqualizerStatus.DISABLED,
            implementation = "Waiting for audio engine",
            message = if (saved.enabled) "EQ will apply when Global Boost is active." else "EQ is disabled.",
        )
}
