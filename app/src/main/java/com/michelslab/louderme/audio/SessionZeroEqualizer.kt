package com.michelslab.louderme.audio

import android.media.audiofx.AudioEffect
import android.media.audiofx.Equalizer

data class EqualizerApplyResult(
    val status: EqualizerStatus,
    val implementation: String,
    val message: String,
)

class SessionZeroEqualizer {
    private var equalizer: Equalizer? = null

    fun apply(state: EqualizerUiState): EqualizerApplyResult {
        if (!state.enabled) {
            // A failed disable must not be displayed as a confirmed bypass.
            val previous = equalizer
            runCatching { if (previous?.hasControl() == true) previous.setEnabled(false) }
            val detached = runCatching {
                previous?.release()
                equalizer = null
            }.isSuccess
            return EqualizerApplyResult(
                status = if (detached) EqualizerStatus.DISABLED else EqualizerStatus.ERROR,
                implementation = if (detached) "Equalizer disabled" else "EQ teardown failed",
                message = if (detached) "EQ is disabled." else "Could not confirm EQ release.",
            )
        }

        return runCatching {
            val effect = equalizer ?: Equalizer(0, 0).also {
                equalizer = it
            }

            check(effect.hasControl()) { "EQ is not controlled by LouderMe" }
            val range = effect.bandLevelRange
            check(range.size == 2) { "Invalid EQ band range" }
            val count = effect.numberOfBands.toInt()
            val assignments = EqualizerBandPlan.build(
                count, range[0].toInt(), range[1].toInt(), state.gainsDb,
                EqualizerPresets.frequenciesHz.map { effect.getBand(it * 1_000).toInt() },
            )
            // Disable first: do not expose partially written filter settings.
            check(effect.setEnabled(false) == AudioEffect.SUCCESS && !effect.enabled) {
                "Could not confirm EQ bypass before reconfiguration"
            }
            assignments.forEach { assignment ->
                effect.setBandLevel(assignment.band.toShort(), assignment.millibels.toShort())
            }
            val mappingText = assignments.filter { it.requestedHz.isNotEmpty() }.joinToString(" · ") { assignment ->
                val centerHz = effect.getCenterFreq(assignment.band.toShort()) / 1_000
                val requestedLabels = assignment.requestedHz.joinToString("/") { it.toString() + "Hz" }
                requestedLabels + "→" + centerHz + "Hz " + (assignment.millibels / 100f) + "dB"
            }

            val enableCode = effect.setEnabled(true)
            val attached = SessionZeroAttachmentPolicy.isAttached(
                enableCode == AudioEffect.SUCCESS,
                effect.enabled,
                effect.hasControl(),
            )

            if (!attached) {
                release()
                return EqualizerApplyResult(
                    EqualizerStatus.DEGRADED,
                    "EQ not attached",
                    "EQ ownership or enable confirmation was lost; released the effect.",
                )
            }
            EqualizerApplyResult(
                status = if (attached) {
                    EqualizerStatus.ATTACHED
                } else {
                    EqualizerStatus.DEGRADED
                },
                implementation = "Session 0 EQ · " +
                    effect.descriptor.name +
                    " · " +
                    effect.numberOfBands +
                    " device bands · " +
                    (range[0] / 100f) +
                    "…" +
                    (range[1] / 100f) +
                    " dB",
                message = if (attached) {
                    "EQ attached · " + mappingText
                } else {
                    "EQ opened but LouderMe does not have full control · " + mappingText
                },
            )
        }.getOrElse { error ->
            release()
            EqualizerApplyResult(
                status = EqualizerStatus.UNSUPPORTED,
                implementation = "No usable session-0 Equalizer",
                message = error.message ?: error::class.java.simpleName,
            )
        }
    }

    /** Revalidate ownership without setting EQ parameters or allocating effects. */
    fun hasActiveEffect(): Boolean =
        runCatching {
            equalizer?.let { it.enabled && it.hasControl() } == true
        }.getOrDefault(false)

    fun disable() {
        runCatching { equalizer?.setEnabled(false) }
    }

    fun release() {
        runCatching {
            equalizer?.let { if (it.hasControl()) it.setEnabled(false) }
        }
        runCatching { equalizer?.release() }
        equalizer = null
    }
}
