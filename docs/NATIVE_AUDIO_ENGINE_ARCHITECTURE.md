# Michel's Lab Audio Engine — native DSP and platform routing

Status: **Portable native C++ DSP plus experimental Windows PCM bridge and unsigned lab driver source; stable Windows global routing remains unimplemented.**
Decision date: 2026-10-08. Owner: LouderME / Michel's Lab.

## Product decision

LouderME's distinctive product capability must be a **Michel's Lab-owned audio processing engine**. External Equalizer APO installation must not be necessary for the **future native engine**. Existing production Windows releases still rely on Equalizer APO and must say so; do not silently suggest the new experimental DSP already affects Windows system audio.

## Separated responsibilities

1. **DSP kernel (native/audio-engine)**: portable C++17 normalized float PCM, seven peaking biquads, smoothed gain 100–300%, and full-scale bounded soft limiting. Pure processing; no audio input/output, device selection, driver or permissions.
2. **Platform integration**: obtains the lawful source stream, handles formats and clock/latency, routes samples through the DSP, delivers result exactly once, handles device changes, recoverability and bypass. *Required for any audible product effect.*
3. **Control plane**: UI process + settings service communicates with the audio backend safely; versioned parameters and a thread-safe message queue will be needed before use in a low-latency callback. User configuration remains local.
4. **Installer/update**: platform-specific privileges, driver components and rollback. Never secretly replace Windows default device, register kernel drivers, or enable capture/recording.
5. **Measurements**: latency, CPU, buffer underruns, continuity across device changes, full-scale peaks, EQ response and bit-exact disabled/bypass path where feasible.

## Windows native system-wide integration decision

Microsoft supports OEM/third-party **custom user-mode Audio Processing Objects (APO)** integrated with the Windows audio engine. For Windows 11 21H2+, componentized APO packages require `Class=AudioProcessingObject`; Windows 10 uses `Class=SoftwareComponent`. Per Microsoft implementation docs, componentized APO registration must be tied to a PnP audio-device component; it **cannot simply be globally registered for arbitrary unrelated audio drivers**. Installation/signing and endpoint compatibility therefore need a real feasibility prototype on a Windows test system.

Candidate routes (not interchangeable):
- **A. Custom Windows APO extension** attached to supported endpoint/driver combinations. Lowest conceptual latency and native Windows effect route when supported, but device-bound registration/packaging means universal coverage is not automatic.
- **B. Michel's Lab signed virtual audio endpoint** (research Microsoft's SysVAD sample): direct render stream to our endpoint, apply the same DSP, output to the user's chosen physical endpoint through a reliable bridge. More explicit cross-app routing, but the app must manage default output selection, driver packaging/signing, unplug/device changes, exclusive-mode streams, format/latency and feedback/loop prevention. Administrative install and Windows hardware signing may be required.
- **Do not call WASAPI loopback capture a global processing solution by itself**: capturing the post-mix output does not insert processed samples back into other apps' original output path; naïve capture-and-replay introduces double audio/feedback and delay.

**Preferred first Windows integration prototype:** a Michel's Lab-owned **signed virtual render endpoint** plus low-latency user-mode DSP bridge to the selected physical output. This offers an explicit user-controlled signal path for many shared-mode Windows applications without requiring installation of Equalizer APO. Use Microsoft's SysVAD sample for WDK engineering reference, not as an untested production driver. A custom per-device APO remains an alternative for compatible endpoints. Final selection is contingent on measurable working prototypes, reliable installation/uninstall/rollback, driver signing and physical-device testing; do not assume virtual routing is already achievable on every PC. The user-visible label “Native Global Boost” may only show Active when processed OS output is confirmed. Keep fallback explicit, not disguised.

Windows audio in WASAPI exclusive, DRM-protected, offload and driver-specific paths may bypass third-party system effects; do not promise universal effects.

Official references:
- https://learn.microsoft.com/en-us/windows-hardware/drivers/audio/implementing-audio-processing-objects
- https://learn.microsoft.com/en-us/windows-hardware/drivers/dashboard/deploying-audio-processing-objects
- https://learn.microsoft.com/en-us/samples/microsoft/windows-driver-samples/sysvad-virtual-audio-device-driver-sample/

## Android native integration and platform limit

The current Android app can control **actual media device volume** with AudioManager; that is not custom DSP on all other apps' PCM.

