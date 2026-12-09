package com.michelslab.louderme

import android.Manifest
import android.app.Activity
import android.app.AlertDialog
import android.net.Uri
import com.michelslab.louderme.audio.AudioPreferenceArchive
import com.michelslab.louderme.audio.DurableAudioPreferences
import com.michelslab.louderme.audio.PortableAudioSettings
import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.content.IntentFilter
import android.content.pm.PackageManager
import android.os.Build
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.media.AudioManager
import android.widget.Toast
import kotlin.math.roundToInt
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.runtime.mutableStateOf
import com.michelslab.louderme.audio.AudioBoostContract
import com.michelslab.louderme.audio.AudioBoostService
import com.michelslab.louderme.audio.AudioBoostStateStore
import com.michelslab.louderme.audio.AudioRuntimeState
import com.michelslab.louderme.audio.BoostLevelPolicy
import com.michelslab.louderme.audio.AudioEngineStatus
import com.michelslab.louderme.audio.AudioEngineUiState
import com.michelslab.louderme.audio.EqualizerPreset
import com.michelslab.louderme.audio.EqualizerPresets
import com.michelslab.louderme.audio.EqualizerStateStore
import com.michelslab.louderme.audio.EqualizerStatus
import com.michelslab.louderme.audio.EqualizerUiState
import com.michelslab.louderme.ui.LouderMeApp
import com.michelslab.louderme.startup.StartupPreferences
import com.michelslab.louderme.update.UpdateCoordinator
import com.michelslab.louderme.update.UpdateStatus

class MainActivity : ComponentActivity() {
    private val updateStatus = mutableStateOf<UpdateStatus>(UpdateStatus.Checking)
    private val audioState = mutableStateOf(AudioEngineUiState())
    private val equalizerState = mutableStateOf(EqualizerUiState())
    private val startOnBoot = mutableStateOf(false)
    private val deviceVolumePercent = mutableStateOf(0)
    private val deviceVolumeHandler = Handler(Looper.getMainLooper())
    private val deviceVolumePoll = object : Runnable {
        override fun run() {
            refreshDeviceVolume()
            deviceVolumeHandler.postDelayed(this, 1000L)
        }
    }

    private fun mediaAudioManager(): AudioManager =
        getSystemService(Context.AUDIO_SERVICE) as AudioManager

    private fun refreshDeviceVolume() {
        val manager = mediaAudioManager()
        val max = manager.getStreamMaxVolume(AudioManager.STREAM_MUSIC).coerceAtLeast(1)
        deviceVolumePercent.value = (manager.getStreamVolume(AudioManager.STREAM_MUSIC) * 100f / max).roundToInt().coerceIn(0, 100)
    }

    private fun setDeviceVolume(percent: Int) {
        val manager = mediaAudioManager()
        val max = manager.getStreamMaxVolume(AudioManager.STREAM_MUSIC).coerceAtLeast(1)
        val value = (percent.coerceIn(0, 100) * max / 100f).roundToInt().coerceIn(0, max)
        manager.setStreamVolume(AudioManager.STREAM_MUSIC, value, 0)
        refreshDeviceVolume()
    }

    private lateinit var updateCoordinator: UpdateCoordinator
    private var pendingBoostPercent: Int? = null
    private var audioReceiverRegistered = false

    private val updateLauncher =
        registerForActivityResult(ActivityResultContracts.StartIntentSenderForResult()) { result ->
            if (result.resultCode != Activity.RESULT_OK && ::updateCoordinator.isInitialized) {
                updateCoordinator.markPlayUpdateCancelled()
            }
        }

    private val notificationPermissionLauncher =
        registerForActivityResult(ActivityResultContracts.RequestPermission()) {
            pendingBoostPercent?.let { percent ->
                pendingBoostPercent = null
                startBoost(percent)
            }
        }

