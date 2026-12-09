package com.michelslab.louderme.qa

import android.app.Activity
import android.app.Instrumentation
import android.content.Context
import android.content.pm.ApplicationInfo
import android.os.Build
import android.os.Bundle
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
 * Three separate processes use the real normal-product stores with synthetic
 * disabled audio state. Only a disposable, debuggable Android emulator is eligible.
 */
class PreferencePersistenceInstrumentation : Instrumentation() {
    private var phase: String = ""
    private val gains = listOf(-8f, -4f, 0f, 1f, 3f, 5f, 7f)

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
            when (phase) {
                "seed" -> {
                    StartupPreferences.setStartOnBootEnabled(context, false)
                    writeFixture(context, 300)
                    sentinel.writeText("synthetic cache only")
                    verifyFixture(context, 300)
                    check(sentinel.isFile)
                }
                "clean" -> {
                    verifyFixture(context, 300)
                    check(sentinel.isFile)
                    // No symlink following; never visit private shared_prefs.
                    val cache = context.cacheDir.toPath()
                    Files.walk(cache).use { paths ->
                        paths.sorted(Comparator.reverseOrder()).forEach {
                            if (it != cache) Files.delete(it)
                        }
                    }
                    check(!sentinel.exists())
                    verifyFixture(context, 300)
                    writeFixture(context, 275)
                    verifyFixture(context, 275)
                }
                "verify" -> {
                    check(!sentinel.exists())
                    verifyFixture(context, 275)
                    // Exercise the real Android preference reader with corrupt
                    // stored gains, without ever starting an audio service.
                    val prefs = context.getSharedPreferences(
                        "louderme_equalizer_state", Context.MODE_PRIVATE)
                    check(prefs.edit().putBoolean("enabled", true)
                        .putString("gains_db", "1,2,NaN").commit())
                    val damaged = EqualizerStateStore.read(context)
                    check(!damaged.enabled)
                    check(damaged.message == "Invalid saved EQ. Enable manually.")
                    writeFixture(context, 275)
                    verifyFixture(context, 275)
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

    private fun writeFixture(context: Context, level: Int) {
        AudioBoostStateStore.write(context, AudioEngineUiState(
            status = AudioEngineStatus.OFF, percent = level))
        EqualizerStateStore.write(context, EqualizerUiState(
            enabled = false, preset = EqualizerPreset.CUSTOM, gainsDb = gains))
        // A synchronous barrier after apply(): wait for pending writes before
        // the test harness force-stops the process. Do not alter app settings.
        for (name in listOf("louderme_audio_state", "louderme_equalizer_state",
            "louderme_startup")) {
            check(context.getSharedPreferences(name, Context.MODE_PRIVATE)
                .edit().commit())
        }
    }

    private fun verifyFixture(context: Context, level: Int) {
        val boost = AudioBoostStateStore.read(context)
        val eq = EqualizerStateStore.read(context)
        check(boost.status == AudioEngineStatus.OFF && boost.percent == level)
        check(!eq.enabled && eq.preset == EqualizerPreset.CUSTOM && eq.gainsDb == gains)
        check(!StartupPreferences.isStartOnBootEnabled(context))
        for (name in listOf("louderme_audio_state", "louderme_equalizer_state",
            "louderme_startup")) {
            val file = File(context.applicationInfo.dataDir, "shared_prefs/" + name + ".xml")
            check(file.isFile)
            check(!file.canonicalPath.startsWith(context.cacheDir.canonicalPath + File.separator))
        }
    }
}