Android `AudioEffect` targets the specific `AudioTrack`/`MediaPlayer` audio session. Session-0 global-mix effect attachment is deprecated, and a regular application cannot unconditionally intercept and modify every third-party app's audio. `AudioPlaybackCapture` requires permission through `MediaProjection` and may only capture audio that the source app allows. Treat user capture consent, DRM/content policy and app opt-out as hard constraints; do not market “works with every app” or silently record audio.

Native DSP can serve streams LouderME itself legitimately owns, or opt-in permitted sources with a clearly stated limited scope. A universal Android system-effect route would require privileged/OEM integration outside normal Play-app capabilities.

Official references:
- https://developer.android.com/reference/android/media/audiofx/AudioEffect
- https://developer.android.com/media/platform/av-capture

## DSP core v1: exact scope

Implementation: `native/audio-engine/include/louderme/AudioEngine.hpp` and `src/AudioEngine.cpp`.

- Mono to eight-channel interleaved float32 PCM; 8–384 kHz; preallocated filter state.
- Gain 100–300%, one scalar across channels with 5 ms exponential smoothing; gain disabled = unity.
- Seven equalizer peaking bands (60/150/400/1000/2500/6000/12000 Hz; Q=1.2; gains clamped to ±10 dB). When disabled, bypass. EQ on/off and live band changes now transition through preallocated 5 ms crossfades; rapid off/on events preserve active wet filter history. These are synthetic DSP guarantees, not proof of physical click-free sound.
- Soft limiting begins at magnitude 0.88 and stays within ±1.0 PCM to mitigate hard digital clipping. This is **not** true-peak / lookahead limiting and can introduce distortion on high-level input; it does not guarantee hearing safety or prevent clipping after hardware gain.
- `process()` does not allocate memory. Setters remain audio-thread-owned; the Windows bridge already publishes immutable latest-wins controls to its capture callback. The additive checked ABI binds available float sample count to the engine's exact channel count and rejects incomplete/overflowing frames and invalid controls before modifying PCM. Managed SafeHandle protects in-flight calls during teardown; it does not authorize concurrent setters. Repeated EQ retargets coalesce until the active finite 5 ms bank fade completes. No device-wide acceptance is inferred.
- All PCM remains local; core does not open devices, access networking, record audio or modify OS volume.

Tests: portable synthetic PCM checks for unity, boost, EQ frequency response, channel isolation, invalid inputs and output range. GitHub Actions builds/tests on Windows and Linux.

## Milestones remaining

1. M1: pass native DSP CI (Windows/Linux) + numeric/audio test vectors and real-time CPU profiling. **DSP implementation, not a system-wide replacement.**
2. M2: implement/control native Windows driver/endpoint adapter with verified real audio and audible 100–300% boost + EQ; device-switch, uninstaller, rollback, 48/44.1/96k, Bluetooth/headphones and non-admin runtime tests.
3. M3: integrate with Windows UI and updater, retire required user-installed Equalizer APO only when the verified native adapter works; preserve legacy fallback until then. Ship with required signing and explicit user consent.
4. M4: Android session-owned native processing and truthful availability state; evaluate opt-in restricted capture where allowed without falsely promising global.
5. M5: end-to-end latency/quality evidence, packaged user testing and explicit versioned release. Michel's visual review occurs after publication, not as a pre-release manual approval gate.

No new version is authorized by this architecture document.

### Granada EQ band index parity (2026-10-21)

Android and stable Windows already exposed the same 60/150/400/1000/2500/6000/12000 Hz seven-band order, but the experimental native C++ DSP previously used different center frequencies. That mapping has been corrected **only in the experimental DSP source**. Product gain arrays remain ordered, with 1 kHz at zero-based band index 3. C++ frequency-response tests check each real band, and a source contract test guards Android/Windows/native array equality. This does not claim equivalence of Android session-0 device hardware equalizer curves, Equalizer APO GraphicEQ interpolation, and the native Q=1.2 peaking filter shapes; it only aligns nominal centers and slider indices. No app binaries were published.

### Linked multichannel peak protection (2026-12-09 candidate)

The owned native PCM engine applies one instantaneous sample-peak reduction per frame across all lanes, using the existing soft knee and engagement fade. This preserves relative stereo/surround balance rather than independently saturating one speaker. Normalized dry PCM remains exact; finite out-of-range input is clamped before recursive EQ and NaN/Inf becomes zero. No lookahead, intersample true-peak, loudness, acoustic or signed-driver guarantee. Windows stable still uses its existing separately installed APO route. Candidate audit: [linked limiter](audits/GRANADA_2026-12-09_NATIVE_LINKED_LIMITER.md).
