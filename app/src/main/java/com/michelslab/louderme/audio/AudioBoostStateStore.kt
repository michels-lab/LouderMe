package com.michelslab.louderme.audio

import android.content.Context

object AudioBoostStateStore {
    private const val PREFS = "louderme_audio_state"

    fun read(context: Context): AudioEngineUiState {
        val prefs = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
        return decode(runCatching<Map<String, *>> { prefs.all }.getOrDefault(emptyMap<String, Any?>()))
    }

    /** SharedPreferences can contain legacy or malformed types. Never revive a
     * running effect using an invalid/missing gain or a corrupt status. */
    internal fun decode(values: Map<String, *>): AudioEngineUiState {
        val rawStatus = values["status"]
        val savedStatus = (rawStatus as? String)?.let {
            runCatching { AudioEngineStatus.valueOf(it) }.getOrNull()
        }
        val rawPercent = values["percent"]
        val validPercent = (rawPercent as? Int)?.takeIf {
            it in BoostLevelPolicy.MIN_PERCENT..BoostLevelPolicy.MAX_PERCENT
        }
        val corrupt = (values.containsKey("status") && savedStatus == null) ||
            (values.containsKey("percent") && validPercent == null) ||
            (savedStatus in setOf(AudioEngineStatus.STARTING, AudioEngineStatus.ATTACHED,
                AudioEngineStatus.DEGRADED) && validPercent == null)
        val percent = validPercent ?: if (corrupt) BoostLevelPolicy.MIN_PERCENT else 150
        val status = if (corrupt) AudioEngineStatus.OFF else savedStatus ?: AudioEngineStatus.OFF
        return AudioEngineUiState(
            status = status,
            percent = percent,
            gainDb = BoostLevelPolicy.targetGainDb(percent),
            outputRoute = (values["route"] as? String) ?: "System output",
            implementation = if (corrupt) "Not attached"
                else (values["implementation"] as? String) ?: "Not attached",
            message = if (corrupt) "Invalid saved Boost state. Enable Boost manually."
                else (values["message"] as? String) ?: "Boost is off",
        )
    }

    internal fun normalizeForWrite(state: AudioEngineUiState): AudioEngineUiState {
        if (state.percent !in BoostLevelPolicy.MIN_PERCENT..BoostLevelPolicy.MAX_PERCENT) {
            return state.copy(
                status = AudioEngineStatus.OFF,
                percent = BoostLevelPolicy.MIN_PERCENT,
                gainDb = 0.0,
                implementation = "Not attached",
                message = "Invalid Boost state. Enable Boost manually.",
            )
        }
        return state.copy(gainDb = BoostLevelPolicy.targetGainDb(state.percent))
    }

    fun readForDisplay(context: Context): AudioEngineUiState =
        AudioRuntimeState.displayBoost(read(context), AudioRuntimeState.boost)

    fun write(context: Context, state: AudioEngineUiState) {
        val safe = normalizeForWrite(state)
        context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
            .edit()
            .putString("status", safe.status.name)
            .putInt("percent", safe.percent)
            .putFloat("gain_db", safe.gainDb.toFloat())
            .putString("route", safe.outputRoute)
            .putString("implementation", safe.implementation)
            .putString("message", safe.message)
            .apply()
    }
}
