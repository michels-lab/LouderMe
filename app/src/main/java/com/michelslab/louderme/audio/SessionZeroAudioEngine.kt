package com.michelslab.louderme.audio

import android.media.audiofx.AudioEffect
import android.media.audiofx.DynamicsProcessing
import android.media.audiofx.LoudnessEnhancer

/**
 * Experimental compatibility engine.
 *
 * Android's public AudioEffect documentation explicitly says that attaching
 * insert effects to the global output mix through audio session 0 is deprecated.
 * Some vendor builds still support this path. LouderMe therefore treats a
 * successful attachment as "attached", not as proof that every external app is
 * being amplified. The target phone must be tested with real external playback.
 */
class SessionZeroAudioEngine : AudioEngine {
    private var loudnessEnhancer: LoudnessEnhancer? = null
    private var dynamicsProcessing: DynamicsProcessing? = null

    override fun enable(percent: Int): AudioEngineResult {
        val safePercent = BoostLevelPolicy.clamp(percent)
        val gainDb = BoostMath.percentToDb(safePercent)

        // Keep the already selected fallback for subsequent level changes.
        // Probing Loudness again while Dynamics is enabled would briefly
        // stack two independent global gains on the same output.
        val loudnessResult = runCatching {
            check(dynamicsProcessing == null) { "Dynamics fallback already selected" }
            val effect = loudnessEnhancer ?: LoudnessEnhancer(0).also {
                loudnessEnhancer = it
            }

            check(effect.hasControl()) { "Loudness effect is not controlled by LouderMe" }
            effect.setTargetGain(BoostMath.percentToMillibels(safePercent))
            val enableCode = effect.setEnabled(true)
            val hasControl = effect.hasControl()
            val enabled = effect.enabled
            val descriptor = effect.descriptor

            AudioEngineResult(
                status = if (SessionZeroAttachmentPolicy.isAttached(
                    enableCode == AudioEffect.SUCCESS,
                    enabled,
                    hasControl,
                )) {
                    AudioEngineStatus.ATTACHED
                } else {
                    AudioEngineStatus.DEGRADED
                },
                percent = safePercent,
                gainDb = gainDb,
                implementation = "Session 0 · ${descriptor.name} · ${descriptor.implementor}",
                message = if (SessionZeroAttachmentPolicy.isAttached(
                    enableCode == AudioEffect.SUCCESS,
                    enabled,
                    hasControl,
                )) {
                    if (safePercent >= PeakProtectionPolicy.ENABLE_FROM_PERCENT) {
                        "Engine attached. Android LoudnessEnhancer provides compression; current route and audible gain remain device-dependent."
                    } else {
                        "Engine attached. Audible gain on the current route remains device-dependent."
                    }
                } else {
                    "Effect exists, but LouderMe does not have full control of the engine."
                },
            )
        }

        if (loudnessResult.getOrNull()?.status == AudioEngineStatus.ATTACHED) {
            runCatching { dynamicsProcessing?.release() }
            dynamicsProcessing = null
            return loudnessResult.getOrThrow()
        }

        // A created effect that reports no ownership is not a working Boost.
        // Release it before trying DynamicsProcessing to avoid stacking effects.
        val previousLoudness = loudnessEnhancer
        if (previousLoudness != null) {
            runCatching { previousLoudness.setEnabled(false) }
            val released = runCatching { previousLoudness.release() }
            if (released.isFailure) {
                return AudioEngineResult(
                    AudioEngineStatus.ERROR, safePercent, gainDb,
                    "Effect teardown failed",
                    "Could not release the previous effect; refused to stack a second Boost backend.",
                )
            }
            loudnessEnhancer = null
        }

        val dynamicsResult = runCatching {
            val effect = dynamicsProcessing ?: DynamicsProcessing(0).also {
                dynamicsProcessing = it
            }

            check(effect.hasControl()) { "Dynamics effect is not controlled by LouderMe" }
            val protection = PeakProtectionPolicy.forPercent(safePercent)
            // Apply the limiter (including explicit OFF) at unity before
            // raising gain. If any setter throws, never claim or apply the
            // requested high gain without its configured protection.
            DynamicsGainTransition.apply(
                percent = safePercent,
                setGainDb = { effect.setInputGainAllChannelsTo(it) },
                setProtection = { profile ->
                    effect.setLimiterAllChannelsTo(
                        DynamicsProcessing.Limiter(
                            true,
                            profile.enabled,
                            0,
                            profile.attackMs,
                            profile.releaseMs,
                            profile.ratio,
                            profile.thresholdDbfs,
                            0f,
                        )
                    )
                },
            )
            val protectionNote = if (protection.enabled) {
                "Peak limiter ${protection.label.lowercase()} configured · ${protection.thresholdDbfs} dBFS · ${protection.ratio}:1"
            } else {
                "Peak limiter disabled below ${PeakProtectionPolicy.ENABLE_FROM_PERCENT}%"
            }

            val enableCode = effect.setEnabled(true)
            val hasControl = effect.hasControl()
            val enabled = effect.enabled
            val descriptor = effect.descriptor

            AudioEngineResult(
                status = if (SessionZeroAttachmentPolicy.isAttached(
                    enableCode == AudioEffect.SUCCESS,
                    enabled,
                    hasControl,
                )) {
                    AudioEngineStatus.ATTACHED
                } else {
                    AudioEngineStatus.DEGRADED
                },
                percent = safePercent,
                gainDb = gainDb,
                implementation = "Session 0 fallback · ${descriptor.name} · ${descriptor.implementor}",
                message = if (SessionZeroAttachmentPolicy.isAttached(
                    enableCode == AudioEffect.SUCCESS,
                    enabled,
                    hasControl,
                )) {
                    "Dynamics engine attached. $protectionNote. Compatibility can still vary by device."
                } else {
                    "Dynamics effect opened, but LouderMe does not have full control. $protectionNote."
                },
            )
        }

        if (dynamicsResult.getOrNull()?.status == AudioEngineStatus.ATTACHED) {
            return dynamicsResult.getOrThrow()
        }

        val advertised = runCatching {
            AudioEffect.queryEffects()
                .filter {
                    it.type == AudioEffect.EFFECT_TYPE_LOUDNESS_ENHANCER ||
                        it.type == AudioEffect.EFFECT_TYPE_DYNAMICS_PROCESSING
                }
                .joinToString { "${it.name} (${it.implementor})" }
        }.getOrDefault("none reported")

        // Clear gain before disabling/releasing a partially configured
        // fallback, including when the vendor rejects its limiter.
        runCatching { dynamicsProcessing?.setInputGainAllChannelsTo(0f) }
        runCatching { dynamicsProcessing?.setEnabled(false) }
        release()

        return AudioEngineResult(
            status = AudioEngineStatus.UNSUPPORTED,
            percent = safePercent,
            gainDb = gainDb,
            implementation = "No usable session-0 engine",
            message = buildString {
                append("Neither session-0 effect confirmed an enabled, controllable Boost. ")
                append("This device rejected the public session-0 compatibility path. ")
                append("Advertised effects: ")
                append(advertised.ifBlank { "none reported" })
                loudnessResult.getOrNull()?.let {
                    append(". Loudness opened without full control: ")
                    append(it.message)
                }
                dynamicsResult.getOrNull()?.let {
                    append(". Dynamics opened without full control: ")
                    append(it.message)
                }
                loudnessResult.exceptionOrNull()?.message?.let {
                    append(". Loudness: ")
                    append(it)
                }
                dynamicsResult.exceptionOrNull()?.message?.let {
                    append(". Dynamics configuration rejected (gain/limiter/control): ")
                    append(it)
                }
            },
        )
    }

    /**
     * Check that this service still owns an enabled session-0 effect after
     * Android changes the playback route. This does not certify audible gain.
     * If an implementation throws during device teardown, treat it as lost.
     */
    fun hasActiveEffect(): Boolean =
        runCatching {
            loudnessEnhancer?.let { it.enabled && it.hasControl() } == true ||
                dynamicsProcessing?.let { it.enabled && it.hasControl() } == true
        }.getOrDefault(false)

    override fun disable(): AudioEngineResult {
        runCatching { loudnessEnhancer?.setEnabled(false) }
        runCatching { dynamicsProcessing?.setEnabled(false) }
        release()

        return AudioEngineResult(
            status = AudioEngineStatus.OFF,
            percent = 150,
            gainDb = BoostMath.percentToDb(150),
            implementation = "Not attached",
            message = "Boost is off",
        )
    }

    override fun release() {
        runCatching { loudnessEnhancer?.release() }
        runCatching { dynamicsProcessing?.release() }
        loudnessEnhancer = null
        dynamicsProcessing = null
    }
}
