# Granada — Native gain route and evidence fence (2026-12-09)

Canonical #48; base f911b2296dbfb73382f403272ae079e24e45b0c3. Source #208 integrated as 609bc1f271cd66587ac70c53a76a5d218b95b2a3 after 4/4 exact workflows.

## Root causes and reproduction
- Direct 100/150 gain compared two receipts without a shared endpoint-format/volume/mute snapshot, cancellation during the separator, or dry repeat. A device gain change could explain a ratio; the two-tone check alone cannot distinguish it.
- Loopback RMS averaged channels before squaring. Local independent Python numerical calculation, 48 kHz, 440 Hz 0.025 amplitude plus opposite 880 Hz 0.08 amplitude: mono coherence 1.000, each lane 0.298275, peak 0.09814. Prior peak and matched-tone checks alone can accept this. One dirty 7.1 lane can also evade global coherence.
- Gain trusted the Passed flag and did not revalidate RMS/peak/coherence consistency. EQ had separate numeric checks. Cancellation was removed before direct monitor cleanup.

## Implementation and gates
Shared sampled physical-route fence for direct gain, EQ and one-shot probe; exact ID, format epoch, volume/mute and active physical route, cancellation through pauses/cleanup. Gain 100/150/100 repeat, common numeric phase policy; all-channel RMS and per-lane coherence, no raw sample retention. Regression fixtures in existing native bridge checks: contaminated stereo and 7.1, invalid snapshots, cancellation, forged metrics, repeat/duration/frequency failure. No new driver install, endpoint/default change, recording of user content, Android feature or release. Physical tests and signed disposable VM still require separate authorized resources; sampled fence cannot catch changes entirely between polls. Local git DNS failure and dotnet/pwsh unavailable: C# build and fixture execution await exact hosted CI; Python numeric reproduction is not a C# test. No independent agent dispatched.
