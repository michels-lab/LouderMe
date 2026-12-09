package com.michelslab.louderme.audio

import android.content.Context

object AudioBoostStateStore {
    private const val PREFS = "louderme_audio_state"

    private val fields = setOf("status", "percent", "gain_db", "route", "implementation", "message")
    private fun valid(values: Map<String, *>): Boolean =
        values.keys.all { it in fields } &&
        (values["percent"] as? Int)?.let { it in 100..300 } == true &&
        (values["status"] as? String)?.let {
            runCatching { AudioEngineStatus.valueOf(it) }.isSuccess
        } == true

    private fun recovered(percent: Int, reason: String) = AudioEngineUiState(
        status = AudioEngineStatus.OFF, percent = percent,
        gainDb = BoostLevelPolicy.targetGainDb(percent),
        message = reason + " Enable Boost manually.",
    )

    fun read(context: Context): AudioEngineUiState = synchronized(DurableAudioPreferences.lock) {
        if (DurableAudioPreferences.importPending(context))
            return@synchronized recovered(DurableAudioPreferences.pendingSelection(context)?.percent ?: 100,
                "Interrupted preferences import. Recover previous settings in About.")
        val values = runCatching<Map<String, *>> {
            context.getSharedPreferences(PREFS, Context.MODE_PRIVATE).all
        }.getOrNull()
        val history = DurableAudioPreferences.boost(context)
        if (values != null && valid(values) && !DurableAudioPreferences.unconfirmed(PREFS)) {
            // Seed a migrated stable profile without changing its primary or activation state.
            if (!history.exists()) runCatching { history.remember(values["percent"] as Int) }
            return@synchronized decode(values)
        }
        if (values?.isEmpty() == true && !history.exists() &&
            !DurableAudioPreferences.rawPrimary(context, PREFS).exists() &&
            !DurableAudioPreferences.unconfirmed(PREFS))
            return@synchronized decode(values)
        val saved = history.recover()
        recovered(saved ?: 100, if (saved != null) "Recovered saved Boost selection."
            else "Saved Boost unavailable or damaged.")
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

    fun write(context: Context, state: AudioEngineUiState, restoring: Boolean = false): Boolean =
        synchronized(DurableAudioPreferences.lock) {
            if (!restoring && DurableAudioPreferences.importPending(context))
                return@synchronized false
            val safe = normalizeForWrite(state)
            val ok = runCatching {
                val prefs = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
                val previous = prefs.all
                // Never downgrade a newer schema, even during explicit restore.
                check(previous.keys.all { it in fields })
                val history = DurableAudioPreferences.boost(context)
                val priorValid = valid(previous)
                val prepared = runCatching {
                    if (priorValid) {
                        if (!DurableAudioPreferences.unconfirmed(PREFS))
                            history.remember(previous["percent"] as Int)
                    } else if (AtomicPreferenceFile.present(DurableAudioPreferences.rawPrimary(context, PREFS)))
                        DurableAudioPreferences.preservePrimary(context, PREFS)
                }.isSuccess
                // If backups are blocked, stopping an already stored session
                // still takes precedence. Preserve its selection, not a new gain.
                if (!prepared && (safe.isRunning || !priorValid)) return@runCatching false
                val persisted = if (prepared) safe else safe.copy(
                    percent = previous["percent"] as Int,
                    gainDb = BoostLevelPolicy.targetGainDb(previous["percent"] as Int),
                )
                check(prefs.edit()
                    .putString("status", persisted.status.name)
                    .putInt("percent", persisted.percent)
                    .putFloat("gain_db", persisted.gainDb.toFloat())
                    .putString("route", persisted.outputRoute)
                    .putString("implementation", persisted.implementation)
                    .putString("message", persisted.message)
                    .commit())
                val backedUp = prepared && runCatching { history.remember(persisted.percent) }.isSuccess
                if (!backedUp && persisted.isRunning) {
                    // A primary commit followed by failed backup must not leave
                    // an automatic restore intent if the primary is still writable.
                    prefs.edit().putString("status", AudioEngineStatus.OFF.name)
                        .putString("implementation", "Not attached")
                        .putString("message", "Preferences not verified. Enable Boost manually.")
                        .commit()
                }
                backedUp
            }.getOrDefault(false)
            DurableAudioPreferences.writeResult(PREFS, ok)
        }
}
