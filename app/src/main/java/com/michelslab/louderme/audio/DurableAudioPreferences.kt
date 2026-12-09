package com.michelslab.louderme.audio

import android.content.Context
import java.io.File
import java.io.IOException

/**
 * The normal SharedPreferences remain authoritative. Recovery copies contain only
 * the selected gain and EQ bands, never the running flag or boot consent.
 * The Activity and service are in the same app process.
 */
internal object DurableAudioPreferences {
    val lock = Any()
    private val failed = mutableSetOf<String>()

    private fun directory(context: Context) = File(context.noBackupFilesDir, "audio-preference-recovery")
    private fun pending(context: Context) = File(directory(context), "import-pending.pref")
    fun importPending(context: Context): Boolean = pending(context).exists()

    fun pendingSelection(context: Context): PortableAudioSettings? = runCatching {
        AtomicPreferenceFile.read(pending(context))?.let(AudioPreferenceArchive::decodePortable)
    }.getOrNull()

    fun boost(context: Context) = AudioRecoveryGenerations(directory(context), "boost",
        AudioPreferenceArchive::encodeBoost, AudioPreferenceArchive::decodeBoost)
    fun eq(context: Context) = AudioRecoveryGenerations(directory(context), "eq",
        AudioPreferenceArchive::encodeEq, AudioPreferenceArchive::decodeEq)

    fun rawPrimary(context: Context, name: String): File =
        File(File(context.applicationInfo.dataDir, "shared_prefs"), "$name.xml")

    fun preservePrimary(context: Context, name: String) {
        AtomicPreferenceFile.preserve(rawPrimary(context, name),
            File(directory(context), "$name.unreadable.xml"))
    }

    fun unconfirmed(name: String) = name in failed
    fun writeResult(name: String, success: Boolean): Boolean {
        if (success) failed.remove(name) else failed.add(name)
        return success
    }

    fun selected(context: Context): PortableAudioSettings = synchronized(lock) {
        val boost = AudioBoostStateStore.read(context)
        val eq = EqualizerStateStore.read(context)
        PortableAudioSettings(boost.percent, SavedEqualizer(eq.preset, eq.gainsDb))
    }

    private fun canRestore(context: Context) =
        AudioRuntimeState.boost?.isRunning != true && !AudioBoostStateStore.read(context).isRunning

    /** Explicit owner-confirmed import. A durable rollback marker is installed FIRST.
     * A crash between the two legacy preference commits blocks automatic audio
     * restoration; reads expose the previous selection, always disabled.
     */
    fun restore(context: Context, value: PortableAudioSettings, expected: PortableAudioSettings,
                afterBoostCommitForTest: (() -> Unit)? = null): Boolean = synchronized(lock) {
        if (importPending(context) || !canRestore(context)) return@synchronized false
        runCatching {
            AudioPreferenceArchive.encodePortable(value)
            val previous = selected(context)
            check(previous == expected) { "Preferences changed after preview" }
            AtomicPreferenceFile.publish(pending(context), AudioPreferenceArchive.encodePortable(previous))
            finishRestore(context, value, afterBoostCommitForTest)
        }.getOrDefault(false)
    }

    fun rollback(context: Context): Boolean = synchronized(lock) {
        if (AudioRuntimeState.boost?.isRunning == true) return@synchronized false
        val previous = pendingSelection(context) ?: return@synchronized false
        runCatching { finishRestore(context, previous) }.getOrDefault(false)
    }

    private fun finishRestore(context: Context, value: PortableAudioSettings,
                              afterBoostCommitForTest: (() -> Unit)? = null): Boolean {
        // Validate before any write. Neither store may enable audio on import.
        AudioPreferenceArchive.encodePortable(value)
        val boostOk = AudioBoostStateStore.write(context, AudioEngineUiState(
            status = AudioEngineStatus.OFF, percent = value.percent,
            message = "Preferences restored. Enable Boost manually.",
        ), restoring = true)
        if (!boostOk) return false
        afterBoostCommitForTest?.invoke()
        val eqOk = EqualizerStateStore.write(context, EqualizerUiState(
            enabled = false, preset = value.eq.preset, gainsDb = value.eq.gains,
            status = EqualizerStatus.DISABLED, message = "Preferences restored. Enable EQ manually.",
        ), restoring = true)
        if (!eqOk) return false
        // No automatic service invocation, no startup consent mutation.
        // If unlink fails, the previous disabled selection remains the only readable state.
        if (!pending(context).delete()) throw IOException("Import rollback marker retained")
        AudioRuntimeState.clear()
        return true
    }
}
