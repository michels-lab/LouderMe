package com.michelslab.louderme.qa

import android.app.Activity
import android.app.Instrumentation
import android.content.Context
import android.content.pm.ApplicationInfo
import android.os.Build
import android.os.Bundle
import com.michelslab.louderme.audio.AudioPreferenceArchive
import com.michelslab.louderme.audio.AudioRuntimeState
import com.michelslab.louderme.audio.DurableAudioPreferences
import com.michelslab.louderme.audio.PortableAudioSettings
import com.michelslab.louderme.audio.SavedEqualizer
import com.michelslab.louderme.audio.AudioBoostStateStore
import com.michelslab.louderme.audio.AudioEngineStatus
import com.michelslab.louderme.audio.AudioEngineUiState
import com.michelslab.louderme.audio.EqualizerPreset
import com.michelslab.louderme.audio.EqualizerStateStore
import com.michelslab.louderme.audio.EqualizerUiState
import com.michelslab.louderme.startup.StartupPreferences
import java.io.File
import java.nio.file.Files
import java.util.Comparator

/**
 * Instrumented QA only, never an application edition or public artifact.
 * Separate processes use the real normal-product stores with synthetic
 * disabled audio state. Only a disposable, debuggable Android emulator is eligible.
 */
class PreferencePersistenceInstrumentation : Instrumentation() {
    private var phase: String = ""
    private val first = PortableAudioSettings(300, SavedEqualizer(EqualizerPreset.CUSTOM,
        listOf(-8f, -4f, 0f, 1f, 3f, 5f, 7f)))
    private val second = PortableAudioSettings(275, SavedEqualizer(EqualizerPreset.CUSTOM,
        listOf(-9f, -5f, 1f, 2f, 4f, 6f, 8f)))
    private val imported = PortableAudioSettings(250, SavedEqualizer(EqualizerPreset.HEADPHONES,
        listOf(1f, 1f, 0f, 0f, 1f, 2f, 2f)))

    override fun onCreate(arguments: Bundle?) {
        super.onCreate(arguments)
        phase = arguments?.getString("phase").orEmpty()
        start()
    }

