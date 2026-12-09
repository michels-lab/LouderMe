# Windows stable listening safety — 2026-12-09

## Root cause and scope

Baseline `94131191de9fa2721feca0e51543fe6909d5583f` (after #195 integration); issue #196. Source inspection, not a reported physical incident. Normal Windows APO path remains separate from experimental native driver and OS 0–100% endpoint volume/mute. Old polls could miss A→B→A between snapshots; the prior asynchronous listening test did not restore synchronously when the form closed; ordinary Apply inside the probe could regenerate a stale Boost before attenuation; copied answer was not tied to exact configuration. Existing tests covered sampled identity and exact settings recovery but not event epochs, consent hash or close lifecycle.

## Candidate `b88a9e9219fa6d81e9e3785a04cbfe827395fb32`

- `PlaybackRouteEpoch.cs`, `AudioDeviceController.cs`: Windows render-default/selected-endpoint/format events update atomic revision; coherent refresh rejects an intervening event, user writes require exact displayed ID and revision. Polls remain; no default setter. Monitor-registration failure disables volume/mute writes and listening proof, rather than inventing continuity.
- `EqualizerApoEngine.cs`: bounded exact generated managed bytes, one direct include, strict UTF-8 and newline, two file SHA-256 values at consent. Only append -18 dB suffix under writer-exclusive handle; verify and roll back failed append. Live restoration checks prefix hash and exact known suffix, truncates suffix only, leaves external edits untouched. Historical tagged/legacy recovery still supported for known settings. Existing ACL, no new admin operation. No full transaction across external programs or protection against an OS crash during arbitrary partial file writes is claimed.
- `ApoListeningProbe.cs`, `MainForm.cs`: immutable lease, cancellation and synchronous close/disposal restore, explicit retry for uncertain restoration and startup recovery, edit/setup/updater guard, route checks during attenuation and answer, configuration hash recheck and invalidated evidence; no audio capture, raw PCM or new external telemetry. A user answer is scoped listening evidence, not measured gain.
- `Program.cs`, `desktop/tools/check_windows_settings_upgrade.ps1`: existing contract and exact installed EXE exercise synthetic file/epoch fixtures. No physical hardware or APO service accessed by these tests.

## Negative regressions and evidence

Reproduce transient default ABA, same-ID hotplug, selected-format and concurrent events, event during enumeration; stale consent/gain, duplicate direct include, malformed UTF-8, missing delimiter, simulated append interruption, exact BOM/LF preservation, externally changed bytes, close/cancel restoration, retry, stale receipt. CI in progress at candidate checkpoint; do not infer PASS from source. Physical route, actual COM notification scheduling, physical volume/mute and audible response remain open M07. File snapshots cannot detect every transient third-party change or recursive include; already scheduled audio/COM changes cannot be recalled atomically. No new driver, Developer Edition or release. Stable 0.1.15 Android / 0.1.21 Windows; distribution standby.

[PR #197](https://github.com/michels-lab/LouderMe/pull/197) · [Windows](https://github.com/michels-lab/LouderMe/actions/runs/48314303309) · [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48314303229) · [Android regression](https://github.com/michels-lab/LouderMe/actions/runs/48314303238).