    private val backupBusy = mutableStateOf(false)
    private val recoveryPending = mutableStateOf(false)
    private val exportLauncher =
        registerForActivityResult(ActivityResultContracts.CreateDocument("application/octet-stream")) { uri ->
            if (uri != null) exportPreferences(uri)
        }
    private val importLauncher =
        registerForActivityResult(ActivityResultContracts.OpenDocument()) { uri ->
            if (uri != null) inspectPreferences(uri)
        }

    private fun preferenceMessage(message: String) {
        Toast.makeText(this, message, Toast.LENGTH_LONG).show()
    }

    private fun exportPreferences(uri: Uri) {
        if (backupBusy.value) return
        val bytes = AudioPreferenceArchive.encodePortable(DurableAudioPreferences.selected(this))
        backupBusy.value = true
        // Document providers may be remote or slow; never block the audio/UI thread.
        Thread {
            val ok = runCatching {
                contentResolver.openOutputStream(uri, "wt")!!.use { it.write(bytes); it.flush() }
                val actual = contentResolver.openInputStream(uri)!!.use {
                    AudioPreferenceArchive.readBounded(it)
                }
                actual.contentEquals(bytes)
            }.getOrDefault(false)
            runOnUiThread {
                if (!isDestroyed) {
                    backupBusy.value = false
                    preferenceMessage(if (ok) "Audio settings exported and verified."
                        else "Could not verify export. Check the chosen file.")
                }
            }
        }.start()
    }

    private fun inspectPreferences(uri: Uri) {
        if (backupBusy.value) return
        backupBusy.value = true
        Thread {
            val imported = runCatching {
                val bytes = contentResolver.openInputStream(uri)!!.use {
                    AudioPreferenceArchive.readBounded(it)
                }
                AudioPreferenceArchive.decodePortable(bytes)
            }.getOrNull()
            runOnUiThread {
                if (!isDestroyed && !isFinishing) {
                    backupBusy.value = false
                    if (imported == null) preferenceMessage("Invalid, incompatible or oversized LouderMe preferences.")
                    else previewPreferences(imported)
                }
            }
        }.start()
    }

    private fun previewPreferences(incoming: PortableAudioSettings) {
        val previous = DurableAudioPreferences.selected(this)
        fun describe(value: PortableAudioSettings): String =
            "Boost " + value.percent + "% · " + value.eq.preset.displayName +
                "\n60 / 150 / 400 / 1k / 2.5k / 6k / 12k Hz: " +
                value.eq.gains.joinToString(", ") { it.toString() } + " dB"
        AlertDialog.Builder(this)
            .setTitle("Restore audio preferences?")
            .setMessage("Current:\n" + describe(previous) + "\n\nFile:\n" + describe(incoming) +
                "\n\nBoost and EQ will remain OFF. Device volume, output and auto-start are not imported.")
            .setNegativeButton("Cancel", null)
            .setPositiveButton("Restore disabled") { _, _ ->
                if (pendingBoostPercent != null || AudioRuntimeState.boost?.isRunning == true ||
                    AudioBoostStateStore.read(this).isRunning) {
                    preferenceMessage("Stop Boost before restoring preferences.")
                } else {
                    val ok = DurableAudioPreferences.restore(this, incoming, previous)
                    refreshAudioState()
                    preferenceMessage(if (ok) "Preferences restored. Enable effects manually."
                        else "Restore not completed. Current settings changed or recovery is pending.")
                }
            }.show()
    }

    private fun recoverInterruptedPreferences() {
        AlertDialog.Builder(this)
            .setTitle("Recover previous settings?")
            .setMessage("Roll back the interrupted import. Boost and EQ will remain off.")
            .setNegativeButton("Cancel", null)
            .setPositiveButton("Recover disabled") { _, _ ->
                val ok = pendingBoostPercent == null && DurableAudioPreferences.rollback(this)
                refreshAudioState()
                preferenceMessage(if (ok) "Previous settings recovered."
                    else "Recovery could not complete. Original evidence remains preserved.")
            }.show()
    }

