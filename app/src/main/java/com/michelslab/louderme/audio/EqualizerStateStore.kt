package com.michelslab.louderme.audio

import android.content.Context

object EqualizerStateStore {
    private const val PREFS = "louderme_equalizer_state"

    private val fields = setOf("enabled", "preset", "gains_db")
    private fun selection(values: Map<String, *>): SavedEqualizer? = runCatching {
        require(values.keys.all { it in fields } && values["enabled"] is Boolean)
        AudioPreferenceArchive.equalizer(values["preset"] as String, values["gains_db"] as String)
    }.getOrNull()

    private fun recovered(value: SavedEqualizer?, message: String) = EqualizerUiState(
        enabled = false, preset = value?.preset ?: EqualizerPreset.FLAT,
        gainsDb = value?.gains ?: EqualizerPresets.gainsFor(EqualizerPreset.FLAT),
        status = EqualizerStatus.DISABLED, message = message,
    )

    fun read(context: Context): EqualizerUiState = synchronized(DurableAudioPreferences.lock) {
        if (DurableAudioPreferences.importPending(context))
            return@synchronized recovered(DurableAudioPreferences.pendingSelection(context)?.eq,
                "Interrupted preferences import. Recover previous settings in About.")
        val values = runCatching<Map<String, *>> {
            context.getSharedPreferences(PREFS, Context.MODE_PRIVATE).all
        }.getOrNull()
        val history = DurableAudioPreferences.eq(context)
        val primary = values?.let(::selection)
        if (values != null && primary != null && !DurableAudioPreferences.unconfirmed(PREFS)) {
            if (!history.exists()) runCatching { history.remember(primary) }
            return@synchronized decode(values)
        }
        if (values?.isEmpty() == true && !history.exists() &&
            !DurableAudioPreferences.rawPrimary(context, PREFS).exists() &&
            !DurableAudioPreferences.unconfirmed(PREFS))
            return@synchronized decode(values)
        val saved = history.recover()
        recovered(saved, if (saved != null) "Recovered saved EQ selection. Enable EQ manually."
            else "Invalid saved EQ. Enable manually.")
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

    fun write(context: Context, state: EqualizerUiState, restoring: Boolean = false): Boolean =
        synchronized(DurableAudioPreferences.lock) {
            if (!restoring && DurableAudioPreferences.importPending(context))
                return@synchronized false
            val ok = runCatching {
                val prefs = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
                val previous = prefs.all
                check(previous.keys.all { it in fields })
                val history = DurableAudioPreferences.eq(context)
                val prior = selection(previous)
                if (prior != null) {
                    if (!DurableAudioPreferences.unconfirmed(PREFS)) history.remember(prior)
                } else if (DurableAudioPreferences.rawPrimary(context, PREFS).exists())
                    DurableAudioPreferences.preservePrimary(context, PREFS)
                val safe = SavedEqualizer(state.preset, EqualizerPresets.sanitize(state.gainsDb))
                check(prefs.edit().putBoolean("enabled", state.enabled)
                    .putString("preset", safe.preset.name)
                    .putString("gains_db", safe.gains.joinToString(",")).commit())
                history.remember(safe)
                true
            }.getOrDefault(false)
            DurableAudioPreferences.writeResult(PREFS, ok)
        }
}
