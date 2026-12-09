package com.michelslab.louderme.audio

import android.content.Context

object EqualizerStateStore {
    private const val PREFS = "louderme_equalizer_state"

    fun read(context: Context): EqualizerUiState {
        val prefs = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
        return decode(runCatching<Map<String, *>> { prefs.all }.getOrDefault(
            mapOf<String, Any>("enabled" to false)))
    }

    internal fun decode(values: Map<String, *>): EqualizerUiState {
        val preset = (values["preset"] as? String)?.let {
            runCatching { EqualizerPreset.valueOf(it) }.getOrNull()
        }
        val rawGains = values["gains_db"] as? String
        // The legacy parser is intentionally tolerant for display, but corrupt
        // saved bands must not automatically enable an effect after restoration.
        val malformedGains = rawGains?.let { raw ->
            val tokens = raw.split(",")
            tokens.size != EqualizerPresets.frequenciesHz.size ||
                tokens.any { token ->
                    val value = token.trim().toFloatOrNull()
                    value == null || !value.isFinite() || value !in -10f..10f
                }
        } ?: (preset == EqualizerPreset.CUSTOM)
        val malformed = malformedGains ||
            (values.containsKey("preset") && preset == null) ||
            (values.containsKey("enabled") && values["enabled"] !is Boolean) ||
            (values.containsKey("gains_db") && values["gains_db"] !is String)
        val enabled = !malformed && (values["enabled"] as? Boolean ?: true)
        val selected = if (malformed) EqualizerPreset.FLAT else preset ?: EqualizerPreset.FLAT
        return EqualizerUiState(
            enabled = enabled,
            preset = selected,
            gainsDb = if (malformed) EqualizerPresets.gainsFor(EqualizerPreset.FLAT)
                else EqualizerPresets.fromStoredString(values["gains_db"] as? String, selected),
            status = if (enabled) EqualizerStatus.READY else EqualizerStatus.DISABLED,
            implementation = "Waiting for audio engine",
            message = if (malformed) "Invalid saved EQ. Enable manually."
                else if (enabled) "EQ will apply when Global Boost is active."
                else "EQ is disabled.",
        )
    }

    fun write(context: Context, state: EqualizerUiState) {
        context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
            .edit()
            .putBoolean("enabled", state.enabled)
            .putString("preset", state.preset.name)
            .putString(
                "gains_db",
                EqualizerPresets.sanitize(state.gainsDb).joinToString(",")
            )
            .apply()
    }
}