    private val audioStateReceiver = object : BroadcastReceiver() {
        override fun onReceive(context: Context?, intent: Intent?) {
            when (intent?.action) {
                // Broadcasts are invalidation signals only, not trusted
                // status/gain payloads (especially on older Android).
                AudioBoostContract.ACTION_STATE,
                AudioBoostContract.ACTION_EQ_STATE -> refreshAudioState()
            }
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        refreshAudioState()
        startOnBoot.value = StartupPreferences.isStartOnBootEnabled(this)

        if (BuildConfig.DEVELOPER_EDITION) {
            updateStatus.value = UpdateStatus.UpToDate
        } else {
            updateCoordinator = UpdateCoordinator(
                activity = this,
                updateLauncher = updateLauncher,
                onStatusChanged = { updateStatus.value = it },
            )
            updateCoordinator.checkForUpdates(automatic = true)
        }

        setContent {
            LouderMeApp(
                updateStatus = updateStatus.value,
                audioState = audioState.value,
                equalizerState = equalizerState.value,
                startOnBoot = startOnBoot.value,
                deviceVolumePercent = deviceVolumePercent.value,
                preferenceBackupBusy = backupBusy.value,
                preferenceRecoveryPending = recoveryPending.value,
                onExportPreferences = { exportLauncher.launch("LouderMe-audio-settings.lmprefs") },
                onImportPreferences = { importLauncher.launch(arrayOf("application/octet-stream", "text/plain", "*/*")) },
                onRecoverPreferences = ::recoverInterruptedPreferences,
                onDeviceVolumeChanged = ::setDeviceVolume,
                onCheckForUpdates = {
                    if (BuildConfig.DEVELOPER_EDITION) {
                        Toast.makeText(this, "Updates are disabled in Developer Edition.", Toast.LENGTH_SHORT).show()
                    } else updateCoordinator.checkForUpdates(automatic = false)
                },
                onInstallUpdate = {
                    if (BuildConfig.DEVELOPER_EDITION) {
                        Toast.makeText(this, "Use the public app to install updates.", Toast.LENGTH_SHORT).show()
                    } else updateCoordinator.installAvailableUpdate()
                },
                onStartOnBootChanged = { enabled ->
                    if (!BuildConfig.DEVELOPER_EDITION) {
                        StartupPreferences.setStartOnBootEnabled(this, enabled)
                        startOnBoot.value = enabled
                    } else {
                        Toast.makeText(this, "Auto-start is disabled in Developer Edition.", Toast.LENGTH_SHORT).show()
                    }
                },
                onBoostToggle = { enabled ->
                    if (enabled) {
                        requestBoost(audioState.value.percent)
                    } else {
                        stopBoost()
                    }
                },
                onBoostLevelSelected = { percent ->
                    requestBoost(percent)
                },
                onEqEnabledChanged = { enabled ->
                    persistEqualizer(
                        equalizerState.value.copy(
                            enabled = enabled,
                            status = if (audioState.value.isRunning) {
                                EqualizerStatus.APPLYING
                            } else if (enabled) {
                                EqualizerStatus.READY
                            } else {
                                EqualizerStatus.DISABLED
                            },
                            message = if (enabled) "EQ ready." else "EQ is disabled.",
                        )
                    )
                },
                onEqPresetSelected = { preset ->
                    persistEqualizer(
                        equalizerState.value.copy(
                            enabled = true,
                            preset = preset,
                            gainsDb = EqualizerPresets.gainsFor(preset),
                            status = if (audioState.value.isRunning) {
                                EqualizerStatus.APPLYING
                            } else {
                                EqualizerStatus.READY
                            },
                            message = "Preset " + preset.displayName + " selected.",
                        )
                    )
                },
                onEqBandChanged = { index, gainDb ->
                    val gains = EqualizerPresets.sanitize(
                        equalizerState.value.gainsDb.toMutableList().also { list ->
                            if (index in list.indices) {
                                list[index] = gainDb
                            }
                        }
                    )

                    persistEqualizer(
                        equalizerState.value.copy(
                            enabled = true,
                            preset = EqualizerPreset.CUSTOM,
                            gainsDb = gains,
                            status = if (audioState.value.isRunning) {
                                EqualizerStatus.APPLYING
                            } else {
                                EqualizerStatus.READY
                            },
                            message = "Custom EQ updated.",
                        )
                    )
                },
            )
        }
    }

    override fun onStart() {
        super.onStart()
        refreshDeviceVolume()
        deviceVolumeHandler.removeCallbacks(deviceVolumePoll)
        deviceVolumeHandler.post(deviceVolumePoll)

        if (!audioReceiverRegistered) {
            val filter = IntentFilter().apply {
                addAction(AudioBoostContract.ACTION_STATE)
                addAction(AudioBoostContract.ACTION_EQ_STATE)
            }

            if (Build.VERSION.SDK_INT >= 33) {
                registerReceiver(
                    audioStateReceiver,
                    filter,
                    Context.RECEIVER_NOT_EXPORTED,
                )
            } else {
                @Suppress("DEPRECATION")
                registerReceiver(audioStateReceiver, filter)
            }

            audioReceiverRegistered = true
        }

        refreshAudioState()
    }

    override fun onStop() {
        deviceVolumeHandler.removeCallbacks(deviceVolumePoll)
        if (audioReceiverRegistered) {
            unregisterReceiver(audioStateReceiver)
            audioReceiverRegistered = false
        }
        super.onStop()
    }

    override fun onResume() {
        super.onResume()
        if (::updateCoordinator.isInitialized) {
            updateCoordinator.onResume()
        }
    }

    override fun onDestroy() {
        if (::updateCoordinator.isInitialized) {
            updateCoordinator.shutdown()
        }
        super.onDestroy()
    }

    private fun refreshAudioState() {
        recoveryPending.value = DurableAudioPreferences.importPending(this)
        val observed = AudioBoostStateStore.readForDisplay(this)
        audioState.value = observed
        equalizerState.value = AudioRuntimeState.displayEqualizer(
            EqualizerStateStore.read(this), AudioRuntimeState.equalizer, observed,
        )
    }

    private fun requestBoost(percent: Int) {
        val safePercent = BoostLevelPolicy.clamp(percent)

        if (
            Build.VERSION.SDK_INT >= 33 &&
            checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS) !=
            PackageManager.PERMISSION_GRANTED
        ) {
            pendingBoostPercent = safePercent
            notificationPermissionLauncher.launch(Manifest.permission.POST_NOTIFICATIONS)
            return
        }

        startBoost(safePercent)
    }

    private fun startBoost(percent: Int) {
        val action = if (audioState.value.isRunning) {
            AudioBoostContract.ACTION_SET_LEVEL
        } else {
            AudioBoostContract.ACTION_ENABLE
        }

        val intent = Intent(this, AudioBoostService::class.java)
            .setAction(action)
            .putExtra(AudioBoostContract.EXTRA_PERCENT, percent)

        startForegroundService(intent)
    }

    private fun stopBoost() {
        startService(
            Intent(this, AudioBoostService::class.java)
                .setAction(AudioBoostContract.ACTION_DISABLE)
        )
    }

    private fun persistEqualizer(state: EqualizerUiState) {
        val sanitized = state.copy(
            gainsDb = EqualizerPresets.sanitize(state.gainsDb)
        )

        if (!EqualizerStateStore.write(this, sanitized)) {
            refreshAudioState()
            preferenceMessage("EQ preferences could not be saved safely. Change not applied.")
            return
        }
        equalizerState.value = sanitized

        if (audioState.value.isRunning) {
            startService(
                Intent(this, AudioBoostService::class.java)
                    .setAction(AudioBoostContract.ACTION_SET_EQ)
            )
        }
    }
}