    override fun onStart() {
        val result = Bundle()
        try {
            val context = targetContext
            check(context.packageName == "com.michelslab.louderme")
            check(context.applicationInfo.flags and ApplicationInfo.FLAG_DEBUGGABLE != 0)
            check(Build.HARDWARE in setOf("ranchu", "goldfish"))
            check(!context.cacheDir.canonicalPath.equals(context.applicationInfo.dataDir))
            check(context.cacheDir.canonicalPath.startsWith(
                File(context.applicationInfo.dataDir).canonicalPath + File.separator))
            val sentinel = File(context.cacheDir, "louderme-persistence-qa.txt")
            val recovery = File(context.noBackupFilesDir, "audio-preference-recovery")
            val boostPrefs = "louderme_audio_state"
            val eqPrefs = "louderme_equalizer_state"
            when (phase) {
                "seed" -> {
                    StartupPreferences.setStartOnBootEnabled(context, false)
                    check(context.getSharedPreferences("louderme_startup", Context.MODE_PRIVATE).edit().commit())
                    writeFixture(context, first)
                    sentinel.writeText("synthetic cache only")
                    verifyFixture(context, first)
                    check(sentinel.isFile)
                    verifyGenerations(recovery, first, first)
                }
                "clean" -> {
                    verifyFixture(context, first)
                    check(sentinel.isFile)
                    val cache = context.cacheDir.toPath()
                    Files.walk(cache).use { paths ->
                        paths.sorted(Comparator.reverseOrder()).forEach {
                            if (it != cache) Files.delete(it)
                        }
                    }
                    check(!sentinel.exists())
                    verifyFixture(context, first)
                    writeFixture(context, second)
                    verifyFixture(context, second)
                    verifyGenerations(recovery, second, first)
                }
                "remove" -> {
                    verifyFixture(context, second)
                    verifyGenerations(recovery, second, first)
                    check(!sentinel.exists())
                    // Delete only synthetic primary preference files in this
                    // disposable debuggable emulator, not app data or backups.
                    check(context.deleteSharedPreferences(boostPrefs))
                    check(context.deleteSharedPreferences(eqPrefs))
                    check(!DurableAudioPreferences.rawPrimary(context, boostPrefs).exists())
                    check(!DurableAudioPreferences.rawPrimary(context, eqPrefs).exists())
                }
                "recover" -> {
                    verifySelection(context, second)
                    check(AudioBoostStateStore.read(context).message.contains("Recovered"))
                    check(EqualizerStateStore.read(context).message.contains("Recovered"))
                    check(!DurableAudioPreferences.rawPrimary(context, boostPrefs).exists())
                    // Damage newest recovery and primary independently. Older
                    // valid values must be used, never an active restore intent.
                    File(recovery, "boost-1.pref").writeText("damaged boost generation")
                    File(recovery, "eq-1.pref").writeText("damaged EQ generation")
                    check(context.getSharedPreferences(boostPrefs, Context.MODE_PRIVATE).edit()
                        .putString("status", "ATTACHED").putInt("percent", 999).commit())
                    check(context.getSharedPreferences(eqPrefs, Context.MODE_PRIVATE).edit()
                        .putBoolean("enabled", true).putString("preset", "CUSTOM")
                        .putString("gains_db", "1,2,NaN").commit())
                    val brokenBoost = DurableAudioPreferences.rawPrimary(context, boostPrefs).readBytes()
                    val brokenEq = DurableAudioPreferences.rawPrimary(context, eqPrefs).readBytes()
                    verifySelection(context, first)
                    check(DurableAudioPreferences.rawPrimary(context, boostPrefs).readBytes().contentEquals(brokenBoost))
                    check(DurableAudioPreferences.rawPrimary(context, eqPrefs).readBytes().contentEquals(brokenEq))
                    check(DurableAudioPreferences.restore(context, second, first))
                    verifyFixture(context, second)
                    check(File(recovery, "$boostPrefs.unreadable.xml").readBytes().contentEquals(brokenBoost))
                    check(File(recovery, "$eqPrefs.unreadable.xml").readBytes().contentEquals(brokenEq))
                    check(File(recovery, "boost-1.pref.unreadable").readText() == "damaged boost generation")
                    check(File(recovery, "eq-1.pref.unreadable").readText() == "damaged EQ generation")
                }
                "interrupt" -> {
                    verifyFixture(context, second)
                    // Inject interruption AFTER committing Boost but before EQ.
                    check(!DurableAudioPreferences.restore(context, imported, second) {
                        throw java.io.IOException("Synthetic interruption")
                    })
                    check(DurableAudioPreferences.importPending(context))
                    check(context.getSharedPreferences(boostPrefs, Context.MODE_PRIVATE)
                        .getInt("percent", 0) == imported.percent)
                    verifySelection(context, second)
                }
                "rollback" -> {
                    check(DurableAudioPreferences.importPending(context))
                    verifySelection(context, second)
                    // Normal callers cannot change settings or revive Boost while
                    // the transaction awaits explicit user recovery.
                    check(!AudioBoostStateStore.write(context, AudioEngineUiState(
                        status = AudioEngineStatus.STARTING, percent = 300)))
                    check(!EqualizerStateStore.write(context, EqualizerUiState(enabled = true)))
                    check(!DurableAudioPreferences.restore(context, imported, second))
                    check(DurableAudioPreferences.rollback(context))
                    check(!DurableAudioPreferences.importPending(context))
                    verifyFixture(context, second)
                }
                "import" -> {
                    verifyFixture(context, second)
                    val exported = File(context.filesDir, "qa-export.lmprefs")
                    exported.writeBytes(AudioPreferenceArchive.encodePortable(imported))
                    val decoded = exported.inputStream().use {
                        AudioPreferenceArchive.decodePortable(AudioPreferenceArchive.readBounded(it))
                    }
                    check(decoded == imported)
                    val damaged = exported.readBytes().also { it[32] = (it[32].toInt() xor 1).toByte() }
                    check(runCatching { AudioPreferenceArchive.decodePortable(damaged) }.isFailure)
                    check(!DurableAudioPreferences.restore(context, imported, first)) // stale preview
                    verifyFixture(context, second)
                    AudioRuntimeState.boost = AudioEngineUiState(status = AudioEngineStatus.ATTACHED,
                        percent = second.percent) // synthetic runtime only; no service is started
                    check(!DurableAudioPreferences.restore(context, imported, second))
                    AudioRuntimeState.clear()
                    check(DurableAudioPreferences.restore(context, decoded, second))
                    verifyFixture(context, imported)
                    check(!DurableAudioPreferences.importPending(context))
                }
                "verify" -> {
                    check(!sentinel.exists())
                    verifyFixture(context, imported)
                    check(!DurableAudioPreferences.importPending(context))
                    verifyGenerations(recovery, imported, second)
                    check(File(recovery, "$boostPrefs.unreadable.xml").isFile)
                    check(File(recovery, "$eqPrefs.unreadable.xml").isFile)
                }
                else -> error("Unknown test phase")
            }
            result.putString("persistence", "PASS:" + phase)
            finish(Activity.RESULT_OK, result)
        } catch (failure: Throwable) {
            // No owner data or preference contents in the result.
            result.putString("persistence", "FAIL:" + phase + ":" +
                failure.javaClass.simpleName)
            finish(Activity.RESULT_CANCELED, result)
        }
    }

    private fun writeFixture(context: Context, value: PortableAudioSettings) {
        check(AudioBoostStateStore.write(context, AudioEngineUiState(
            status = AudioEngineStatus.OFF, percent = value.percent)))
        check(EqualizerStateStore.write(context, EqualizerUiState(
            enabled = false, preset = value.eq.preset, gainsDb = value.eq.gains)))
    }

    private fun verifySelection(context: Context, value: PortableAudioSettings) {
        val boost = AudioBoostStateStore.read(context)
        val eq = EqualizerStateStore.read(context)
        check(boost.status == AudioEngineStatus.OFF && boost.percent == value.percent)
        check(!eq.enabled && eq.preset == value.eq.preset && eq.gainsDb == value.eq.gains)
        check(!StartupPreferences.isStartOnBootEnabled(context))
    }

    private fun verifyFixture(context: Context, value: PortableAudioSettings) {
        verifySelection(context, value)
        for (name in listOf("louderme_audio_state", "louderme_equalizer_state",
            "louderme_startup")) {
            val file = DurableAudioPreferences.rawPrimary(context, name)
            check(file.isFile)
            check(!file.canonicalPath.startsWith(context.cacheDir.canonicalPath + File.separator))
        }
    }

    private fun verifyGenerations(directory: File, newest: PortableAudioSettings,
                                  older: PortableAudioSettings) {
        check(AudioPreferenceArchive.decodeBoost(File(directory, "boost-1.pref").readBytes()) == newest.percent)
        check(AudioPreferenceArchive.decodeBoost(File(directory, "boost-2.pref").readBytes()) == older.percent)
        check(AudioPreferenceArchive.decodeEq(File(directory, "eq-1.pref").readBytes()) == newest.eq)
        check(AudioPreferenceArchive.decodeEq(File(directory, "eq-2.pref").readBytes()) == older.eq)
    }
}
