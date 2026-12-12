## 2026-12-12 Monterrey — endpoint/intent/render safety integrated; parent supervision, coherent DSP accounting and ordinary preflight

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #260 exact 5/5 SUCCESS merged bea700466d557eb6971f0d5219947e6a3256774c; #261 exact 3/3 SUCCESS merged e2ef7d8e22c68c64fe4ffa58bca6a2f598acc2d0; #262 exact 5/5 SUCCESS merged c7290d29ba76484f7f812a9b76cce4e1a96c8c5a. #263 parent heartbeat 8c8c5e30ac092893c20df3f2afbfabba340d222c, #264 coherent DSP accounting ae96b7824eeb5613df10d12b02602eb87d9c083b, #265 ordinary selected compatibility 07e1184b03f861a0960e71139f44d9eb803ad184: exact CI pending at last verification. #262 combined post-merge CI pending. Physical owner, signed disposable VM, external-app audio and actual target upgrades unverified.

- Re-read eight v2.0 Sources and live master/child rules. #260 exact da15a819e7500feb258b372d8666e9c6ea8143b8 Windows 48950548411, Android 48950548462, MSIX 48950548429, DSP 48950548407, WDK 48950548389 SUCCESS; merged bea700466d557eb6971f0d5219947e6a3256774c. Post-merge DSP 48951819467 and steward 48951819496 SUCCESS; superseded Windows/Android canceled. #261 exact 3f203508df5a4789f3484a3fad644e9aaaab720d Windows 48950899755, MSIX 48950899666, Android 48950899664 SUCCESS; merged e2ef7d8e22c68c64fe4ffa58bca6a2f598acc2d0. #262 exact 3727b429e8dbf3aff6cd6901afb6bc96d66d7bab Windows 48951101345, MSIX 48951101321, Android 48951101331, DSP 48951101378, WDK 48951101412 SUCCESS; job 150558272345 explicitly logged reset-masked zero/trickle progress regression PASS. No conflicting files; merged c7290d29ba76484f7f812a9b76cce4e1a96c8c5a.
- #263 root: live process and open pipes could conceal a hung management loop. Independent parent heartbeat, five seconds between valid telemetry, sticky timeout, terminal revokes controls, no revival by late data. Exact child and neutral lease preserved; readers/watcher off WinForms context. Deterministic regressions for silence, stalls, late/terminal and backward clock. 8c8c5e30ac092893c20df3f2afbfabba340d222c, two files +166/-23; CI pending. Not a full OS hang or physical proof.
- #264 root: three independent counters exposed half-published command history. Separate writer epochs, producer-only lock, callback no lock/wait/allocation, bounded management coherent snapshot and last valid fallback. GUI validates exact pending 0/1 and displays pending separately from processed/submitted. Negative partial and corrupt tuple fixtures, concurrent actual native DSP stress. ae96b7824eeb5613df10d12b02602eb87d9c083b, three files +143/-19; CI pending.
- #265 root: ordinary check stopped at generic SELECTION_REQUIRED while exact route selection was confined to controlled lab. Add metadata-only regular-app selector for both endpoints, exact identity refresh, reject replaced/duplicate devices, reuse cancellable selected preflight and check pair before/after child exit. Known error guidance and mounted compact UI regression. 07e1184b03f861a0960e71139f44d9eb803ad184, three files +266/-4; CI pending. No streams, default changes, driver or APO modification.
- Decisions: five-second parent heartbeat, coherent bounded counters, explicit ordinary read-only chooser. No independent agents executed, signing/install, hardware audio, Android features or release. MASTER_SYNC_BLOCKED: last verified live master 719139ccd7d4f2e6c3037b75e33d7d353de95bbf reports source c85d55b96d5e8a3c2e8867ae2d70f4e40e21aa6c; canonical Project Progress Governance workflow dispatch unavailable through connected tools; prior git DNS failure. No validated central receipt.
- Reentry: Converge #263 (Windows 48952072964, MSIX 48952072982, Android 48952072970), #264 (native 48952275342, WDK 48952275318, Windows 48952275330, MSIX 48952275372, Android 48952275323), #265 (Windows 48952571821, MSIX 48952571820, Android 48952571825). Check #262 post-merge 48952707603, 48952707583, 48952707549, 48952707626. Require exact head and nonoverlap before merge. Physical endpoint/volume/mute, direct A/B, signed disposable VM external-app gain/EQ/rollback, actual upgrades remain required. Distribution standby.

Evidence: [#260](https://github.com/michels-lab/LouderMe/pull/260) · [#261](https://github.com/michels-lab/LouderMe/pull/261) · [#262](https://github.com/michels-lab/LouderMe/pull/262) · [#263](https://github.com/michels-lab/LouderMe/pull/263) · [#264](https://github.com/michels-lab/LouderMe/pull/264) · [#265](https://github.com/michels-lab/LouderMe/pull/265) · [DSP](https://github.com/michels-lab/LouderMe/actions/runs/48951101378) · [WDK](https://github.com/michels-lab/LouderMe/actions/runs/48951101412).

## 2026-12-12 Monterrey — integrated WASAPI/updater safety; endpoint lifetime, native intent and render liveness

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #258 exact 5/5 SUCCESS merged 5d5eba4b8a0aea97487e6720fb0549ed817aa133; #259 exact 3/3 SUCCESS merged 59e086d0d1feb1da6b0defbfeb5d360d5168ddf2; combined Windows and Android SUCCESS. #260 owned endpoint snapshots da15a819e7500feb258b372d8666e9c6ea8143b8: LouderME Virtual Render Driver Lab CI 48950548389 IN_PROGRESS; LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked) 48950548429 SUCCESS; Michel's Lab native audio DSP CI 48950548407 SUCCESS; LouderMe Android CI & Direct Release 48950548462 SUCCESS; Build LouderMe Desktop for Windows 48950548411 SUCCESS. #261 native route intent/accepted effects 3f203508df5a4789f3484a3fad644e9aaaab720d: LouderMe Android CI & Direct Release 48950899664 QUEUED; LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked) 48950899666 SUCCESS; Build LouderMe Desktop for Windows 48950899755 SUCCESS. #262 render liveness 3727b429e8dbf3aff6cd6901afb6bc96d66d7bab: Build LouderMe Desktop for Windows 48951101345 QUEUED; LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked) 48951101321 QUEUED; LouderME Virtual Render Driver Lab CI 48951101412 IN_PROGRESS; Michel's Lab native audio DSP CI 48951101378 QUEUED; LouderMe Android CI & Direct Release 48951101331 QUEUED. Signed disposable VM, external app audio, actual target upgrade and owner physical acceptance remain unverified.

- #258 exact c013ba118d1563083c98dbdd39e89d05374b7078 completed native DSP 48948579784, WDK 48948579791, Windows 48948579872, MSIX 48948579850 and Android 48948579841 SUCCESS. Merged 5d5eba4b8a0aea97487e6720fb0549ed817aa133; post-merge native DSP 48950201171 and steward 48950201113 SUCCESS; superseded Windows/Android canceled. #259 exact 7f5c7bdaad9c50ec3533cc809395e86354948f88 Windows 48948698123, MSIX 48948698119 and Android 48948698120 SUCCESS; merged 59e086d0d1feb1da6b0defbfeb5d360d5168ddf2. Combined Windows 48950209256 and Android 48950209201 SUCCESS. Steward 48950209162 publication failed specifically competing_inventory_snapshot, not functional test failure; did not force overwrite.
- #260: inspected pinned NAudio 3.1.0 source 0aaef29d04bec9567bdf2f669036fabecc33a2e2. MMDeviceCollection itself is disposable and each enumeration/index access creates a fresh caller-owned wrapper. Bridge LINQ could recreate and abandon wrappers, independent tone selected one while losing others, and desktop discovery did not dispose collections. Shared RenderEndpointSnapshot materializes once, releases collection immediately, owns all wrappers until consumers finish; deterministic cleanup on partial materialization or disposal failure, three standalone default-role queries now scoped. Regression covers exact object identity, repeated enumeration without reactivation, partial acquisition, collection failure and individual cleanup failure. Source da15a819e7500feb258b372d8666e9c6ea8143b8, seven files +160/-21. Managed native CI job 150556447885 explicitly logged PASS twice; Windows and applicable candidate workflow results above. No device resource measurement claimed.
- #261: native lab start and high-gain dialogs ran before reserving operation ownership. Introduce a single UI intent lease across modal consent and awaited PCM receipt for startup, Boost, EQ and reset; owner dialogs default No, immutable selected snapshot, Stop/Close revoke without transferring ownership, stale results cannot publish. Separate staged EQ values from last submitted PCM controls bound to exact session epoch. Device-free regression covers nested modal actions, stale selection, denial, revocation, late disposal and stale summary. Source 3f203508df5a4789f3484a3fad644e9aaaab720d, two files +198/-63. No physical or production/Store acceptance.
- #262: FIFO watchdog renewed its deadline on resets even with no submitted audio. Separate retained-cohort deadline from actual-submitted liveness quota (up to 50 ms, existing 3s/10s windows). A discard alone cannot renew liveness; retain legitimate recovery after real progress and idle handling, reject sample-rate drift. Negative zero/trickle across resets and stranded tail vectors; positive real-progress recovery. Source 3727b429e8dbf3aff6cd6901afb6bc96d66d7bab, one file +85/-27. Exact CI above, not a physical proof.
- Decisions: bound owned enumeration to 4096 endpoints and release every materialized wrapper, one native UI intent, default-deny audible modal, epoch-bound submitted summary, reset-independent liveness. No hardware, signing, independent agent execution, release/version change, or Android feature. Current master 3a99ae2219c0bab0bcea60ab89495bf2f78ff7cc still reports LouderMe source c85d55b96d5e8a3c2e8867ae2d70f4e40e21aa6c; MASTER_SYNC_BLOCKED retained (canonical validator dispatch unavailable through connected tools; prior DNS failure). No central publication receipt.
- Reentry: Converge #260 exact da15a819e7500feb258b372d8666e9c6ea8143b8 WDK 48950548389; #261 exact 3f203508df5a4789f3484a3fad644e9aaaab720d Windows 48950899755 / MSIX 48950899666 / Android 48950899664; #262 exact 3727b429e8dbf3aff6cd6901afb6bc96d66d7bab native 48951101378 / WDK 48951101412 / Windows 48951101345 / MSIX 48951101321 / Android 48951101331. Merge only fully validated nonoverlapping candidates and recheck integrated source. Actual Windows selected endpoint/volume/mute, native direct A/B, signed disposable VM external-app gain/EQ/rollback and owner target upgrades remain required. Distribution standby.

Evidence: [#258](https://github.com/michels-lab/LouderMe/pull/258) · [#259](https://github.com/michels-lab/LouderMe/pull/259) · [#260](https://github.com/michels-lab/LouderMe/pull/260) · [#261](https://github.com/michels-lab/LouderMe/pull/261) · [#262](https://github.com/michels-lab/LouderMe/pull/262) · [endpoint native CI](https://github.com/michels-lab/LouderMe/actions/runs/48950548407) · [intent Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48950899755) · [render native CI](https://github.com/michels-lab/LouderMe/actions/runs/48951101378).

## 2026-12-12 Monterrey — integrated native negotiation, surround A/B, explicit preference recovery; WASAPI ownership and updater safety

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #254 driver negotiation, #255 explicit live neutralization, #256 native speaker-specific A/B, #257 explicit preference recovery each exact 3/3 SUCCESS and merged. Latest functional merge 37da8b13c858ea2997470649057c91ff7597038f. #258 WASAPI format-client ownership c013ba118d1563083c98dbdd39e89d05374b7078: Build LouderMe Desktop for Windows 48948579872 IN_PROGRESS; LouderME Virtual Render Driver Lab CI 48948579791 IN_PROGRESS; LouderMe Android CI & Direct Release 48948579841 IN_PROGRESS; Michel's Lab native audio DSP CI 48948579784 SUCCESS; LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked) 48948579850 SUCCESS. #259 final updater consent 7f5c7bdaad9c50ec3533cc809395e86354948f88: Build LouderMe Desktop for Windows 48948698123 IN_PROGRESS; LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked) 48948698119 IN_PROGRESS; LouderMe Android CI & Direct Release 48948698120 IN_PROGRESS. #257 post-merge File Steward - tracked-tree audit 48948417703 SUCCESS; LouderMe Android CI & Direct Release 48948417707 QUEUED; Build LouderMe Desktop for Windows 48948417833 SUCCESS. Physical Windows/Android, signed VM, actual target upgrades still unverified.

- Re-read eight v2.0 Sources, master/child rules, current main, open PRs/issues and official release. Windows first; distribution standby. #254 exact 59a9c71e446dbd001c858d5538f16d598243f5f7 native DSP 48946227716, Android 48946227712 and full WDK 48946227710 SUCCESS (source derivation, host C++ relay/frame clock, unsigned driver, INF/CAT). Merged 774c8610a0e272d95e11b375675611a9f6bdb2af; integrated native DSP 48947078897, Android 48947078845 and steward 48947078877 SUCCESS. No signed or installed driver claim.
- #255 (#192): recovered OFF selections can coexist with active +9.54 dB managed APO, preventing neutral restore. New explicit live-off action captures exact linked file fingerprint, owns modal consent, revalidates under writer, reuses neutral builder and rollback without writing preferences, foreign filters, or device volume. Real isolated-file regressions reject stale/replayed consent, changed main, foreign/diagnostic/duplicate/disconnected profiles and injected write failure. Exact c3626af98071907ae04e3df89c2092ad1c94eb7c Windows 48947038014, MSIX 48947038009, Android 48947038010 SUCCESS; merged 8f7579eb431900bdc4500c70ff6b742bdaac2936. Its superseded Windows/Android post-merge runs cancelled; steward passed; newer combined #256 runs passed.
- #256: direct A/B previously rejected surround; whole phase float buffers exceeded converter packet cap at high rates. Add named full-range speaker selection and standard mono/stereo/5.1 rear/side/7.1 masks before consent, exclude LFE, stream C++ in 4096-frame packets, verify per-lane gain/EQ and exact inactive-lane silence. One bounded 5-second output buffer, 192 kHz 8-channel float fixture and independent PCM32 reader. Fixed nested fixture variable shadowing in predecessor be0eb714. Exact df8b218461b125ec973d34713cb288a692cfd4d2 Windows 48947432322, MSIX 48947432343, Android 48947432319 SUCCESS; merged 2649d5700997097edec75f0c38e1359bcf8673c4. Integrated Windows 48947942910, Android 48947942844 and steward 48947942870 SUCCESS. Installed and portable DSP and visual geometry validated; physical speaker sound remains unverified.
- #257 (#192): ordinary saves could implicitly publish recovered previews or repair newly damaged history without consent. Gate ordinary persistence under writer lock (healthy history or virgin state), retain deliberate repair/import and neutral lease, block effect edits during recovery but permit session-only output/volume selection. Actual isolated corrupt primary + live 300% fixture proves ordinary edits rejected, explicit neutralization preserves every generation, repair preserves corrupt bytes and saved 300% selection disabled, normal saves resume; late backup damage and virgin save checked. Windows job 150547822285 explicitly logged all recovery assertions PASS. Exact 0152eb1efbfb98c9ca8cdc9bafc4ad6e997c511b Windows 48947853659, Android 48947853745 and MSIX 48947853658 SUCCESS; merged 37da8b13c858ea2997470649057c91ff7597038f. Integrated Windows 48948417833 SUCCESS; remaining integrated status above.
- #258: NAudio 3.1.0 upstream tag 0aaef29d04bec9567bdf2f669036fabecc33a2e2 proves MMDevice.AudioClient creates a caller-owned client on EVERY read, MixFormat caches per client, and device disposal does not dispose those clients. 16 fresh format observations in five consumers now use one shared EndpointMixFormat owner (new client, read managed format, deterministic disposal). Avoid cached format epochs and callback changes. 2048 alternating format fixture and injected activation/read failure check deterministic ownership; independent tone links only observer, not DSP. First head 9aad6af0 failed driver static guard 48948495800 expecting obsolete expression; preserved guard intent and added negative obsolete-access assertions. Final c013ba118d1563083c98dbdd39e89d05374b7078; derivation host job 150550157368 SUCCESS; full exact statuses above. No actual hardware COM resource measurement claimed.
- #259 (#202): installer session checked eligibility before synchronous handoff notification; observer could change eligibility without cancel or selection change before shell launch. Separate competing audio state from session-owned handoff fence, revalidate eligibility and lease/selection after notification. Negative session + real WinForms controller fixtures require no launch, release prepared file, preserve valid selection and permit retry. Exact 7f5c7bdaad9c50ec3533cc809395e86354948f88, three files +55/-2, CI statuses above. No real target upgrade claim.
- Decisions: live-off independent of preferences; named full-range speaker tests exclude LFE; explicit repair, temporary route session-only; per-observation COM lifetime, final updater eligibility recheck. No independent agents executed, no physical audio or UAC testing, no signing, version changes, Android features or release. MASTER_SYNC_BLOCKED: live master 3a99ae2219c0bab0bcea60ab89495bf2f78ff7cc still reports LouderMe source c85d55b96d5e8a3c2e8867ae2d70f4e40e21aa6c. Prior local git DNS failure; available connector does not expose workflow_dispatch for the canonical Project Progress Governance validator/receipt. No validated central publication. Preserve local evidence and reconcile via canonical validator.
- Reentry: Converge #258 at c013ba118d1563083c98dbdd39e89d05374b7078 (native DSP 48948579784, WDK 48948579791, Windows 48948579872, MSIX 48948579850, Android 48948579841) and #259 at 7f5c7bdaad9c50ec3533cc809395e86354948f88 (Windows 48948698123, MSIX 48948698119, Android 48948698120). Check #257 combined post-merge Windows 48948417833, Android 48948417707, steward 48948417703; no merge until all applicable exact CI and noninterference verified. Physical owner endpoint/volume/mute, direct A/B, signed disposable VM external-app gain/EQ/rollback and target upgrades remain required. Distribution standby.

Evidence: [#254](https://github.com/michels-lab/LouderMe/pull/254) · [#255](https://github.com/michels-lab/LouderMe/pull/255) · [#256](https://github.com/michels-lab/LouderMe/pull/256) · [#257](https://github.com/michels-lab/LouderMe/pull/257) · [#258](https://github.com/michels-lab/LouderMe/pull/258) · [#259](https://github.com/michels-lab/LouderMe/pull/259) · [WDK](https://github.com/michels-lab/LouderMe/actions/runs/48946227710) · [recovery Windows](https://github.com/michels-lab/LouderMe/actions/runs/48947853659) · [integrated Windows](https://github.com/michels-lab/LouderMe/actions/runs/48948417833).

## 2026-12-12 Monterrey — PCM32 and explicit reapply integrated; connection ownership and driver negotiation

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #251 exact 5/5 SUCCESS merged 5f405f0c; #252 exact 3/3 SUCCESS merged 3cf90949; #253 exact 3/3 SUCCESS merged adee516e. #254 driver negotiation candidate 59a9c71e: Michel's Lab native audio DSP CI 48946227716 IN_PROGRESS; LouderME Virtual Render Driver Lab CI 48946227710 IN_PROGRESS; LouderMe Android CI & Direct Release 48946227712 IN_PROGRESS. #253 post-merge: Build LouderMe Desktop for Windows 48946294113 IN_PROGRESS; LouderMe Android CI & Direct Release 48946294108 IN_PROGRESS; File Steward - tracked-tree audit 48946294091 SUCCESS. Physical Windows/Android, signed disposable VM and actual target upgrades remain unverified.

- Re-read all eight v2.0 project Sources, current master/child policies and live repositories. Intake two open PRs (#251/#252), five issues. Both prior candidates passed exact CI: #251 fb6d7528 5/5 (48943613858, 48943613876, 48943613872, 48943613865, 48943614217); #252 e17b8744 3/3 (48944080334, 48944080270, 48944080248). Merged with expected heads as 5f405f0c2941c0cfd4fff545ce8390eb0cc63059 and 3cf90949a450586a32f1b40e712b19d91326ed94. Intervening main changes were only source-bound steward/progress reports; functional scopes nonoverlapping. #251 post-merge native DSP 48945455962 SUCCESS, steward 48945455983 SUCCESS; Windows/Android 48945455870/48945455873 cancelled by newer source. #252 combined Windows 48945462306 and Android 48945462312 SUCCESS. Steward 48945462124 failure specifically competing_inventory_snapshot, source scan succeeded and artifact retained; did not overwrite competing inventory.
- #253 source root: elevated connection reserved after modal consent and called ApplyProcessing after helper exit, saving/reapplying selected gain. Own lifecycle from modal through child exit; reject pending edits, installer handoff and native check, prevent normal user close/reentrant helper, independently observe successful configuration; connection never saves/applies new effects. Existing connected profile preserved; new link uses existing neutralization. Explicit reapply/edit required. Exact d68bded41a5e315db165deedc2d1c8f686cff922 passed Windows 48945720178, Android 48945720167 and MSIX 48945720160. Windows job 150540951455 explicitly logs PASS connection-only lifecycle, stale/reentrant starts, close protection, release on outcomes; installed/runtime gate passed. Merged adee516e2b793d367b298af7db096d53d92ed028. Actual UAC/helper execution on owner PC and forced OS shutdown not tested.
- #254 root: managed PCM32 support did not reach the pinned SysVAD exact format table. Inspected actual Microsoft source 2dc3fd3a0cc84a2933f2194e7ec0871584979071: DataRangeIntersection requires exact MaximumChannels; stock ranges PCM-only and maximum enlarged to 8 previously. Add 72 explicit formats per host/engine table (144 total entries), preserve stock stereo PCM16 and mode default indices, append 14 PCM/IEEE float channel-specific host/loopback ranges and attribute pointers; offload untouched. Bound render and loopback instances to one because existing destructive FIFO cannot mix/fan out multiple hardware streams; Windows shared-mode mixing occurs upstream. Strict full-width/24-in-32 precision at relay, reject zero/partial widths, validate independent source speaker positions and byte rates. C++ host vectors prove PCM32 wrap and malformed descriptors. Initial 52daf1b2 driver run 48946051299 failed stale literal assertion; updated guard to common full-width predicate and explicit PCM24 exception, added zero-float and partial packed vectors; final 59a9c71e446dbd001c858d5538f16d598243f5f7. Derivation + actual C++ FIFO and frame clock job 150542584796 SUCCESS, WDK/native/Android full status as above. No signed installed driver or actual negotiation claim.
- Decisions: explicit gain action after connection, exact format ranges and single hardware stream per direction in LAB; no new Android functionality, no driver signing/install, no release, no independent agent execution. Independent review recommended for physical signed VM and negotiation, especially actual Windows engine/loopback mode selection. MASTER_SYNC_BLOCKED: live master 42d7d97fa38bd0f7b821fa975195d58051bec164 still reports source c85d55b9. Earlier local git DNS failure; current connected tool inventory has no workflow_dispatch for canonical Project Progress Governance. No validated central publication; child evidence preserved for canonical reconciliation.
- Reentry: Converge #254 at 59a9c71e446dbd001c858d5538f16d598243f5f7 against current main after exact driver WDK 48946227710, native DSP 48946227716 and Android 48946227712; preserve failed predecessor 48946051299. Recheck #253 combined post-merge runs 48946294108, 48946294091, 48946294113. Validate actual negotiated endpoints, Windows volume/mute, direct A/B, signed disposable VM external-app gain/EQ/rollback and target upgrades with authorized operator. Distribution standby.

Evidence: [#251](https://github.com/michels-lab/LouderMe/pull/251) · [#252](https://github.com/michels-lab/LouderMe/pull/252) · [#253](https://github.com/michels-lab/LouderMe/pull/253) · [#254](https://github.com/michels-lab/LouderMe/pull/254) · [Windows connection CI](https://github.com/michels-lab/LouderMe/actions/runs/48945720178) · [driver CI](https://github.com/michels-lab/LouderMe/actions/runs/48946227710) · [native CI](https://github.com/michels-lab/LouderMe/actions/runs/48946227716).

## 2026-12-12 Monterrey — integrated modal guard, full-width native PCM32 and explicit audio reapply

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #249 post-merge 3/3 SUCCESS; #250 exact 3/3 SUCCESS, merged 3ecb2dd9, post-merge 3/3 SUCCESS. #251 full-width signed PCM32 +312/-107 in 10 files, exact fb6d7528 native DSP/Windows/MSIX SUCCESS, WDK/Android in progress. #252 read-only engine refresh and explicit committed reapply +92/-15 in 2 files, exact e17b8744 Windows/Android/MSIX in progress. Physical Windows/Android, signed disposable VM, and target upgrade remain unverified.

- Consulted the eight project Sources and live child/master rules; Windows-first, distribution standby. Intake 1 open PR (#250), 5 open issues; no congestion. #249 post-merge Windows 48940769053, Android 48940769150 and steward 48940769098 all SUCCESS. #250 exact b5724cce2e7597eea877190e6a31f95e2bfaa1ab Windows 48940944699, Android 48940944621, MSIX 48940944625 all SUCCESS, including installed historical/candidate Setup, runtime/rendered evidence and uninstall/preservation. Intervening main diffs were progress/report documents only. Merged exact head as 3ecb2dd90f7d2610890764e542cc42c5e3d5f0b5; post-merge Windows 48943034042, Android 48943034000 and steward 48943034019 all SUCCESS.
- #251 root: independent native bridge rejected full-width signed PCM32 despite supporting float32 and left-aligned 24-in-32. Add distinct basic/extensible signed PCM32 decode/encode; saturate in a wide integer before conversion, preserve bounded float32 DSP precision (not bit-perfect 32-bit processing), retain aligned24/format-identity rejection, share encoder with owned virtual stimulus while keeping separate independent source. Integrate preflight, physical stimulus, WASAPI virtual receiver, normal A/B and route epoch. Regressions cover signed rails, fragmented buffers, 1/2/6/8 channels, 44.1/48/96/192 kHz as applicable, direct native gain/EQ, and actual C++ streaming DSP. Exact fb6d7528ae86644fcc77964ca7f4e23419ce26d7, ten files +312/-107. Native DSP 48943613858 SUCCESS: managed bridge job 150534153823 logs signed PCM32 basic/extensible, actual C++ 275% 44100→48000 and 96000→48000; −4 dB EQ target/control ratios 0.631/0.983 and 0.631/0.982, respectively; no device. Windows 48943613876 SUCCESS, MSIX preflight 48943613872 SUCCESS, WDK 48943614217 and Android 48943613865 in progress at checkpoint. WDK derivation and real C++ relay host-stub job passed; no signed or installed driver claimed.
- #252 root: Refresh engine invoked ApplyProcessing, which could save selections, rotate preference generations and reapply gain from an inspection request. Separate observational refresh, explicitly named interrupted-test recovery, and explicit reapply of committed settings. Reuse current application path without Save; require valid primary and both backups, exact revision and matching validated values; reject recovery/unsaved previews; keep Store blocked. Actual isolated APO file regressions check observational no-write, reapply without changing any generations and rejected stale/damaged/recovered state. Exact e17b874417b90f72583370af87155705127cf7a7, two files +92/-15, Windows 48944080334, Android 48944080270, MSIX 48944080248 in progress. Independent files from #251; no physical audio proof.
- No new Android features, no version/release/driver signing, no owner machine access, independent agent execution or background work. Independent review of unresolved signed native audio architecture recommended; it cannot replace authorized VM/device evidence. Decisions: accept full signed PCM32 with honest float32 precision limit, make reapplication explicit and fail closed on unhealthy history. Actual audio hardware, nested APO includes, external unrelated writers and target update remain unverified.
- MASTER_SYNC_BLOCKED: live master 42d7d97fa38bd0f7b821fa975195d58051bec164 still reports source c85d55b9; git ls-remote failed DNS (Could not resolve host: github.com), dotnet/pwsh absent locally, available connector has no canonical Project Progress Governance workflow dispatch. No validated central publication or master handoff.
- Reentry: Converge #251 exact fb6d7528 (WDK 48943614217, Android 48943613865 pending) and #252 exact e17b8744 (Windows 48944080334, Android 48944080270, MSIX 48944080248 pending). Merge only after exact applicable CI and noninterference review; if necessary reconcile integrated source and rerun combined checks. Run actual Windows selected-endpoint/volume/mute, direct A/B, signed disposable VM external-app gain/EQ/rollback and target upgrades with authorized operator. Distribution standby.

Evidence: [#250](https://github.com/michels-lab/LouderMe/pull/250) · [merged source](https://github.com/michels-lab/LouderMe/commit/3ecb2dd90f7d2610890764e542cc42c5e3d5f0b5) · [#251](https://github.com/michels-lab/LouderMe/pull/251) · [native CI](https://github.com/michels-lab/LouderMe/actions/runs/48943613858) · [installed Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48943613876) · [#252](https://github.com/michels-lab/LouderMe/pull/252) · [reapply Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48944080334).

## 2026-12-12 Monterrey — comparable APO listening integrated; protect modal baseline

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #249 exact 27b5b67f Windows/Android/MSIX 3/3 SUCCESS, merged 1f8f5933. Post-merge: Build LouderMe Desktop for Windows 48940769053 IN_PROGRESS; File Steward - tracked-tree audit 48940769098 SUCCESS; LouderMe Android CI & Direct Release 48940769150 IN_PROGRESS. #250 exact baseline read protection during consent and answer, three files +113/-34, candidate b5724cce: Build LouderMe Desktop for Windows 48940944699 QUEUED; LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked) 48940944625 QUEUED; LouderMe Android CI & Direct Release 48940944621 IN_PROGRESS. Physical Windows/Android, signed disposable VM and target upgrade remain unverified.

- Consulted all eight v2.0 Sources, current child/master contracts, exact PR/diff/CI, real main refs and latest official distribution tag. Intake: 1 open PR (#249), 5 open issues, no congestion. The two intervening main commits were progress/steward documentation only. #249 exact 27b5b67fa483fd14324fdf9d1e0d9d3dc460754a Windows 48939845683, Android 48939845745, MSIX 48939845737 all SUCCESS. Verified installed Windows historical/candidate Setup, settings/APO contracts, runtime/rendered evidence and uninstall/preservation steps; merged with expected head 1f8f593334e69ebada66b09fdb7af26d8cf46d4e. No new hardware/physical proof.
- #250 root: equal before/after fingerprints around the consent and answer modal windows did not exclude external configuration ABA writes. Reused exact baseline validation and existing ConfigReadLease; pin both files read-only during consent and restored answer, release before exclusive attenuation writer and revalidate fingerprint at the remaining read/write transitions. Only explicit Yes/No qualifies. Actual isolated-file regression tests concurrent write/replacement rejection, stale fingerprints and released handles. Three files +113/-34, b5724cce2e7597eea877190e6a31f95e2bfaa1ab, exact CI as above. Nested includes and transient read/write transition changes remain unproven. No separate product or driver, no audio capture, no Android feature or version/release mutation.
- Reviewed existing perspective notes 2026-12-09_NATIVE_ROUTE_CONTINUITY and 2026-12-09_WINDOWS_LISTENING_SAFETY: their ABA/ownership/physical evidence recommendations are consistent with the actual source and regression; these are prior one-assistant perspectives, not independent agent execution. Independent review recommended for unresolved signed native routing/physical gate; it cannot substitute for the authorized VM/device.
- MASTER_SYNC_BLOCKED: live master ae5fa0b19d39556c2793f0b0dacf5b22ae7835f1 still reports source c85d55b9; git ls-remote failed DNS (Could not resolve host: github.com), local dotnet/pwsh absent, available connector has no canonical Project Progress Governance workflow dispatch. No validated central publication or master handoff.
- Reentry: Converge #250 exact b5724cce, Windows 48940944699, Android 48940944621 and MSIX 48940944625; merge only after exact CI. Recheck #249 post-merge Windows 48940769053, Android 48940769150, steward 48940769098. Run actual Windows selected-endpoint/volume/mute, direct A/B, signed disposable VM external-app gain/EQ/rollback and target upgrades with authorized operator; keep distribution standby.

Evidence: [#249](https://github.com/michels-lab/LouderMe/pull/249) · [#250](https://github.com/michels-lab/LouderMe/pull/250) · [merged source](https://github.com/michels-lab/LouderMe/commit/1f8f593334e69ebada66b09fdb7af26d8cf46d4e) · [exact candidate](https://github.com/michels-lab/LouderMe/commit/b5724cce2e7597eea877190e6a31f95e2bfaa1ab) · [installed Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48939845683) · [candidate Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48940944699).

## 2026-12-11 Monterrey (campaign crosses midnight) — integrated installer/APO and comparable audio restoration

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #246 protected APO listening files 80bf8744 exact 3/3 SUCCESS, integrated 123fcef6; prior prolonged Windows run cancelled. #248 exclusive installer handoff d5a13e9f exact 3/3 SUCCESS, integrated 5be78ac7, post-merge 3/3 SUCCESS. #247 post-merge 3/3 SUCCESS. #249 stable APO output/volume comparable consent through answer and neutral APO lease through preference restore publication, six files +295/-105. Initial 3c95d776 Windows/MSIX failed CS0136 fixture name collision; corrected 27b5b67f. Corrected Windows build, settings and APO contracts SUCCESS; full Windows installed, Android and MSIX CI running. No physical native/global audio, signed disposable VM or target upgrade acceptance.

- #247 post-merge Windows 48932498566, Android 48932498647, steward 48932498620 SUCCESS.
- #246 exact combined 80bf874432aaedb21da370f50083559de6c6591f Windows 48932572040, Android 48932572049, MSIX 48932571994 SUCCESS; clean expected-head merge 123fcef690be807b47371d544d16dd7cb525a5cb. Prior 48930416219 cancelled, no diagnosed cause of prolonged installed validation; post-merge Windows 48938926878/steward 48938926909 SUCCESS, Android 48938926862 cancelled by newer main work.
- #248 original f9d4880f Windows 48932357686, Android 48932357678, MSIX 48932357698 SUCCESS. Reconciled three nonoverlapping paths onto #246, candidate d5a13e9ffdfb6f53b2ddd0d76ca8b0aa26fb7188 exact Windows 48938955828, Android 48938955649, MSIX 48938955627 SUCCESS; merge 5be78ac7b38848086c154e21fda3bfe6152e8908. Post-merge Windows 48939397509, Android 48939397467 and steward 48939397448 SUCCESS.
- #249 root defects: stable APO listening proof allowed endpoint volume/mute changes (including ABA) during consent/test/answer; boolean restore neutrality check released managed config handles before publication. Dedicated endpoint lease subscribes before baseline and keeps route/volume notification latch through answer, reuses existing route epoch, reserves diagnostic before modal consent, leaves emergency mute/volume usable, restores on invalidation, no evidence for cancelled answer. Preference store takes existing neutral config read lease under exclusive preferences writer gate through verified publication/cleanup, rejects nonneutral, Store bypasses APO. No absent-file handle pin can prove nonexistence throughout. Actual fixture attempts APO managed/main writes at primary-rename boundary, verifies rejection, disabled selections, release on success/failure and prior primary preservation. Six files +295/-105. Initial 3c95d7761d75dc6c175b27dca18c05eb9ac9f2e6 failed Windows 48939645700 and MSIX 48939645487, compiler CS0136 local denied collision in regression fixture. Corrected local name only, exact 27b5b67fa483fd14324fdf9d1e0d9d3dc460754a. Corrected Windows 48939845683 build, atomic settings and APO contract steps SUCCESS; full installed validation pending. Android 48939845745 and MSIX 48939845737 running. No hardware opened by fixtures, no recording, default change, driver install, separate Developer Edition or release.
- MASTER_SYNC_BLOCKED: live master e61f7c4f6302c54ae91d07d32801b9336bbbfa8b still reports LouderMe source c85d55b9. Existing GitHub Actions alternative used for actual product checks; connector lacks canonical Project Progress Governance dispatch. Prior local git DNS failed and dotnet/csc/pwsh unavailable. No validated central publication.
- Reentry: Converge #249 exact 27b5b67f Windows 48939845683, Android 48939845745 and MSIX 48939845737, merge only with exact CI. #248 post-merge 3/3 SUCCESS. Then owner/authorized operator real endpoint/volume/mute, direct A/B, signed disposable VM external-app gain/EQ/rollback and target upgrades; no production release during distribution standby.

Evidence: [#246](https://github.com/michels-lab/LouderMe/pull/246) · [#248](https://github.com/michels-lab/LouderMe/pull/248) · [#249](https://github.com/michels-lab/LouderMe/pull/249) · [integrated installer](https://github.com/michels-lab/LouderMe/commit/5be78ac7b38848086c154e21fda3bfe6152e8908) · [corrected candidate](https://github.com/michels-lab/LouderMe/commit/27b5b67fa483fd14324fdf9d1e0d9d3dc460754a) · [exact installed APO CI](https://github.com/michels-lab/LouderMe/actions/runs/48932572040) · [exact combined installer CI](https://github.com/michels-lab/LouderMe/actions/runs/48938955828) · [corrected Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48939845683)

---

## 2026-12-11 Monterrey — native consent continuity and exclusive installer handoff

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #245 post-merge Windows/Android/steward 3/3 SUCCESS. #247 native direct A/B continuous route/volume/format fence before consent, one-shot bounded UI handoff and owned teardown: a624d34c exact Windows/Android/MSIX 3/3 SUCCESS, integrated eb301d18. #248 exclusive installer audio/settings/startup handoff with emergency volume/mute retained, f9d4880f MSIX SUCCESS; Windows build/initial contracts SUCCESS, full installed Windows/Android pending. #246 previous cdb47753 MSIX/Android SUCCESS, installed Windows validation prolonged and log 404 BlobNotFound; combined onto integrated #247 as 80bf8744, exact CI pending. No physical native/global audio, signed disposable VM or target upgrade acceptance.

- Consulted all eight v2.0 project Sources, live child/master contracts, PRs, issues, exact workflow runs, source HEAD and official stable release. Windows first; no new Android features, changes to user audio or registry, driver installation, physical test, release or independent reviewer execution.
- #245 post-merge Windows 48930379738, Android 48930379734 and steward 48930379805 SUCCESS. #246 previous cdb47753c1a093a8b94c1e4f2fb7e6cf2d628835 exact MSIX 48930416191 and Android 48930416229 SUCCESS; Windows 48930416219 job 150491099927 build, APO contract and bounded-process fixture SUCCESS; Validate installed LouderMe runtime and rendered evidence in progress since 04:26:18Z. At 04:45:14Z logs endpoint returned 404 BlobNotFound, actual subprocess causing prolonged validation unconfirmed. No claim success or diagnosed cause. 
- #247 root cause: direct A/B preflight and consent were separated from later worker route notifications; same-ID hotplug, format or volume ABA during modal approval could escape. One worker owns same selected COM endpoint and existing DirectPhysicalRouteFence before Ready, during bounded one-shot decision and through playback teardown, with immutable label only across UI thread; no PCM prep or APO lease before approval. Refuse affirmative decision before Ready, recheck route/token before and after consent, fail closed on denial/cancel/timeout/closing, await worker before another session. Discovery disposes each enumerated COM endpoint. Tests cover exact production latch ABA while awaiting consent, early/duplicate decision, route check failure, cancel/expiry. Three files +156/-35; a624d34c81f8fe7c8c8379fc93013c899772d8e4 exact Windows 48932014995, Android 48932015092, MSIX 48932014998 SUCCESS; Windows installed prepare/validate/uninstall and rendered evidence passed. Clean expected-head merge eb301d1852d2c4e30d1ccd053b88dedfc97a3c33 verified. Post-merge steward 48932498620 SUCCESS; Windows 48932498566 and Android 48932498647 running.
- #248 root cause: launch guard checked audio activity before opening installer but new effect, preferences and startup mutations were still possible during shell message pumping and after launch accepted. Single shared DesktopUpdateSession installation handoff begins before shell, rechecks active lease/selection after notifying observers, releases on failure/cancel or latches for session until restart. MainForm uses same state to block effect/output selection, APO connection/test, import/repair/export, startup transfer and native diagnostics; explicit startup post-consent recheck; deny update while read-only native diagnostic is still active. Ordinary volume/mute deliberately remain independent. Tests cover handoff before launch, nested cancellation, duplicate rejection, failed launch unlock and successful one-shot latch; actual two-surface UI fixture asserts shell callback cannot bypass state. Three files +126/-32; f9d4880f8d7680194fe25181559f3a9533f980fe exact MSIX 48932357698 SUCCESS, Windows 48932357686 compilation, updater publisher contract and APO contract SUCCESS; installed validation pending; Android 48932357678 running. Handoff applies to this app session only, not a cross-process installer mutex or proof of real upgrade.
- #246 converged non-overlapping two source paths onto current main 664347b14913f2ff1f7ef6bf47bd0198d5c2bdd5, including integrated #247, no force or overwrite: 80bf874432aaedb21da370f50083559de6c6591f. New exact Windows 48932572040 pending, MSIX 48932571994 and Android 48932572049 running. Old run still in progress at checkpoint; no cancellation/success claimed.
- MASTER_SYNC_BLOCKED: live master badba9352c317fbeb71d7117a6bf8b142e4d4b5c still reports LouderMe source c85d55b9. Available GitHub connector exposes read/rerun workflow tools, not canonical Project Progress Governance dispatch. Prior local git DNS failed and dotnet/csc/pwsh absent. No validated central publication. Independent reviewer recommended for prolonged Windows installed validation (logs unavailable), physical native route and canonical master receipt. No reviewer execution claimed.
- Reentry: Converge #246 exact 80bf8744 Windows 48932572040, Android 48932572049 and MSIX 48932571994; inspect prior prolonged 48930416219 only if completed logs become available. Verify #248 f9d4880f Windows 48932357686, Android 48932357678 and MSIX 48932357698, reconcile onto integrated main and run exact CI. Verify #247 post-merge Windows 48932498566, Android 48932498647. No new independent line until convergence. Then authorized real endpoint/volume/mute, direct A/B, signed disposable VM external app gain/EQ/rollback and target upgrades. Distribution standby.

Evidence: [#247](https://github.com/michels-lab/LouderMe/pull/247) · [#248](https://github.com/michels-lab/LouderMe/pull/248) · [#246](https://github.com/michels-lab/LouderMe/pull/246) · [integrated direct consent](https://github.com/michels-lab/LouderMe/commit/eb301d1852d2c4e30d1ccd053b88dedfc97a3c33) · [exact Windows direct CI](https://github.com/michels-lab/LouderMe/actions/runs/48932014995) · [prior prolonged Windows](https://github.com/michels-lab/LouderMe/actions/runs/48930416219) · [combined APO Windows](https://github.com/michels-lab/LouderMe/actions/runs/48932572040) · [installer handoff CI](https://github.com/michels-lab/LouderMe/actions/runs/48932357686)

---

## 2026-12-11 Monterrey — converge full-generation preferences, atomic output control and protected listening evidence

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #243 combined dfd2878b 4/4 exact workflows SUCCESS, integrated bb302fe4; post-merge Windows/Android/steward 3/3 SUCCESS. #244 post-merge 4/4 SUCCESS. #245 atomic route epoch, coherent output snapshot and exact volume/mute readback, fed281c5 3/3 exact workflows SUCCESS including installed runtime, integrated c8cd63d5; post-merge steward SUCCESS, Windows/Android running. #246 protected APO listening-test file interval, two files +129/-10, combined on integrated #245 as cdb47753; exact hosted CI pending. No physical native/global audio, signed disposable VM or target upgrade acceptance.

- Re-read eight v2.0 project Sources and current master/child instructions, branches, PRs, issues, exact runs and official stable release. No new Android features, device writes outside synthetic hosted tests, audio capture, driver install, release, or independent reviewer execution.
- #243 dfd2878bbad6cad37a9bf66f951d0a640cf8b905 exact Windows 48927923735, Android 48927923765, MSIX 48927923821 and DSP 48927919514 SUCCESS. Windows job 150484354621 bounded process fixture, historical/candidate setup, installed runtime/visual and uninstall/preference checks SUCCESS. Prior 04115d5e Windows 48925564739 cancelled, cause of prolonged step not established. Main advanced only governance docs, clean expected-head merge bb302fe4051902db3e08011d65998fb478adeca4 verified. Post-merge Windows 48929458628, Android 48929458862 and steward 48929458637 SUCCESS. #244 post-merge Windows 48927572340, Android 48927572095, DSP 48927572105 and steward 48927572286 SUCCESS.
- #245 root cause: split notification/route atomics and publication of rejected discovery could expose incoherent identity/generation; null/late trackbar gesture could lose its original binding. One lock protects route/selection/observed/counters; failed refresh never publishes candidate, manual mismatch and notification-unavailable writes fail closed. MainForm uses coherent endpoint readback, pointer-down captured before native TrackBar scroll dispatch, rejected/null/ABA gestures cannot fall through, abandoned native handles clear intent. Volume/mute use a common pre/post generation and observed-value transaction on the exact COM endpoint; no retry against another output, no OS default change or claims of atomic COM. Regression tests for concurrent notification epochs, failed refresh, null/repeated/ABA gestures, readback quantization and mid-write/read changes. Five files +370/-101 on fed281c586681a3b49b71c9fbdfcde8ddd62e53e; exact Windows 48929908474, Android 48929908470 and MSIX 48929908471 SUCCESS. Windows hosted build, APO contract, compact window, historical setup, installed runtime and uninstall passed. Clean expected-head merge c8cd63d5f4284f0d3f425d7f4c8443ced449f4b5 verified. Post-merge steward 48930379805 SUCCESS; Windows 48930379738 and Android 48930379734 running.
- #246 root cause: before/after fingerprints alone did not prevent direct APO file changes returning to original bytes during the four-second listening observation. Reuse read-only FileShare.Read handles after exact append/write closes; both direct config files pinned with exact baseline and suffix verification before timed interval. Reads remain allowed, writes/replacement denied by Windows sharing. On failed pin preserve restoration ownership; release handles before exact CAS recovery, reject live byte-equivalent but different suffix, preserve legacy startup recovery. Real Windows temporary-file fixtures cover reads, denied writes/moves, append-to-pin race and suffix-only tampering; no hardware proof. Two source files +129/-10, initial 1b2e2048d8ebdc6232d10221ce8eac2f56cb524c. Non-overlapping #245 integrated changes and steward docs combined in cdb47753c1a093a8b94c1e4f2fb7e6cf2d628835; no force/overwrite. Exact new Windows 48930416219 and Android 48930416229 pending; MSIX 48930416191 running. Old #246 workflows still running at convergence; no success claimed for new code before actual CI.
- MASTER_SYNC_BLOCKED: live master 9df2a3316ad290a41485609d7742a12c02194c33 still reports LouderMe source c85d55b9. Verified git ls-remote failed DNS; local dotnet/csc/pwsh absent and connected GitHub actions lack canonical Project Progress Governance dispatch. No validated central publication. Independent review recommended for physical/native route acceptance and recurring central receipt accessibility. No second-agent execution claimed.
- Reentry: Converge #246 exact cdb47753 Windows 48930416219, Android 48930416229 and MSIX 48930416191; inspect actual failures and merge only with applicable exact CI. Verify #245 post-merge Windows 48930379738 and Android 48930379734. Then physical direct A/B, Windows output switch/hotplug/mute, authorized signed disposable VM independent external app gain/EQ/rollback and actual target upgrades. Distribution standby.

Evidence: [#243](https://github.com/michels-lab/LouderMe/pull/243) · [#245](https://github.com/michels-lab/LouderMe/pull/245) · [#246](https://github.com/michels-lab/LouderMe/pull/246) · [integrated output controls](https://github.com/michels-lab/LouderMe/commit/c8cd63d5f4284f0d3f425d7f4c8443ced449f4b5) · [combined listening protection](https://github.com/michels-lab/LouderMe/commit/cdb47753c1a093a8b94c1e4f2fb7e6cf2d628835) · [installed QA](https://github.com/michels-lab/LouderMe/actions/runs/48927923735) · [output Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48929908474) · [combined Windows CI](https://github.com/michels-lab/LouderMe/actions/runs/48930416219)

---

## 2026-12-11 Monterrey — integrate native V4 and converge bounded installed acceptance with P0 preferences

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #244 exact a0ae696c six workflows SUCCESS including WDK package; integrated 31e942a9, post-merge Windows/DSP/steward SUCCESS, Android running. #243 original a44f1073 three workflows SUCCESS; prior combined 04115d5e MSIX/Android SUCCESS, installed Windows smoke prolonged in progress with logs unavailable (404). New combined #243 dfd2878b preserves preferences, integrated native V4 and 11-file shared bounded Windows acceptance refactor (14 changed files total +486/-278). 28/28 static checks on exact fetched source PASS; executable PowerShell and hosted CI pending. No physical native route, signed disposable VM or target upgrade acceptance.

- Re-read all eight project Sources v2.0, live child/master contracts, actual PRs, source/release HEADs. No distribution reactivation, new Android feature, driver install, capture expansion or independent reviewer execution.
- #244 a0ae696c945871aae8ee48b7d0ebc6345a221818 exact Windows 48926175188, Android 48926175131, MSIX 48926175215, WDK 48926175124, DSP PR 48926175166 and push 48926171375 SUCCESS. Main advanced only governance files; clean expected-head merge 31e942a931d0293d68f62715bda3557c872f9f2e verified. Post-merge Windows 48927572340, DSP 48927572105, steward 48927572286 SUCCESS; Android 48927572095 running. No physical or signed deployment claim.
- #243 prior combined 04115d5ea1e56b7a0fc94e7272346e99c17e0c0c exact MSIX 48925564806 and Android 48925564784 SUCCESS; Windows 48925564739 job 150475082814 remained in progress at installed smoke, job logs endpoint returned 404 BlobNotFound at checkpoint. Exact subprocess/root cause of that delay unconfirmed. Code audit independently found unbounded Start-Process -Wait for Setup/uninstall/visual capture, and release-only unbounded app wait and weaker PID-only launch check.
- Shared bounded installed acceptance implementation branch granada/windows-owned-acceptance-lifecycle-20261211: b413e559 process wrapper preserving Windows descendant wait and exact expected exit, deadline/owned cleanup and synthetic process tests; 0c2a3670 one canonical Prepare/Validate/Uninstall flow for build/release with separate finite step deadlines, exact Setup/Portable hashes, same responsive main-window handle for continuous interval, success only after owned exit, visual and settings/provenance/startup/uninstall gates retained; 0445d53341759442fd65c594e82c68daaa123e43 parity/provenance tests updated with negative mutations rather than removing gates. Reused shared wrapper in historical migration, visual and retired-flag guards. Timeout fails closed, does not claim descendant exit on timeout. No changes to product version or release trigger.
- Combined all 11 QA paths and three original preference paths on verified current main 0350e3fa, no source collisions, non-forced three-parent commit dfd2878bbad6cad37a9bf66f951d0a640cf8b905 on existing #243; no additional PR. Actual PR diff 14 files +486/-278. Static 28/28 source assertions passed against fetched exact branch: phase order/deadlines, retained contracts, owned wrapper, no old unbounded installed waits, negative fixtures and continuous window identity. These are not Python/PowerShell execution; executable tests pending on Windows. Candidate runs Windows 48927923735 pending; Android 48927923765, MSIX 48927923821, DSP 48927919514 running. Prior Windows run still in progress, no claim cancellation or root cause.
- MASTER_SYNC_BLOCKED: live master 6f80024b065894956ade52dbc7ff78cd9c44509e still reports LouderMe source c85d55b9. Local git DNS and .NET/PowerShell unavailable; connector lacks canonical Project Progress Governance receipt dispatch. No validated central publication. Independent review recommended for prolonged installed smoke (log inaccessible), Windows descendant-wait contract on runner, physical independent route and central receipt access. No independent agent execution claimed.
- Reentry: Converge #243 exact dfd2878b Windows 48927923735, Android 48927923765, MSIX 48927923821 and DSP 48927919514; resolve any actual failures on same branch. Inspect superseded Windows 48925564739 if logs become available; do not infer cause. Verify #244 post-merge Android. Then physical direct A/B, authorized signed disposable VM external-app gain/EQ/rollback and actual target upgrades. Distribution standby.

Evidence: [#244](https://github.com/michels-lab/LouderMe/pull/244) · [#243](https://github.com/michels-lab/LouderMe/pull/243) · [integrated V4](https://github.com/michels-lab/LouderMe/commit/31e942a931d0293d68f62715bda3557c872f9f2e) · [combined P0/QA](https://github.com/michels-lab/LouderMe/commit/dfd2878bbad6cad37a9bf66f951d0a640cf8b905) · [prior Windows smoke](https://github.com/michels-lab/LouderMe/actions/runs/48925564739) · [new Windows](https://github.com/michels-lab/LouderMe/actions/runs/48927923735) · [WDK PASS](https://github.com/michels-lab/LouderMe/actions/runs/48926175124)

---

## 2026-12-11 Monterrey — integrate updater and bind native control receipts to render payload

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #242 combined 38a91ceb four exact workflows SUCCESS, integrated 458df8ef; its post-merge Windows/Android/File Steward 3/3 SUCCESS. #240 post-merge 3/3 SUCCESS. #243 a44f1073 original 3/3 SUCCESS; non-overlapping combined 04115d5e MSIX/Android SUCCESS, Windows installed smoke running. #244 a0ae696c native protocol V4 binds live DSP controls to actual render-reader payload with frame tags in bounded ring and removes enqueue-only confirmation. WDK guard failed on equivalent counter expression at prior 7cc094ab; restored exact counter and strengthened source guard, 8/8 static checks PASS on corrected SHA; exact hosted CI running. No physical acoustic, independent global audio, signed disposable VM or real target upgrade acceptance.

**CI checkpoint:** Exact corrected #244 a0ae696c native DSP push 48926171375 and PR 48926175166 SUCCESS, including managed/native interop, live controls and bounded queue tests. WDK 48926175124 derivation guard and C++ relay job SUCCESS; WDK package build still running. Windows/MSIX/Android and physical route pending. #243 combined installed Windows smoke still running.

- Reviewed eight project Sources v2.0 and live master/child contracts, exact branches, issues and release tag. No new Android feature, driver install, owner-device changes, release or independent reviewer execution. No distribution reactivation.
- #242 exact combined 38a91ceba71f7618c161f931c39ca9507d3f4655 Windows 48924497960, MSIX 48924497981, Android 48924498265, DSP push 48924491721 SUCCESS. Current main advanced only governance docs; expected-head merge 458df8efda99805bad8a1fc5ca25fbf9a296162f verified. Post-merge Windows 48925532937, Android 48925532950, steward 48925532988 SUCCESS. #240 post-merge 48924461980, 48924462015, 48924462079 SUCCESS.
- #243 original a44f10735c8711addd7075f970dce4275b77585c Windows 48924696331, MSIX 48924696121, Android 48924696176 SUCCESS. Preserved three source blobs on top of integrated #242 (non-overlapping paths), new nonforced two-parent candidate 04115d5ea1e56b7a0fc94e7272346e99c17e0c0c; MSIX 48925564806 and Android 48925564784 SUCCESS, Windows 48925564739 in installed-launch smoke. Not merged yet.
- #244 root cause: V3 emitted APPLIED after enqueue although packet could be discarded before render; replace with V4 SUBMITTED and a preallocated per-frame command ID ring under existing PCM owner lock. Only real read after open-gate checks advances monotonic submitted ID; padding, dropped/flush/suppressed payload and old tags cannot confirm; remove obsolete mailbox queue-only receipt API. Shared bridge/desktop handshake rejects V3, GUI explicitly describes PCM handoff rather than audible proof. Actual native DSP -> ring -> read tests plus partial/wrapped reads, drop/reset, stale/legacy IDs, suppression and concurrency tests. Three commits culminate in a0ae696c945871aae8ee48b7d0ebc6345a221818, diff nine files +172/-71. No callback allocations added; no expanded capture or endpoint permissions.
- WDK prior exact 7cc094ab run 48926032871 job 150476623479 failed test_runner_waits_for_bridge_ready_and_exact_app_exit: literal assertion _submitted += read / WaveFormat.BlockAlign no longer matched equivalent read / align. Restored exact expression (same arithmetic) and added guard for render-only receipt, removal of legacy API and V4 source boundary; 8/8 independent static checks against fetched exact source SUCCESS, not a compiled test. Corrected workflows 48926175124 WDK, 48926175188 Windows, 48926175166 and 48926171375 DSP, 48926175215 MSIX, 48926175131 Android running. No CI success claimed yet for corrected candidate.
- MASTER_SYNC_BLOCKED: live master 1f33e1eb3e29803a38fc8e0e62708ea6d53ffa59 still reports LouderMe source c85d55b9. Git clone DNS/local dotnet unavailable; connector cannot dispatch canonical Project Progress Governance receipt workflow. No validated central publication. Independent review recommended for final physical independent-route acceptance and recurring central receipt accessibility; neither stops safe source integration. No second-agent execution claimed.
- Reentry: Converge #243 combined 04115d5e after installed Windows CI; finish #244 corrected a0ae696c exact native DSP/WDK/MSIX/Windows/Android, refresh on integrated preferences if no overlap, and integrate only after full exact CI. Physical direct A/B and signed disposable VM external-app gain/EQ/rollback, target upgrades remain open. Distribution standby.

Evidence: [#242](https://github.com/michels-lab/LouderMe/pull/242) · [#243](https://github.com/michels-lab/LouderMe/pull/243) · [#244](https://github.com/michels-lab/LouderMe/pull/244) · [integrated updater](https://github.com/michels-lab/LouderMe/commit/458df8efda99805bad8a1fc5ca25fbf9a296162f) · [prior WDK failure](https://github.com/michels-lab/LouderMe/actions/runs/48926032871) · [corrected WDK](https://github.com/michels-lab/LouderMe/actions/runs/48926175124) · [corrected DSP](https://github.com/michels-lab/LouderMe/actions/runs/48926175166)

---

## 2026-12-11 Monterrey — converge Windows startup and updater; P0 full-generation import consent

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #240 7b642485 combined Windows/MSIX/Android/DSP workflows SUCCESS, integrated a192c9b9; native #241 post-merge 4/4 SUCCESS. #242 831bf4b7 3/3 SUCCESS, refreshed 38a91ceb onto #240/#241 without overlap; DSP push and Windows build/updater/preferences steps PASS, remaining hosted CI pending. #243 a44f1073 P0 full-generation portable import consent, strict UTF-8 recovery and regressions implemented, exact CI queued. Actual physical native audio, signed disposable VM, external-app gain/EQ/rollback and target upgrades remain open.

- Consulted eight v2.0 project Sources and live child/master rules. No new Android feature, release, driver install, owner registry write or audio capture. No independent agent execution claimed. Prior analyst log unavailable; no new independent review needed for this specific software block at checkpoint.
- #240 7b642485103fd2b219351fe9ee18e9b2aef7d6be exact Windows 48922913409, MSIX 48922913381, Android 48922913400, DSP push 48922907841 SUCCESS. Current base differed only local reports. Clean expected-head merge a192c9b9b01c91d7e1b225aec60591d8daaf6c7c, verified main. Post-merge steward 48924462079 SUCCESS, Windows 48924461980 running and Android 48924462015 queued. No physical sign-in/audio claim.
- #241 integrated 948a177b post-merge Windows 48922715374, DSP 48922715425, Android 48922715338 and File Steward 48922715342 SUCCESS.
- #242 original 831bf4b78ac0832f6615bd56580c6c3c603f08bf exact Windows 48922566612, MSIX 48922566579, Android 48922566587 SUCCESS. No overlapping changes with #240/#241; non-force merge candidate 38a91ceba71f7618c161f931c39ca9507d3f4655 verified in branch. Exact DSP push 48924491721 SUCCESS; Windows 48924497960 job 150471545413 build, updater publisher and preferences interruption steps SUCCESS, overall still running; MSIX 48924497981 and Android 48924498265 running. No merge of candidate without combined exact CI.
- #243 a44f10735c8711addd7075f970dce4275b77585c issue #192: old portable import carried only primary revision and re-derived restore after modal confirmation; healthy primary could mask changed backup history. Capture all three revisions under exclusive existing writer lock, clone preview, require full revision at shared import/repair commit gate, preserve token across ForImport; use same control-capture safety gate as repair. Strict UTF-8 decoding before JSON prevents ambiguous corrupt endpoint interpretation; preserve original bytes through existing archive. Regression fixtures for primary-only token, changed/deleted/incompatible backups, no preference mutation during preview, immutable EQ data, reject before neutral callback, fresh neutral restore and malformed UTF-8 preservation. Diff 3 files +132/-14. Exact Windows 48924696331, MSIX 48924696121, Android 48924696176 queued. Local dotnet/csc unavailable; git DNS fails. No runtime tests claimed for new candidate yet.
- MASTER_SYNC_BLOCKED: live master d9c2c5bba8f4a659203dab609578e1fc915cd401 LouderMe row source c85d55b9 still stale; local git ls-remote failed DNS and connector has no canonical Project Progress Governance workflow dispatch. No validated receipt or central write.
- Reentry: Finish #242 combined 38a91ceb and #243 a44f1073 exact hosted CI, integrate in verified current-main order; preserve all-generation and updater gates. Check #240 post-merge Windows/Android. Then authorized signed disposable VM/physical direct A/B, external app gain/EQ/rollback and real target upgrades; distribution standby.

Evidence: [#240](https://github.com/michels-lab/LouderMe/pull/240) · [#242](https://github.com/michels-lab/LouderMe/pull/242) · [#243](https://github.com/michels-lab/LouderMe/pull/243) · [integrated startup](https://github.com/michels-lab/LouderMe/commit/a192c9b9b01c91d7e1b225aec60591d8daaf6c7c) · [combined updater Windows](https://github.com/michels-lab/LouderMe/actions/runs/48924497960) · [P0 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48924696331)

---

## 2026-12-11 Monterrey — integrate native reconnect and make installer verification cancellable

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #241 c1f5c979 exact 5/5 CI SUCCESS, integrated 948a177b; native reconnect pins identities and formats throughout consent. #240 137f654d Windows/MSIX/Android and native push SUCCESS; refreshed 7b642485 onto integrated #241 with no overlapping files; combined exact CI pending. #242 831bf4b7 implements cancellable off-UI installer verification, protected handle and final feed/audio consent; MSIX PASS, Windows/Android pending. Physical direct A/B, signed disposable VM, external-app independent gain/EQ/rollback and actual target upgrades remain open.

- Reviewed all eight project Sources v2.0 and live master/child rules. No Android feature, distribution, owner registry or driver installation. Claude-only log unavailable (404); no independent reviewer execution claimed.
- #241 c1f5c979b71a3ad6156fec71cad0ced7bc3b7653 exact Windows 48921717281, DSP 48921717641, WDK 48921717332, MSIX 48921717276 and Android 48921717267 SUCCESS. Prior base and actual main differed only reports/docs. Expected-head merge succeeded 948a177be4cea4473f1c28234db7728edea4066a; verified main. Main push 48922715374, 48922715425, 48922715338, 48922715342 not claimed complete. No physical route proof.
- #242 831bf4b78ac0832f6615bd56580c6c3c603f08bf: root cause final synchronous SHA-256 in UI launch callback after consent; move expensive open/hash to cancellable worker, hold verified non-write/non-delete-shared handle, final feed/audio/lease gate after hashing, one-shot launch and disposal. Regressions for noncooperative worker cancellation, late audio state, exclusive ownership, one-shot launch and handle lifecycle. Two source/test files changed +152/-22. MSIX 48922566579 SUCCESS; Windows 48922566612 and Android 48922566587 in progress. Local dotnet/Windows unavailable. Do not infer functional acceptance from MSIX.
- #240 137f654de7cb40e175bd0c4f8728aeaa81f6f405 Windows 48921871758, Android 48921872093, MSIX 48921871717 and native push 48921865224 SUCCESS. Older 48919932470 cancelled during installed smoke and log 150456311824 returns 404 BlobNotFound; historical cause unconfirmed. Compared changed paths against current main, no overlap; created non-forced two-parent merge candidate 7b642485103fd2b219351fe9ee18e9b2aef7d6be, preserving all three source/fixture files and integrated native code. Verified branch and PR exact new head. Combined CI pending. No need for second reviewer solely on prior cancelled run after exact Windows pass; escalate if repeated.
- MASTER_SYNC_BLOCKED: master b0248910b81fea7bc27327c8b6d5b57909e5a666 still has LouderMe row source c85d55b9; local git ls-remote failed DNS; connector has no canonical Project Progress Governance workflow dispatch. No validated receipt or central write.
- Reentry: Converge #240 7b642485 exact combined CI; #242 831bf4b7 exact Windows/Android and then verify current-main combination; post-merge #241 main CI. Then physical direct A/B and signed disposable VM external-app gain/EQ/rollback and actual target upgrade. Distribution standby.

Evidence: [#241](https://github.com/michels-lab/LouderMe/pull/241) · [#240](https://github.com/michels-lab/LouderMe/pull/240) · [#242](https://github.com/michels-lab/LouderMe/pull/242) · [integrated source](https://github.com/michels-lab/LouderMe/commit/948a177be4cea4473f1c28234db7728edea4066a) · [#240 Windows exact](https://github.com/michels-lab/LouderMe/actions/runs/48921871758) · [#242 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48922566612)

---

## 2026-12-11 Monterrey — integrate native package and preserve route identity across retries

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #239 integrated 11086eb2 after exact 5/5 PR workflows passed (native DSP, Windows Setup/Portable, MSIX, WDK, Android). #240 registry observation candidate refreshed on integrated #239 (137f654d), bounded owned fixture cleanup and exact REG_NONE bytes preservation; prior MSIX/Android PASS, old Windows job stalled with logs unavailable, new exact CI pending. #241 c1f5c979 pins native PnP and mix/capture formats across activated reconnect attempts; first WDK source guard failed obsolete method marker, fixed with stronger ownership assertions, new derivation job PASS, remaining exact CI pending. Physical native direct A/B, authorized signed disposable VM, external-app independent gain/EQ/rollback and target upgrades remain open.

- Consulted eight project Sources v2.0 and current master/child rules; prior #239 34e8a0805ef954e1bd2e24ff47421b0f89e801fb all five exact PR workflows SUCCESS (48919641487 DSP, 48919641424 Windows, 48919641421 MSIX, 48919641423 WDK, 48919641475 Android). Tested product merge 4cd4e6d2e4e7428262c2a40da97034777159b322; actual main eed2131ee82eee73aec8a9dfd9a3711e9b1f17a0 differed only in reports/docs. GitHub mergeable_state clean, exact expected-head merge succeeded 11086eb24628fddedc59e0267f7aea165f677f2a. No release or physical claim.
- #241 08cd332d7775f1229dd529ec94db01602bbedd40 on main 85ea191c5b14ae0dfae6ab5f9cde4d4540a0edcd: prior RunSingleSession repinned PnP source/sink and source/sink/capture formats after recoverable interruption despite retained default-route/event guard. A replacement under same endpoint ID, missed notification or format change could be accepted as fresh baseline. RouteContinuityGuard now retains exact PnP and mix/capture format epochs for full consent; first-fault latch on mismatch; retry eligible only after exact attempt actually activated pinned route. BeginAttempt clears activation but never baseline; old GUI no reconnect unchanged. Real code fixtures cover unchanged retry, unactivated attempt, same-ID replacement, independent source mix/sink mix/actual capture changes. No hardware claim.
- #241 WDK derivation 48921539941 failed at test_owned_virtual_identity_is_not_a_display_name because source guard required old local RequireSameSource marker. Updated owning test to check both selected identities via shared owner, before capture/playback, actual mix/capture baseline comparisons and activated retry admission; retained external-source/virtual probe assertions. New exact candidate c1f5c979b71a3ad6156fec71cad0ced7bc3b7653; WDK 48921717332 derivation job 150462278061 SUCCESS, compile job pending, DSP 48921717641, Windows 48921717281, MSIX 48921717276, Android 48921717267 pending at checkpoint. No removal of functional checks to achieve green.
- #240 prior 6df045313bde4891d58c09f95701ab1938333c8b Android 48919932475 and MSIX 48919932416 SUCCESS. Windows 48919932470 job 150456311824 still in progress on Smoke-test installed LouderMe launch since 02:35:58 UTC, logs fetch 404 BlobNotFound at 02:52:02 UTC. Cause not confirmed; actual fixture has an unbounded WaitForExit after Kill. New candidate 137f654de7cb40e175bd0c4f8728aeaa81f6f405 preserves three nonoverlapping source/fixture files on integrated main 85ea191c, adds exact per-process start/pass labels and 10-second bounded exit acknowledgement after owned tree kill, strict independent RegQueryValueExW check of REG_NONE type and exact raw bytes before cleanup. No owner registry operations. Exact Windows 48921871758, MSIX 48921871717, Android 48921872093 and native push 48921865224 pending. Do not infer new fixture PASS from old candidate.
- MASTER_SYNC_BLOCKED: master edd5df9c584207b7543cedd3f20bab6c9a08705c still has LouderMe row source c85d55b9. This invocation's git ls-remote failed Could not resolve host github.com. Available GitHub connector has no canonical workflow dispatch/approval action. No validated receipt or central write. Reconcile only LouderMe row via canonical Project Progress Governance on current master; preserve other projects.
- Reentry: Converge #240 137f654d exact Windows installed REG_NONE bytes/UI/setup and other applicable CI, #241 c1f5c979 exact managed/native, Windows/MSIX/WDK/Android; investigate old Windows job logs after completion, no unsupported causal claim. Compare product blobs and revalidate combined current main before merging. Then physical direct A/B and signed disposable VM external app gain/EQ/rollback and actual target upgrade. Distribution standby.

Evidence: [#239 integrated](https://github.com/michels-lab/LouderMe/pull/239) · [merge](https://github.com/michels-lab/LouderMe/commit/11086eb24628fddedc59e0267f7aea165f677f2a) · [#240](https://github.com/michels-lab/LouderMe/pull/240) · [#241](https://github.com/michels-lab/LouderMe/pull/241) · [#240 Windows prior](https://github.com/michels-lab/LouderMe/actions/runs/48919932470) · [#240 Windows exact](https://github.com/michels-lab/LouderMe/actions/runs/48921871758) · [#241 WDK](https://github.com/michels-lab/LouderMe/actions/runs/48921717332) · [#241 DSP](https://github.com/michels-lab/LouderMe/actions/runs/48921717641)

---

## 2026-12-11 Monterrey — native EQ capability-to-UI, cancellable startup, exact Windows QA and stable startup registration

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #239 prior db96a4b5 4/4 owner-triggered workflows PASS, but bot duplicate action_required suites kept merge unstable. Extended same PR with native protocol-3 exact EQ capabilities in GUI, readiness gate, startup cancellation, COM enumeration cleanup and Windows package CI native dependency coverage. Current #239 34e8a080 3/5 exact PR workflows PASS (DSP, Windows Setup/Portable, MSIX), WDK/Android running at checkpoint. #240 6df04531 atomic native startup registry observation and real unsupported REG_NONE UI/setup fixture, 3 workflows pending. No source merge during this checkpoint. Physical native direct A/B, authorized signed disposable VM, external-app independent gain/EQ/rollback and target upgrades remain open.

- Consulted eight project Sources v2.0 and current child/master rules. Prior #239 db96a4b5ff65f83907adc3d03d84b939a7c5a3f9 exact four owner-triggered PR workflows 48884157509, 48884157564, 48884157514, 48884157648 and push 48884143389 all SUCCESS. Required job checks reported success; four extra bot-triggered check suites action_required and PR mergeable_state unstable, no bypass. Current product base 39cc1db80ea0fd679d99861d7da0c967cf67e484 differs from prior tested base 271672c3 only docs/progress/governance.
- #239 e1104382702e5ff31f3424a7cb11b281ec7dff4d: prior native band capability was enforced internally but UI still offered all 7 bands, and IsRunning alone could make an unconfirmed process controllable. One NativeRouteCapabilityWire shared by native and Desktop code publishes actual loaded C++ mask in strict protocol-3 readiness. Only masks 1F/3F/7F valid, V2/malformed/stale kits rejected. Lifecycle gate publishes readiness after neutral-route/pipe/child checks, clears on stop; exact bands disabled at 0 dB, settings reset on new unity session, unsupported commands rejected before pipe write. NativeDsp uses same admission helper with no callback allocations. Native and GUI self-tests exercise all 3 masks, every band and invalid handshake.
- #239 fb7324318f65c56d167cc32a1cead1a6b7f45054: prior UI Stop disabled during preflight/startup, though owned process might be starting audible route. Linked cancellation token enables Cancel startup, existing session cleanup owns failed start, new caller releases route if cancellation races completed readiness; deterministic fixtures before/during/after start and successful start. NativeRouteSession.Discover now disposes each enumerated MMDevice after copying immutable identity, including exception path. Actual hardware COM notification/timing remains unverified.
- #239 96c5d141b07cbcdf38cdfc44dd08db4fc98ef520: root QA gap: desktop product compiles native/windows-bridge and embeds native/audio-engine but Build LouderMe Desktop watched only desktop/ and a few supporting paths, so db96a4b5 native-only candidate did not trigger normal Setup/Portable job. Added both native path filters to push and pull_request, expanded existing parity guard with six independent removal mutations. First Windows run 48919396323 failed parity mutation: accidentally duplicated existing guard-script filter, so deleting one occurrence did not remove the dependency. Fixed owning workflow and exact-per-event uniqueness guard in 34e8a0805ef954e1bd2e24ff47421b0f89e801fb, labeled failing mutation. Local Python reproduction of exact trigger checker and actual header shape rejected old, duplicate and 6/6 missing dependency cases. No release trigger change.
- Current #239 34e8a080 exact tested merge 4cd4e6d2e4e7428262c2a40da97034777159b322; native DSP 48919641487 SUCCESS (Windows job 150455314972 confirms shared protocol-3, exact band admission, prior command/queue regressions), MSIX 48919641421 SUCCESS (job 150455314429 confirms cancellable startup and protocol-3), Windows 48919641424 SUCCESS (job 150455314836 confirms 14 negative parity regressions, installed/portable update session, Home/About/splash geometry, startup upgrade/uninstall, BUILD+INSTALL+LAUNCH). WDK 48919641423 and Android 48919641475 pending at checkpoint. No physical audio proof.
- #240 6df045313bde4891d58c09f95701ab1938333c8b, separate stable #199 startup line, three source/fixture files. Root cause: managed GetValue default null could be misclassified absent for unsupported registry types, separate GetValueKind observation could race. Single bounded RegQueryValueExW with safe handle returns type+bytes together; only ERROR_FILE_NOT_FOUND indicates absence, strict terminated UTF-16 REG_SZ, unsupported/malformed/oversized/errors unavailable, existing consent and post-write verification unchanged (not atomic external write CAS). Decoder fixtures for REG_NONE, binary/expand, malformed Unicode/NUL/length, access/more-data/deleted key. Existing disposable hosted upgrade fixture writes actual REG_NONE, checks installed UI disabled/indeterminate and stale startup exit, re-runs candidate Setup with explicit task, verifies value type preserved, restores other-copy fixture. No owner registry operations. Windows 48919932470, MSIX 48919932416, Android 48919932475 pending. Actual sign-in policy and owner PC remain open. No independent agent execution, driver install or release.
- MASTER_SYNC_BLOCKED: master 202bb436d10b895d6282a9ad1a0df961049840fa still has LouderMe row source c85d55b9. Local git ls-remote returned Could not resolve host github.com; raw committed validator URL inaccessible and connector lacks canonical workflow dispatch/approval. No validated receipt/publication or central write. Reconcile only this project's row using canonical Project Progress Governance on current master; preserve other projects.
- Reentry: Converge #239 exact WDK/Android; ensure all required check suites clean and compare current tested product tree, merge only when permitted. Finish #240 installed REG_NONE/UI/setup preservation and MSIX/Android, then refresh against #239 integrated source if product differs. Continue physical direct A/B, authorized signed disposable VM, external-app gain/EQ/rollback and target upgrade acceptance. Distribution standby.

Evidence: [#239](https://github.com/michels-lab/LouderMe/pull/239) · [#240](https://github.com/michels-lab/LouderMe/pull/240) · [#239 DSP](https://github.com/michels-lab/LouderMe/actions/runs/48919641487) · [#239 MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48919641421) · [#239 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48919641424) · [#239 WDK](https://github.com/michels-lab/LouderMe/actions/runs/48919641423) · [#240 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48919932470)

---

## 2026-12-11 Monterrey — four PRs integrated; native input, recovery and EQ frequency integrity

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #235/#236 integrated b5961fdf after all five combined exact PR workflows passed; #237/#238 integrated 477871a5 after all three combined exact PR workflows passed. #239 db96a4b5 corrects bounded command input, inactive overflow epochs and exact native EQ band capability; native C++/C ABI/managed Windows CI PASS (1/4 active PR workflows plus native push), MSIX/WDK/Android pending at checkpoint. Four extra bot-triggered runs action_required with no job evidence; do not bypass required checks. Physical native direct A/B, authorized signed disposable VM, external-app independent gain/EQ/rollback and target upgrades remain open.

- Prior #235/#236 combined candidate 9bca1b43944fec3f1f668429aa42546868d988fc passed 5/5 exact PR workflows (48836275278, 48836275152, 48836275169, 48836275134, 48836275132), plus native push 48836263811. Tested merge c087f596bd5c1f7a29a83d836dc9aad475aa48e4 vs actual merge b5961fdf2ddb3168641708b6df34c75c225a04c5 differed only in docs/progress/file governance. GitHub confirms #235 and #236 closed and merged.
- #237 54881fd1eb4b3a8083fc7a3b716c21ac0ca8b273 and #238 c73f78a128740c60a057d5da4ae0e42425997bad individually passed 3/3 each. Combined four unchanged nonoverlapping source blobs with main b5961fdf as candidate 21b3d5f75d5d2326aa34856e46e8ebcc00b248dd. Windows 48882970132, MSIX 48882970166, Android 48882970173 and native push 48882960388 PASS. Tested merge 39b20ae vs actual 477871a519e316258ebf2d76c7a68623a7641e10 differed only file governance. GitHub confirms #237 and #238 closed and merged. MSIX job 150329124554 logged ordered session evidence, monotonic counters, terminal consistency and invalid receipt rejection.
- #239 initial 1ee54f60d553153fbe0c04b5cdcc88f1078718e7: replaced unbounded Console.ReadLine (accepted EOF-truncated boost) with bounded 256-char LF/CRLF input, rejecting control/invalid/truncated lines before publishing to mailbox and closing PCM gate without clean terminal receipt on channel fault. Corrected AudioQueueRecovery consecutive-loss count to the suffix of remaining rolling 3-second events, preserving separate 30-second reset budget; independent 8-loss model separated by 4s reproduced two stale flushes before, zero after. Added actual ring payload/conservation fixtures and parser/mailbox regressions. Prior candidate DSP/MSIX/Android/native push PASS, WDK cancelled by superseding head.
- #239 EQ correction e880ea7e68eb6f4f471df321c774b821d68e77f1: original Biquad frequency clamp silently folded 6 and 12 kHz both to 3.6 kHz at 8 kHz rate; independent RBJ frequency-response calculation gives +8 dB at 3.6 kHz from two +4 dB settings. Exact per-rate product mask computed by C++ (strict center <0.45 sample rate), additive ABI v1 query, native setter atomically rejects nonzero unavailable band without touching banks/enable, managed bridge consumes actual loaded DLL mask, rejects before publishing commands; no extra allocations in callback support check. C++ fixtures at 8 rates, ABI atomic PCM parity, managed low-rate control and mailbox. Direct branch updates returned UNKNOWN twice; re-read head and commit, then preserved all 10 source blobs using non-force combined commit db96a4b5ff65f83907adc3d03d84b939a7c5a3f9 on integrated #237/#238. No redundant PR.
- Exact #239 candidate native PR workflow 48884157509 and native push 48884143389 PASS. Linux job 150333334031 ran both actual C++ and C ABI suites (2/2 PASS). Windows job 150333334469 checked out c27be1c and logged exact native EQ capability, bounded newline-only command framing, no publication on truncation/oversize, inactive overflow epoch expiry, ring accounting, exhaustive signed PCM, FIFO and clock regressions PASS. MSIX 48884157564, WDK 48884157648, Android 48884157514 remain running at checkpoint. Four additional bot-triggered runs 48884172803, 48884173337, 48884166260, 48884166325 report action_required, distinct from active owner-triggered runs (DSP duplicate has no jobs); no claim they passed. No actual driver install, acoustic acceptance, end-user device/upgrade or release. No independent agent execution.
- MASTER_SYNC_BLOCKED: git ls-remote against master again returned Could not resolve host github.com. Master now provides canonical Project Progress Governance workflow_dispatch receipt/fingerprint path at 7015b0f7, but connected GitHub actions do not expose workflow dispatch or approval. No canonical receipt execution/publication claimed. Master row still references c85d55b9; child source 477871a5. Reconcile only LouderMe with current base and exact canonical receipt, preserving other projects.
- Reentry: Finish #239 exact MSIX/WDK/Android, distinguish active owner-triggered runs from bot action_required checks, validate current integrated product tree before merge. Then native direct A/B and authorized signed disposable VM with independent external-app gain/EQ/rollback, actual target upgrade and preferences. Distribution standby.

Evidence: [#235](https://github.com/michels-lab/LouderMe/pull/235) · [#236](https://github.com/michels-lab/LouderMe/pull/236) · [#237](https://github.com/michels-lab/LouderMe/pull/237) · [#238](https://github.com/michels-lab/LouderMe/pull/238) · [#239](https://github.com/michels-lab/LouderMe/pull/239) · [new native DSP](https://github.com/michels-lab/LouderMe/actions/runs/48884157509) · [new MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48884157564) · [WDK](https://github.com/michels-lab/LouderMe/actions/runs/48884157648) · [Android](https://github.com/michels-lab/LouderMe/actions/runs/48884157514)

---

## 2026-12-11 Monterrey — native session evidence and normal Windows output-discovery safety

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #235 0184677e 4/4 and #236 be5fdd27 5/5 exact individual PR workflows passed. Combined #236 9bca1b43 includes #235 and integrated #234; native DSP, Windows and MSIX PASS (3/5), WDK/Android pending. #237 54881fd1 implements ordered native session evidence, Windows/MSIX PASS (2/3), Android pending. #238 c73f78a1 corrects normal Windows output-discovery notification epoch; exact CI pending. Physical native direct A/B, authorized signed disposable VM, external-app independent gain/EQ/rollback and target upgrades remain open.

- All four exact PR workflows for #235 0184677eec504be5d3f1bf9e83d3706e79fffc3c and all five for #236 be5fdd2724db0a935c689dd568ed87ca17f216af completed successfully; both additional native push workflows succeeded. Current main e7d69ab1 includes #234 NativeRouteSession lifecycle source, absent from their original tested bases. Verified nine nonoverlapping source blobs and created combined #236 head 9bca1b43944fec3f1f668429aa42546868d988fc with original #235 and #236 heads plus current main as parents, without force. Exact new tested merge c087f596bd5c1f7a29a83d836dc9aad475aa48e4; Windows 48836275278, MSIX 48836275169 and native DSP 48836275152 SUCCESS; native push 48836263811 SUCCESS; WDK 48836275132 and Android 48836275134 pending. Native job 150163792757 logged shared direct event/snapshot fence, active clock epochs and stalled FIFO cohorts PASS. Windows 150163795481 logged installed/portable updater contract PASS. Not merged while applicable tests pending.
- #237 54881fd1eb4b3a8083fc7a3b716c21ac0ca8b273: NativeRouteSession previously parsed each valid-looking line independently, accepting regressing counters, duplicate readiness or conflicting terminal accounting. Introduced one per-child NativeRouteEvidenceSession owned by stdout reader, enforcing ordered readiness, 11 monotonic live counters, terminal queued/submitted/flushed consistency, no duplicate/late/early/malformed recognized evidence and permanent invalidation. Existing pipe watcher owns stop and invalid drain suppresses clean receipt. Diagnostic text remains allowed; APPLIED before QUEUED permitted for genuine producer race. Independent state model reproduced old acceptance of conserved terminal queued=99 after live queued=100, new rejects. Exact Windows 48836627956 and MSIX 48836627919 SUCCESS; MSIX job 150165043407 checked out b70e238 and logged actual native owned evidence epoch, monotonic PCM/control counters, terminal consistency, duplicate/late/invalid receipt rejection PASS and prior pipe lifecycle PASS. Android 48836627921 pending. No hardware claim.
- #238 c73f78a128740c60a057d5da4ae0e42425997bad: stable normal Windows AudioDeviceController/PlaybackRouteEpoch only previously observed or explicitly selected endpoints invalidated route revisions. A new default endpoint B could hotplug during discovery before Observe, allowing stale refresh. Independent transition model reproduced old acceptance/new rejection; new separate discovery notification epoch includes endpoint and exact format notifications, with existing stable selected route revision semantics retained. Retry on clean enumeration, duplicate explicit endpoint IDs rejected. Same-failure fixtures for new default endpoint hotplug/format before observation and clean retry, benign capture/default/name events. Windows 48837010765, MSIX 48837010615, Android 48837010609 pending at checkpoint. No actual COM/physical hotplug exercised by chat.
- No new Android functionality, separate Developer Edition, actual driver installation, new release or independent agent execution. Three functional lines active (combined #235/#236, #237, #238), four open PRs, no further expansion until convergence.
- MASTER_SYNC_BLOCKED: git ls-remote against master returned Could not resolve host github.com in this invocation; fallback raw source materialization also unavailable. Canonical Python receipt not executed; master 2afb35e3 still has older LouderMe row (source c85d55b9). No central write; reconcile only current LouderMe row via canonical validator, preserve other projects.
- Reentry: Converge #235/#236 combined exact WDK/Android, #237 Android, #238 Windows/MSIX/Android; compare product blobs and validate integrated tree before merge. Then native direct A/B, authorized signed disposable VM, external-app gain/EQ/rollback and actual target settings/upgrade acceptance. Distribution standby.

Evidence: [#235](https://github.com/michels-lab/LouderMe/pull/235) · [#236](https://github.com/michels-lab/LouderMe/pull/236) · [#237](https://github.com/michels-lab/LouderMe/pull/237) · [#238](https://github.com/michels-lab/LouderMe/pull/238) · [combined DSP](https://github.com/michels-lab/LouderMe/actions/runs/48836275152) · [combined Windows](https://github.com/michels-lab/LouderMe/actions/runs/48836275278) · [#237 MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48836627919) · [#238 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48837010765)

---

## 2026-12-10 Monterrey — integrated updater/PCM/lifecycle and native transport/physical A/B safety

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #232/#233 integrated dead1685 after all 5 combined PR workflows passed; #234 integrated 9c453eac after 3/3 refreshed exact PR workflows plus native push success. #235 0184677e fixes stalled FIFO render cohorts and idle/flush clock reacquisition, native DSP and MSIX PASS (2/4 PR workflows at checkpoint). #236 be5fdd27 shares direct audio event/snapshot safety across GUI and CLI, exact CI pending. Physical signed VM, native direct A/B, external-app independent gain/EQ/rollback and actual target upgrades remain open.

- #232/#233 combined head fd5157e057b4b840fe529c3f810fa63210715c05 completed 5/5 exact PR workflows (Windows 48669966715, Android 48669966541, MSIX 48669966699, native DSP 48669967273, WDK 48669966891) plus native push. Compared tested merge 1d9eac65 to current product tree; only governance/progress docs changed. Merged dead1685faf317a08ef287ae388c7f57e4bf88d9; #233 closed as merged by GitHub. Physical audio/target update remain unverified.
- #234 original 068eca4f 3/3 PASS; preserved its single original source blob and refreshed against dead1685 as 7de6fc713aba77f55f7396531c3b8de668aca868. All 3 refreshed PR workflows (Windows 48674154043, MSIX 48674154125, Android 48674154194) and native push 48674145547 passed. MSIX checked out 59de5aa5928a6161ac9dcf4e6cd5c9a45d9eb602 and confirmed bounded pipe framing, truncated receipt rejection, live pipe loss ownership and fault-tolerant final drain. Merged 9c453eacef1aa73c1793f698cec6ff7717db32ca.
- #235 0184677eec504be5d3f1bf9e83d3706e79fffc3c changes RenderProgressWatchdog.cs, AdaptiveBufferClock.cs and Program.cs. Root cause: any read renewed short-tail timer, 50 ms threshold dips reset substantial timer, and 10 ms reads renewed it even when most original FIFO cohort remained queued. Independent JS model of actual old/new conditions (250 ms samples) reproduced indefinite old stalls in three scenarios; new faults at 10/3/3 seconds, no fault healthy/idle/one-frame completed cohorts. Lifetime source counter also drove old feedback to -249.35119008914174 ppm during 10 s idle; new policy invalidates prior epoch after 1 s without new PCM or bounded flush and reacquires only after 2 s new accepted output frames. Shared coherent snapshot and timestamp, no callback allocation/COM or new audio behavior outside existing experimental route. Actual native Windows job 149609185765 checked out dcc0702, PASS for both FIFO regressions and active clock epochs plus exhaustive signed integer PCM. MSIX also PASS; WDK/Android pending, no acoustic latency evidence. Independent model is not hardware evidence.
- #236 be5fdd2724db0a935c689dd568ed87ca17f216af changes six files: shared DirectPhysicalRouteFence and RouteContinuityGuard format predicate, NativeDirectAudio, DirectPhysicalDspProbe, DirectPhysicalGainComparison and DirectPhysicalEqComparison. Prior standalone sampled route could miss A-B-A; GUI partial duplicate notifications lacked endpoint-volume latch. One disposable event + snapshot fence subscribes before baseline, checks first-fault latch before/after polling, invalidates on volume/mute/channel-volume notification, selected endpoint, render default or exact format property; removes duplicate GUI logic. Regressions simulate unchanged sampled A-B-A, unrelated events, volume/default/format/hotplug and concurrent first fault. No endpoint/volume/default writes, driver installation or new capture. Hosted CI pending; real COM notification delivery and physical A/B remain separate.
- MASTER_SYNC_BLOCKED: local git ls-remote against Michel-Software-Standards returned Could not resolve host github.com in this invocation; canonical Python receipt was not executed; no central write. Reconcile only this row on current master and preserve other projects.
- Reentry: Converge #235 WDK/Android and #236 Windows/MSIX/native DSP/WDK/Android; verify their combined tree on integrated #234. Then physical native direct A/B, authorized signed disposable VM and real Windows preferences/upgrade acceptance. Distribution standby.

Evidence: [#232](https://github.com/michels-lab/LouderMe/pull/232) · [#233](https://github.com/michels-lab/LouderMe/pull/233) · [#234](https://github.com/michels-lab/LouderMe/pull/234) · [#235](https://github.com/michels-lab/LouderMe/pull/235) · [#236](https://github.com/michels-lab/LouderMe/pull/236) · [combined WDK](https://github.com/michels-lab/LouderMe/actions/runs/48669966891) · [#234 MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48674154125) · [#235 DSP](https://github.com/michels-lab/LouderMe/actions/runs/48674596354) · [#236 native CI](https://github.com/michels-lab/LouderMe/actions/runs/48675169259)

---

## 2026-12-10 Monterrey — integration of preference recovery, combined audio/updater proof and native bridge lifecycle

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #231 integrated 18d9ae83 after 3/3 exact PR workflows plus native push success; #232 and #233 individually passed 3/3 and 4/4 exact PR workflows, combined on current recovered source as fd5157e0; combined Windows, Android, MSIX and DSP passed, WDK pending. #234 068eca4f implements bounded native bridge pipe framing, route-owner shutdown on lost pipe and automatic reaping after confirmed exit; exact CI pending. Physical signed VM, native direct A/B, external-app independent gain/EQ/rollback and actual target upgrades remain open.

- #231 exact head 491c98ef2468f9dc645fa0113aeb1e8744618532 completed 3/3 PR workflows and native push. Windows job 149564421516 checked out 61fb6e2 and confirmed repeated distinct corruption, immutable archives, retry/dedup, collision, bounded retention and disabled recovered effects; installed/portable update and synthetic uninstall preference preservation passed. Integrated as 18d9ae83dc3b8dca735a1146bde3e6f4d26fbfb2; tested merge vs integrated tree differs only by progress/docs/file-governance.
- #232 76528554e3eab70f6cbee21492e12f031e5246d3 3/3 exact PR workflows SUCCESS. #233 b7f550e6c1257dfeddec177b0e278bff324c745b 4/4 exact PR workflows SUCCESS. Native Windows job 149571751731 confirmed actual exhaustive integer lattice, 1/2/6/8 lanes and linked limiter/float/PCM16/PCM24/PCM24-in-32 tests. Combined #232 head fd5157e057b4b840fe529c3f810fa63210715c05 includes #233 by ancestry and current integrated #231, preserving the four source blobs exactly. Combined job 149593089057 and 149593091481 checked out 1d9eac651adb441973b4da64b9f7f29a1bbac78e and confirmed installed/portable shared update UI, repeated preference recovery and exhaustive signed PCM regressions together. 4/5 exact PR workflows successful at checkpoint, WDK still running. Do not count #233 as separately merged until combined integration.
- #234 head 068eca4fcfd902095b588fe49ec082d13baeeda8 fixes the parent-side native route lifecycle: bounded newline framing, reject partial/oversize receipts, exact child/epoch pipe end watcher, fail-closed stop, automatic reaping of confirmed exit and bounded concurrent drain of both pipes. Faulty diagnostic evidence cannot prevent cleanup of a confirmed exited process, and missing/truncated receipt cannot certify clean PCM teardown. Existing normal store/route contract self-tests now cover framing, oversize, truncation, observer failure, blocked drain and stale child/epoch. Actual hosted CI pending; no real route/audio or driver installation.
- MASTER_SYNC_BLOCKED: canonical progress receipt preparation cannot run in this environment: git ls-remote against Michel-Software-Standards failed DNS (Could not resolve host github.com); no central write. Reconcile current master using canonical Python tool, preserving other projects.
- Reentry: Converge combined #232/#233 exact WDK and #234 exact Windows/MSIX/Android, check integrated tree before merge, then physical native direct A/B, authorized signed disposable VM and real Windows preferences/upgrade acceptance. Distribution standby.

Evidence: [#231](https://github.com/michels-lab/LouderMe/pull/231) · [#232](https://github.com/michels-lab/LouderMe/pull/232) · [#233](https://github.com/michels-lab/LouderMe/pull/233) · [#234](https://github.com/michels-lab/LouderMe/pull/234) · [combined Windows](https://github.com/michels-lab/LouderMe/actions/runs/48669966715) · [combined DSP](https://github.com/michels-lab/LouderMe/actions/runs/48669967273) · [combined WDK](https://github.com/michels-lab/LouderMe/actions/runs/48669966891) · [#234 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48670591360)

---

## 2026-12-10 Monterrey — signed integer PCM transparency and updater convergence

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #231 491c98ef Windows preference repair 2/3 exact PR workflows SUCCESS plus native push SUCCESS; Android pending. #232 f6d65857 3/3 CI SUCCESS on older tested merge 379781cf, refreshed without force onto current DSP main as 76528554; new exact CI pending. #233 b7f550e6 corrects signed PCM16/24/24-in-32 quantization; exhaustive local numerical model and actual adapter regressions authored, exact CI pending. Physical signed VM, native direct A/B, external-app independent gain/EQ/rollback and actual target upgrades remain open.

- Actual source defect: native/windows-bridge/PcmFormatAdapter.cs decoded signed integer PCM on a power-of-two lattice but encoded positive samples on a smaller scale; older tests explicitly permitted one lost LSB at positive PCM24 rails. #233 commit `b7f550e6c1257dfeddec177b0e278bff324c745b` centralizes symmetric-scale quantization with ties-to-even and asymmetric saturated rails, no per-packet allocation and no change to float output, limiter, route or stable distribution. Tightened existing rail assertions; added exhaustive 16/24-bit scalar lattice and 20 fragmented real converter format/layout cases (PCM16, PCM24, 24-in-32 and both pack/unpack directions; 1/2/6/8 lanes). Local independent NumPy float32 exhaustive model reproduced 16,375/65,536 PCM16 and 3,670,016/16,777,216 PCM24 altered integer codes, max 1 LSB; corrected model 0 mismatches. Actual C# regression/CI not yet run successfully; no acoustic/physical proof.
- #232 old candidate `f6d6585705df53e6a013b733334aa8f810ab73cb` 3/3 CI SUCCESS; Windows job 149561060979 checked out merge `379781cf05da3bd336b1d5b5a12b41b93442bfc8` and logged WINDOWS_UPDATE_SESSION_CONTRACT_PASS, WINDOWS_UPDATE_TWO_SURFACE_UI_CONTRACT_PASS, WINDOWS_UPDATE_MANIFEST_STRICT_CONTRACT_PASS and INSTALLED_AND_PORTABLE_UPDATE_SESSION_CONTRACT_PASS. That merge uses older base 12d9beaa; newer main f7b7f64 has product DSP/bridge changes. Refreshed #232 branch without force to `76528554e3eab70f6cbee21492e12f031e5246d3` using current main tree and exactly its three original source blobs (no overlap with #231/#233). Fresh exact CI pending, not merged.
- #231 source `491c98ef2468f9dc645fa0113aeb1e8744618532` Windows and MSIX workflows SUCCESS; Android pending at checkpoint, additional native push SUCCESS. No takeover or edits. Three functional lines in flight, no additional branch opened. No new Android features, separate Developer Edition, physical driver installation, release, independent agent execution or background work claimed.
- MASTER_SYNC_BLOCKED: master b92cd9ca0adbbc8ec3255287f214957980436426 has the prior 33% row; direct Git checkout failed DNS and canonical Python dashboard receipt/renderer was not executed. No central write; reconcile latest LouderMe row and current dashboard after validation.
- Reentry: Converge #231 Android, #232 refreshed integrated-tree Windows/MSIX/Android and #233 native Windows/WDK/MSIX/Android CI; check actual candidate tree and merge only with applicable gates. Then physical native direct A/B, signed authorized VM and target preference/upgrade acceptance. Distribution standby.

Evidence: [#231](https://github.com/michels-lab/LouderMe/pull/231) · [#232](https://github.com/michels-lab/LouderMe/pull/232) · [#233](https://github.com/michels-lab/LouderMe/pull/233) · [old updater CI](https://github.com/michels-lab/LouderMe/actions/runs/48660856117) · [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48660856200) · [Android](https://github.com/michels-lab/LouderMe/actions/runs/48660856089) · [#231 Windows](https://github.com/michels-lab/LouderMe/actions/runs/48661815085) · [#233 DSP](https://github.com/michels-lab/LouderMe/actions/runs/48663891952) · [#233 WDK](https://github.com/michels-lab/LouderMe/actions/runs/48663891991)

---

## 2026-12-10 Monterrey — combined DSP integration checkpoint

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #227 integrated aa31b0a3 (5/5 CI); combined #229/#230 integrated c85d55b9 after 4/4 exact CI, including native DSP, WDK, MSIX and Android. #231 491c98ef repeatable local repair with all-generation consent and read-only inspection on integrated DSP base; #232 f6d65857 shared updater state across Home/About. #231 0/3 exact-head workflows SUCCESS; #232 1/3 exact-head workflows SUCCESS. Physical signed VM, external-app gain/EQ/rollback, owner direct A/B and actual target preference/upgrade acceptance remain open.

- Combined #229 head `84a9c6d463df63cf3302aa979ed2b12bb5ba6675` passed all four exact workflows, including WDK 48658214734. Merged as `c85d55b96d5e8a3c2e8867ae2d70f4e40e21aa6c`. Tested merge b8404a0 differs from integrated merge only by progress/docs/file-governance. #230 closed as merged through ancestry (behind 0). No signed driver installation or physical acceptance.
- #231 refreshed without force to `491c98ef2468f9dc645fa0113aeb1e8744618532` before queued CI started, copying the exact two preference-repair blobs onto the integrated DSP tree; #232 already has active CI and is not reset. #231 0/3 exact-head workflows SUCCESS; #232 1/3 exact-head workflows SUCCESS. No release or new Android features. Converge #231/#232 exact CI and current product tree; verify Windows installed/portable, signed authorized VM and physical audio/upgrade acceptance. Distribution remains standby.
- Central dashboard consistency recheck now permits a targeted LouderMe row reconciliation; master write not yet claimed.

Evidence: [1](https://github.com/michels-lab/LouderMe/commit/c85d55b96d5e8a3c2e8867ae2d70f4e40e21aa6c) · [2](https://github.com/michels-lab/LouderMe/commit/491c98ef2468f9dc645fa0113aeb1e8744618532) · [3](https://github.com/michels-lab/LouderMe/actions/runs/48658214734) · [4](https://github.com/michels-lab/LouderMe/actions/runs/48661815201) · [5](https://github.com/michels-lab/LouderMe/actions/runs/48661815057) · [6](https://github.com/michels-lab/LouderMe/actions/runs/48661815085) · [7](https://github.com/michels-lab/LouderMe/actions/runs/48660856117) · [8](https://github.com/michels-lab/LouderMe/actions/runs/48660856089) · [9](https://github.com/michels-lab/LouderMe/actions/runs/48660856200)

---

## 2026-12-10 Monterrey — Granada: combined DSP proof, immutable repair preview and shared Windows updater view state

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #227 integrated aa31b0a3 (5/5 CI). Combined DSP #229 84a9c6d4 includes #230 19ea90d6 and integrated ring; native C++/C# Windows CI PASS, MSIX/Android PASS. #231 939bca24 repeatable preference repair with all-generation consent fence and read-only locked preview. #232 f6d65857 shared updater session drives both Home/About views. #229 4/4 exact-head workflows SUCCESS; #230 4/4 exact-head workflows SUCCESS; #231 0/3 exact-head workflows SUCCESS; #232 0/3 exact-head workflows SUCCESS. Signed disposable VM, physical independent external-app gain/EQ/rollback, owner direct A/B and actual target preference/upgrade acceptance remain open.

- #229 exact combined `84a9c6d463df63cf3302aa979ed2b12bb5ba6675` native run 48658214818 SUCCESS. Jobs 149551716233 and 149551716956 compiled and passed both C++ tests. Hosted Windows job 149551716761 checked out `b8404a070c0e1468758fbb948ca72c0b242a8721`, actual FIR step overshoot preserves linked stereo in float/PCM16/24/24-in-32, four ratios passband within 3% and output-Nyquist rejection >=40 dB, exact dry PCM, single PCM ring owner, coherent concurrent snapshots, exact flush/suppression and stopped receipt PASS. MSIX and Android SUCCESS. WDK run 48658214734 still in progress at latest merge gate check; no merge or physical sound claimed. #230 remains ancestor of combined #229 and not separately integrated.
- #231 `d26f107888ccb7350d8767250e24522b63ca3f40` binds repair consent to exact primary and both recovery generations, including a valid primary with changing damaged backups. Clear runtime recovery revision/notice only after all three live generations verified. New `939bca2455f194d9b2f121d8efd14782a3c89d97` adds explicit read-only preference inspection under same cross-process writer gate, no automatic backup seeding before owner consent, no modal while holding lock, refuse incompatible/unavailable generations, recheck full snapshot at commit and neutral APO. Ordinary startup migration remains separate. Regressions reject changed backup with valid primary, preserve all bytes and no archive on stale consent, fresh repair succeeds, preview missing copies does not seed before consent and confirmed repair restores safe selections. No local C# toolchain; new exact candidate tests authored, not claimed passed. Lock artifact may be created but no preference content changes during inspection.
- #232 `f6d6585705df53e6a013b733334aa8f810ab73cb` addresses #202 UI split-brain: existing shared updater lease prevented overlapping requests but independent views retained stale Install/Check buttons and did not observe launch/cancel. Observable UI-thread session notifies on acquire, refresh/invalidation, cancel, successful launch, actual lease unwind. Controller disables non-owning peer until release, clears stale selection without implicitly accepting another manifest, leaves Cancel only with owner, reflects successful launch on all open views, initializes About on Shown, unsubscribes on close. Observer failure isolated from state transaction. Existing real WinForms tests now assert stale Home invalidation, peer disabled during transfer/cancellation, About opened mid-transfer, visible release, global successful launch and cross-thread guard. No changes to HTTP trust, manifest schema, installer or stable release. Three independent functional scopes (#230 contained in #229); no fourth scope opened. Current exact CI pending.
- #229 4/4 exact-head workflows SUCCESS; #230 4/4 exact-head workflows SUCCESS; #231 0/3 exact-head workflows SUCCESS; #232 0/3 exact-head workflows SUCCESS. No local .NET/Windows endpoint, independent agents, signed-driver installation, release or Android feature development. Physical acceptance not inferred from digital tests. Finish combined #229 WDK exact CI and integrate both #229/#230 with ancestry preserved, verify installed/portable Windows; complete #231 and #232 exact Windows and mandatory compatibility CI and converge without overwriting source. Signed authorized VM and owner acceptance still required; distribution remains standby.
- MASTER_SYNC_BLOCKED: master e3b7934e79d43655682aa2ff421bec77aaae3a5e generated table still differs from JSON for IG Cleaner Pro; LouderMe central row still on a798738e. Preserve unrelated concurrent work, no central write claimed. Reconcile on consistent current master using canonical renderer.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/229) · [2](https://github.com/michels-lab/LouderMe/pull/230) · [3](https://github.com/michels-lab/LouderMe/pull/231) · [4](https://github.com/michels-lab/LouderMe/pull/232) · [5](https://github.com/michels-lab/LouderMe/commit/d26f107888ccb7350d8767250e24522b63ca3f40) · [6](https://github.com/michels-lab/LouderMe/commit/84a9c6d463df63cf3302aa979ed2b12bb5ba6675) · [7](https://github.com/michels-lab/LouderMe/commit/19ea90d6bcbb652c69dfebacd79ef5fbd5f8c6a8) · [8](https://github.com/michels-lab/LouderMe/commit/939bca2455f194d9b2f121d8efd14782a3c89d97) · [9](https://github.com/michels-lab/LouderMe/commit/f6d6585705df53e6a013b733334aa8f810ab73cb) · [10](https://github.com/michels-lab/LouderMe/actions/runs/48658214746) · [11](https://github.com/michels-lab/LouderMe/actions/runs/48658214779) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48658214818) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48658214734) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48634405232) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48634405246) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48634405378) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48634405226) · [18](https://github.com/michels-lab/LouderMe/actions/runs/48661189885) · [19](https://github.com/michels-lab/LouderMe/actions/runs/48661189761) · [20](https://github.com/michels-lab/LouderMe/actions/runs/48661189784) · [21](https://github.com/michels-lab/LouderMe/actions/runs/48660856089) · [22](https://github.com/michels-lab/LouderMe/actions/runs/48660856117) · [23](https://github.com/michels-lab/LouderMe/actions/runs/48660856200)

---

## 2026-12-10 Monterrey — Granada: transport integration, combined DSP convergence and P0 repeatable local preferences recovery

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #227 integrated aa31b0a3 (5/5 combined CI). #229 previous 7b74dbe0 4/4 and #230 19ea90d6 4/4 exact CI SUCCESS; combined #229 84a9c6d4 contains both unmodified candidate trees and integrated transport. #231 5e90ed5b repeated preference corruption recovery, immutable bounded archives and consented local recovery UI; no effects enabled or live audio writes. #229 0/4 exact-head workflows SUCCESS; #230 4/4 exact-head workflows SUCCESS; #231 0/3 exact-head workflows SUCCESS. Signed disposable VM, physical independent external-app gain/EQ/rollback, owner direct A/B and actual target preference/upgrade acceptance remain open.

- #227 exact combined `70b436f7bc3a074779145f8426ba08f3beb23bc1`: 5/5 CI SUCCESS. Hosted Windows job 149467149829 checked out `4beddcd8f29b28926a0424b19b5d1e59d64ed70d`; native job 149467148080 passed actual ring, coherent concurrent snapshots, exact flush/suppression, conservation. Integrated `aa31b0a30785c683e29d2e6bde74437252af2b4e`; tested to actual merged tree differs only in progress/docs/file governance, no product files. WDK unsigned kit, no physical acceptance.
- #229 exact `7b74dbe0c8629628381d80ae231d3a81b033fe5b` all 4 CI SUCCESS; Windows native job 149463892623 checked out e88a02f, actual FIR step overshoot preserves linked stereo in float/PCM16/24/24-in-32, exact dry bits, four ratios with passband within 3% and output-Nyquist rejection >=40 dB. #230 exact `19ea90d6bcbb652c69dfebacd79ef5fbd5f8c6a8` all 4 CI SUCCESS. Combined #229 `84a9c6d463df63cf3302aa979ed2b12bb5ba6675` has both source heads as parents plus latest main 039af1b0 including #227; five distinct product blobs copied exactly without overlapping concurrent work. #230 remains open until combined integration, not duplicated or claimed merged. Combined CI pending.
- #231 source `ca621f58c8f117318a87344bddc97d4060067e1e` fixes a repeat-corruption root in #192: singleton .unreadable blocked every later distinct corruption; immutable content-addressed SHA256 archives, no-clobber staged publication and exact byte verification, retain legacy archive, dedup, cap 16 additional per live generation, fail closed on conflict or redirected archive; no automatic eviction. Clear recovery notice only after all live generations verified. `5e90ed5b101baa81c3cf093fa15a4b67ff418a8d` adds normal GUI Recover local preferences button in existing Startup card, preview inspected local selections, require explicit consent and current revision, neutral managed APO gate reused under settings writer lock, safe disabled effect flags, no change to live audio/volume/startup. Compact scroll visual contract now checks repair action. Regressions in existing installed settings contract: repeated primary and backup corruption, preserved first/second bytes, neutral refusal, stale preview, retry after interrupted save, identical dedup, digest collision, cap and healthy-profile refusal. No local C# compiler/Windows runner; fixtures authored, not claimed locally passed. Exact candidate CI pending. Archive cap is deliberate bounded retention; owner must export/preserve archives if exceeded. No deletion of existing data. No schema or portable wire changes.
- #229 0/4 exact-head workflows SUCCESS; #230 4/4 exact-head workflows SUCCESS; #231 0/3 exact-head workflows SUCCESS. Stable distribution tag confirmed unchanged; no release, new Android feature, independent agent, driver installation or physical device test. Three open PRs represent two functional scopes because #230 is an ancestor of combined #229. Prioritize convergence and no more unrelated work in this invocation. Converge exact combined #229/#230 CI, integrate both together preserving source ancestry and verify normal installed/portable build; finish #231 Windows installed CI and Android compatibility, then integrate on current product tree. No distribution reactivation. Signed authorized VM and owner physical validation remain open.
- MASTER_SYNC_BLOCKED: current master e1f97b5ac7cece3ec40b12bc1079c4a123f4c5dd generated table still differs from JSON in Michel's Life row; central LouderMe row remains at a798738e. Canonical renderer requires whole-table reconciliation; no overwrite of unrelated records, no central update claimed. Reconcile via master renderer when concurrent state is consistent.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/227) · [2](https://github.com/michels-lab/LouderMe/pull/229) · [3](https://github.com/michels-lab/LouderMe/pull/230) · [4](https://github.com/michels-lab/LouderMe/pull/231) · [5](https://github.com/michels-lab/LouderMe/commit/aa31b0a30785c683e29d2e6bde74437252af2b4e) · [6](https://github.com/michels-lab/LouderMe/commit/70b436f7bc3a074779145f8426ba08f3beb23bc1) · [7](https://github.com/michels-lab/LouderMe/commit/7b74dbe0c8629628381d80ae231d3a81b033fe5b) · [8](https://github.com/michels-lab/LouderMe/commit/ca621f58c8f117318a87344bddc97d4060067e1e) · [9](https://github.com/michels-lab/LouderMe/commit/84a9c6d463df63cf3302aa979ed2b12bb5ba6675) · [10](https://github.com/michels-lab/LouderMe/commit/19ea90d6bcbb652c69dfebacd79ef5fbd5f8c6a8) · [11](https://github.com/michels-lab/LouderMe/commit/5e90ed5b101baa81c3cf093fa15a4b67ff418a8d) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48634519360) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48634519232) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48634519424) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48634519460) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48634519271) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48633620114) · [18](https://github.com/michels-lab/LouderMe/actions/runs/48633620232) · [19](https://github.com/michels-lab/LouderMe/actions/runs/48633620224) · [20](https://github.com/michels-lab/LouderMe/actions/runs/48633620115) · [21](https://github.com/michels-lab/LouderMe/actions/runs/48658214818) · [22](https://github.com/michels-lab/LouderMe/actions/runs/48658214779) · [23](https://github.com/michels-lab/LouderMe/actions/runs/48658214734) · [24](https://github.com/michels-lab/LouderMe/actions/runs/48658214746) · [25](https://github.com/michels-lab/LouderMe/actions/runs/48634405232) · [26](https://github.com/michels-lab/LouderMe/actions/runs/48634405246) · [27](https://github.com/michels-lab/LouderMe/actions/runs/48634405378) · [28](https://github.com/michels-lab/LouderMe/actions/runs/48634405226) · [29](https://github.com/michels-lab/LouderMe/actions/runs/48659067315) · [30](https://github.com/michels-lab/LouderMe/actions/runs/48659067245) · [31](https://github.com/michels-lab/LouderMe/actions/runs/48659067256)

---

## 2026-12-10 Monterrey — Granada final checkpoint: five green transport gates and locally compiled exact native DSP regression

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #228 integrated bb542788 (3/3 CI). #227 previous da3d30e3 5/5 CI SUCCESS; combined 70b436f7 now pending. #229 7b74dbe0 ratio-scaled FIR and linked mixer peaks; #230 19ea90d6 exact C++ source compiled locally, old 9/9 negative regressions fail and new 9/9 pass, ASan/UBSan pass. #227 0/5 exact-head workflows SUCCESS; #229 0/4 exact-head workflows SUCCESS; #230 0/4 exact-head workflows SUCCESS. Signed disposable VM, physical independent external-app gain/EQ/rollback and owner direct A/B listening remain open.

- #227 `da3d30e38f94cc4b7cd20305979455b121af7a82` now 5/5 exact PR workflows SUCCESS, including WDK lab and Android compatibility. Tested product merge `92711ba74705977b2d327b1c837b589358c17e6e` predates #228, so no direct integration claim. Non-force refreshed to `70b436f7bc3a074779145f8426ba08f3beb23bc1` including integrated #228; six candidate blobs unchanged, no overlapping files. Current combined CI pending. WDK unsigned kit validation does not prove installed signed driver.
- #230 production blobs verified by git hash-object before compiling with g++ C++17: new header `058f9924f254da5962598643f01141db2186dadc`, new implementation `8a0904bb7ca7b00e1d73efd7fc17091df3a8b5b5`; old header `f62cd0a2baf1ffcc7b7bb1a5d4b92a2430cddc12`, old implementation `4a5384799255b3c2f85da932c1709bdeed031fba`. Reconstructed in container and SHA1 blob matches all four live source values. Local independent regression harness uses actual compiled C++ sources (not full Windows CI). Old rapid two-treble retarget at 32/48/96/192 kHz RMS ratios 0.691384/0.691846/0.692275/0.692627 (all FAIL); new 1.00014/1.00023/1.00028/1.00029 (all PASS), max sample error <0.000587, silent lane and explicit reset correct. At 85 ms post-300% Boost off, old bitwise dry regression fails all five rates (8/44.1/48/192/384 kHz), new passes all five. Old executable exit 1, failures=9; new exit 0, failures=0. New exact production source also compiled with AddressSanitizer + UndefinedBehaviorSanitizer and all 9 fixtures passed; no sanitizer findings. Tightened repository test to 85ms based on actual negative regression, new head `19ea90d6bcbb652c69dfebacd79ef5fbd5f8c6a8` (production blobs unchanged). No Windows audio/device or full CI inference. Earlier note of blocked download is superseded by hash-verified local source reconstruction.
- #229 remains candidate on current #228 base. Numeric FIR model only; Windows C# CI pending. #227 0/5 exact-head workflows SUCCESS; #229 0/4 exact-head workflows SUCCESS; #230 0/4 exact-head workflows SUCCESS.
- Master still pre-existing drift in other project rows at last checked `bc1d51d50a676b49442e5ee145d064baeeb03d3a`; do not overwrite unrelated records. Three active independent product scopes; no fourth. No release, driver install, Android feature development, or independent agent execution. Finish three exact-head combined CI scopes #227/#229/#230; integrate only verified current-base product trees, preserve each other's source. Validate signed authorized disposable VM, external-app PCM/gain/EQ/rollback and owner low-volume A/B. Distribution remains standby.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/227) · [2](https://github.com/michels-lab/LouderMe/pull/229) · [3](https://github.com/michels-lab/LouderMe/pull/230) · [4](https://github.com/michels-lab/LouderMe/commit/70b436f7bc3a074779145f8426ba08f3beb23bc1) · [5](https://github.com/michels-lab/LouderMe/commit/7b74dbe0c8629628381d80ae231d3a81b033fe5b) · [6](https://github.com/michels-lab/LouderMe/commit/19ea90d6bcbb652c69dfebacd79ef5fbd5f8c6a8) · [7](https://github.com/michels-lab/LouderMe/actions/runs/48630745543) · [8](https://github.com/michels-lab/LouderMe/actions/runs/48630746964) · [9](https://github.com/michels-lab/LouderMe/actions/runs/48634519271) · [10](https://github.com/michels-lab/LouderMe/actions/runs/48634519360) · [11](https://github.com/michels-lab/LouderMe/actions/runs/48634519424) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48634519232) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48634519460) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48633620232) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48633620115) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48633620114) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48633620224) · [18](https://github.com/michels-lab/LouderMe/actions/runs/48634405232) · [19](https://github.com/michels-lab/LouderMe/actions/runs/48634405226) · [20](https://github.com/michels-lab/LouderMe/actions/runs/48634405246) · [21](https://github.com/michels-lab/LouderMe/actions/runs/48634405378)

---

## 2026-12-10 Monterrey — Granada: direct A/B integration, post-DSP mixer quality and recursive EQ continuity

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #228 integrated bb542788 after 3/3 exact CI; tested product files unchanged at merge. #227 da3d30e3 measured PCM ring/rolling loss recovery; #229 7b74dbe0 ratio-scaled FIR and final linked peaks, combined with #228; #230 c2b5bcf8 unchanged EQ band state and exact settled Boost bypass. #227 4/5 exact-head workflows SUCCESS; #229 0/4 exact-head workflows SUCCESS; #230 0/4 exact-head workflows SUCCESS. Signed disposable VM, physical independent external-app gain/EQ/rollback and owner direct A/B listening remain open.

- #228 exact `0b920dda6d8144b358f783568716d598fd770abb`: all 3 PR workflows SUCCESS. Hosted Windows job 149452714823 checked out `222f41601b9adcc3f4b8055ee941cf076b46e4fa`, built portable/setup and installed smoke. Merged `bb542788af4d3ce27d59a86cf053cdd58bfc8d4f`; tested vs integrated diff is documentation/governance only. Not proof of physical sound.
- #227 exact `da3d30e38f94cc4b7cd20305979455b121af7a82` native CI job 149453705334 on `92711ba74705977b2d327b1c837b589358c17e6e` PASSED actual ring-owner, coherent concurrent snapshots, exact flush/suppression/conservation, bounded overflow and corrected known-running child timeout/cleanup; MSIX and hosted Windows build/portable/setup/installed smoke also SUCCESS. WDK and Android gates checked separately; do not claim final integration until all exact gates pass on combined product.
- #229 source `8d30afb277cd3f0eb348ee65e96de96a976ccfc9`, refreshed non-force to `7b74dbe0c8629628381d80ae231d3a81b033fe5b` with exact #228 main before queued CI started. Root: post-DSP FIR ringing could exceed digital sample ceiling, then old independent channel clipping distorted balance; old FIR taps decreased as output-normalized transition width shrank. New final linked frame gain and exact integer-phase dry conversion; ratio-scaled symmetric 127–161 tap FIR with mirrored planar history, no new callback allocations; regressions for four rate ratios, actual step overshoot in float/PCM16/24/24-in-32, silent lane and dry bits. Independent Python/SciPy coefficient/model calculation (not C# runtime): worst stopband attenuation 192->48 kHz 13.36→53.43 dB, 48->16 16.88→53.73 dB, 96->48 43.72→56.62 dB, 48->44.1 unchanged 55.67 dB. Modeled 192->48 step peak 1.182513→1.0, exact proportional secondary lane in model. New C# actual regression CI pending; CPU and actual route latency unverified.
- #230 `c2b5bcf8ef68b33e3bbf97c3277c4e472f66c528`: root: changing one EQ slider reset all seven recursive filters; unchanged 60 Hz bank was cold after a 5ms fade. Preserve unchanged coefficient/state per channel in the new bank and only rebuild changed filters; explicit reset still clears state; exact settled Boost unity with existing inaudible fade threshold. Actual C++ regression across 32/48/96/192 kHz with rapid retarget/fragmentation/silent lane; active 300%→bit-exact dry at five rates. Independent Python model old unrelated treble edit first 25ms bass RMS ratio ~0.770–0.771, new ~1.0001–1.0003; two rapid edits modeled within 0.001 sample error. C++ executable CI not yet observed green. No local Windows SDK/device; attempt to obtain exact native source in container blocked by download policy, no compiled local claim. No independent agents launched.
- No additional implementation branches: three independent pending scopes at checkpoint, master convergence gate. No driver install, changes to default device, capture expansion, Android feature work or release. Stable distribution latest unchanged. Finish exact #227 CI then converge current product base without force; finish #229/#230 CI and combined installed/portable verification; physical signed authorized disposable VM, independent source PCM/gain/EQ and rollback plus owner low-volume direct A/B. No distribution reactivation.
- MASTER_SYNC_BLOCKED: master `bc1d51d50a676b49442e5ee145d064baeeb03d3a` pre-existing generated table disagrees with JSON for Michel's Life and IG Cleaner Pro; LouderMe row still on a798738e. Do not overwrite unrelated concurrent projects. Local checkpoint precedes safe central reconciliation.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/227) · [2](https://github.com/michels-lab/LouderMe/pull/228) · [3](https://github.com/michels-lab/LouderMe/pull/229) · [4](https://github.com/michels-lab/LouderMe/pull/230) · [5](https://github.com/michels-lab/LouderMe/commit/bb542788af4d3ce27d59a86cf053cdd58bfc8d4f) · [6](https://github.com/michels-lab/LouderMe/commit/8d30afb277cd3f0eb348ee65e96de96a976ccfc9) · [7](https://github.com/michels-lab/LouderMe/commit/da3d30e38f94cc4b7cd20305979455b121af7a82) · [8](https://github.com/michels-lab/LouderMe/commit/7b74dbe0c8629628381d80ae231d3a81b033fe5b) · [9](https://github.com/michels-lab/LouderMe/commit/c2b5bcf8ef68b33e3bbf97c3277c4e472f66c528) · [10](https://github.com/michels-lab/LouderMe/actions/runs/48630474846) · [11](https://github.com/michels-lab/LouderMe/actions/runs/48630475036) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48630474810) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48630746980) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48630745801) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48630745495) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48630746964) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48630745543) · [18](https://github.com/michels-lab/LouderMe/actions/runs/48633620232) · [19](https://github.com/michels-lab/LouderMe/actions/runs/48633620115) · [20](https://github.com/michels-lab/LouderMe/actions/runs/48633620114) · [21](https://github.com/michels-lab/LouderMe/actions/runs/48633620224) · [22](https://github.com/michels-lab/LouderMe/actions/runs/48633282949) · [23](https://github.com/michels-lab/LouderMe/actions/runs/48633282932) · [24](https://github.com/michels-lab/LouderMe/actions/runs/48633282878) · [25](https://github.com/michels-lab/LouderMe/actions/runs/48633283179)

---

## 2026-12-10 Monterrey — Granada: native route convergence, measured PCM transport and direct A/B isolation

**33% → 33% (4/12).** Windows first; stable Windows 0.1.22 / Android 0.1.15 unchanged. #226 integrated dd941588 after 5/5 exact CI; tested product files unchanged at merge. #227 da3d30e3 single-owner bounded PCM ring, measured conservation and rolling overflow recovery; #228 0b920dda consent-bound direct A/B with neutral managed APO and acknowledged shutdown. #227 0/5 exact-head workflows SUCCESS; #228 0/3 exact-head workflows SUCCESS. Signed disposable VM, independent external-app gain/EQ/rollback and owner direct A/B listening remain open.

- #226 head `5194e88d66d3f3701f35670d67836c84fc01cbb5` all five PR workflows SUCCESS. Actual Windows job 149400767699 checked out `c35eed65547aac506e78eaf6ef3f5031d806ec92` on `c2cdf274`; merge `dd941588093a970ec412fa78fa60f7d6f5edffc7` differs from tested merge only in documentation/progress/governance. No actual signed-driver or sound acceptance.
- #227 initial source `d5c56e07818df67bfd92f193f9e666221bb0dcec` replaces split BufferedWaveProvider/counters with one preallocated bounded frame ring, memory-only critical section for writes/read/flush/suppression/snapshot, exact independent conservation validation and rolling recovery (3 consecutive or 6 losses in 3s, no more than 2 resets in any 30s). GUI reads coherent consumed and flushed counters, rejects impossible accounting. Regression includes wrap, concurrent actual payload vs padding, closed/racing gate and loss budget. Initial MSIX SUCCESS; WDK static test still named old property, native CI failed existing PowerShell timeout fixture at local deadline/PID marker. Corrected static contract to require actual measured submitted/flush/suppression and final gate; separate known-running 1.2s timeout from cold launch end-to-end 8s fixture, assert exact timeout and owned cleanup, no production deadlines changed. New head `da3d30e38f94cc4b7cd20305979455b121af7a82`. #227 0/5 exact-head workflows SUCCESS; #228 0/3 exact-head workflows SUCCESS. No claim current CI green. Bounded locks may impact timing; physical latency remains unmeasured.
- #228 `0b920dda6d8144b358f783568716d598fd770abb` uses same PnP output identity as global route at panel mount, consent, playback and verification; reject same-ID replacement/owned/unknown/duplicate, allow same-identity rename. Hold existing neutral managed APO lease during playback/disposal; check actual legacy neutral state while worker polls; stop acknowledgement kept until timeout/error/success. No default change, installation or new capture. UI explains explicit turn-off requirement; fixtures test identity contract. Other third-party effects/physical sound unverified. Separate files from #227. No independent agents or local Windows SDK/device used.
- Release endpoint unchanged, 0.1.22/0.1.15; no new release or binary rehash. Converge #227/#228 exact current-base CI and integrate safely; fix any remaining failures without weakening gates. Verify signed authorized disposable VM, real external-app PCM/gain/EQ and rollback; owner low-level direct A/B. Keep stable distribution unchanged.
- Master sync pending until exact central row and table readback.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/226) · [2](https://github.com/michels-lab/LouderMe/pull/227) · [3](https://github.com/michels-lab/LouderMe/pull/228) · [4](https://github.com/michels-lab/LouderMe/commit/dd941588093a970ec412fa78fa60f7d6f5edffc7) · [5](https://github.com/michels-lab/LouderMe/commit/d5c56e07818df67bfd92f193f9e666221bb0dcec) · [6](https://github.com/michels-lab/LouderMe/commit/da3d30e38f94cc4b7cd20305979455b121af7a82) · [7](https://github.com/michels-lab/LouderMe/commit/0b920dda6d8144b358f783568716d598fd770abb) · [8](https://github.com/michels-lab/LouderMe/actions/runs/48615938182) · [9](https://github.com/michels-lab/LouderMe/actions/runs/48615938250) · [10](https://github.com/michels-lab/LouderMe/actions/runs/48615938209) · [11](https://github.com/michels-lab/LouderMe/actions/runs/48615938131) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48615938210) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48630017450) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48630017154) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48630017001) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48630745495) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48630746964) · [18](https://github.com/michels-lab/LouderMe/actions/runs/48630746980) · [19](https://github.com/michels-lab/LouderMe/actions/runs/48630745801) · [20](https://github.com/michels-lab/LouderMe/actions/runs/48630745543) · [21](https://github.com/michels-lab/LouderMe/actions/runs/48630474810) · [22](https://github.com/michels-lab/LouderMe/actions/runs/48630474846) · [23](https://github.com/michels-lab/LouderMe/actions/runs/48630475036)

---

## 2026-12-10 Monterrey — Granada: combined native convergence and end-to-end consented endpoint identity

**33% → 33% (4/12 acceptance milestones).** Windows first; stable Windows 0.1.22 and Android 0.1.15 unchanged. #224 integrated 3fb2624a (3/3 combined CI), #225 integrated a798738e (3/3 combined CI; tested merge tree identical). #226 5194e88d unifies GUI PnP selection, identity-safe refresh, driver property binding, consented source/output hashes in child, and direct output fence; 0/5 exact-head observed workflows SUCCESS. Signed disposable VM, physical independent external-app gain/EQ/rollback and direct A/B owner listening remain open.

- #224 exact `ffbdcd9898ee3a2e89ab217c59d6099bd910ffa4` 3/3 workflows SUCCESS. Actual [Windows job 149353669455](https://github.com/michels-lab/LouderMe/actions/runs/48602830457/job/149353669455) confirms native/managed APO write exclusion, unknown/nonneutral refusal, neutral lease release and other existing rollback tests. Merged `3fb2624a0be3075fc35cfbc9238fead1f813da70`; compared tested merge to actual merge, only documentation/governance paths differ.
- #225 `3f0016e6` 3/3 SUCCESS; refreshed non-force to `14012f3a8cf3221bbe265bd01f557ea97d8a3867` including #224. All three combined PR workflows SUCCESS; [Windows job 149396563587](https://github.com/michels-lab/LouderMe/actions/runs/48614790266/job/149396563587) checked out `2a96497a065ff29ba216157e1d625788d1e86d51` and passed normal desktop packaging and installed smoke gate. Merged `a798738ebedfbe41a22187e46b4ac2a9b666e715`; exact tested vs merged compare returned zero changed paths.
- #226 source root: GUI previously classified mutable display names while bridge classified PnP, selection/refresh and modal consent used only IDs; ancestry hash included IDs but not actual hardware/service properties. Implemented shared PnP discovery and output eligibility, refresh with same identity or explicit reselection, before/after async preflight checks, exact consent path hashes bound in interactive child before opening streams, and PnP-pinned shared direct physical route fence. Canonical length-framed ancestry includes normalized hardware IDs and service; order/case changes stable, metadata replacement rejected. Six files and two implementation commits; non-force combined refresh with #225; no changes to #225 files, no enabling embedded capture route or silent Windows defaults. Source regression fixtures for missing/duplicate/swapped hashes, renamed/replaced/unknown output, hardware/service replacement and stable ordering. CI at checkpoint: 0/5 exact-head observed workflows SUCCESS. No local .NET/Windows compiler or physical test available; no independent agents launched. PnP non-owned ancestry is not proof of a physical transducer or absence of other virtual devices.
- Distribution endpoint still lists 0.1.22/0.1.15 with six assets, no new release or binary rehash. No new milestone. Finish #226 exact current-base CI and integrate only after passing; signed authorized disposable VM for native global routing, external-app audio/gain/EQ and rollback; owner low-volume direct A/B. Keep legacy fallback and stable distribution unchanged until gates.
- MASTER_SYNC_BLOCKED until exact master row and generated table are verified; preserve concurrent app/master work.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/224) · [2](https://github.com/michels-lab/LouderMe/pull/225) · [3](https://github.com/michels-lab/LouderMe/pull/226) · [4](https://github.com/michels-lab/LouderMe/commit/3fb2624a0be3075fc35cfbc9238fead1f813da70) · [5](https://github.com/michels-lab/LouderMe/commit/a798738ebedfbe41a22187e46b4ac2a9b666e715) · [6](https://github.com/michels-lab/LouderMe/commit/5194e88d66d3f3701f35670d67836c84fc01cbb5) · [7](https://github.com/michels-lab/LouderMe/actions/runs/48602830097) · [8](https://github.com/michels-lab/LouderMe/actions/runs/48602830389) · [9](https://github.com/michels-lab/LouderMe/actions/runs/48602830457) · [10](https://github.com/michels-lab/LouderMe/actions/runs/48614790266) · [11](https://github.com/michels-lab/LouderMe/actions/runs/48614790343) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48614790373) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48615938131) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48615938250) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48615938182) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48615938210) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48615938209)

---

## 2026-12-10 Monterrey — Final Granada checkpoint: direct A/B green before combined validation

**33% → 33% (4/12).** Windows 0.1.22 / Android 0.1.15 stable unchanged. #223 merged 12817e2f with 5/5 PR workflows and identical tested tree. #224 old 3/3, combined ffbdcd98 new CI pending. #225 direct native A/B source 9c2c50aa 3/3 CI SUCCESS, Windows normal product installed/portable contract ran; combined head 3f0016e6 CI pending. Physical native direct A/B, signed independent global route and rollback still open.

- #225 original `9c2c50aa3d5fda9b5e6a66a81f9067c10254ff15` exact PR runs [Windows 48601954331](https://github.com/michels-lab/LouderMe/actions/runs/48601954331), [MSIX 48601954575](https://github.com/michels-lab/LouderMe/actions/runs/48601954575), [Android 48601954429](https://github.com/michels-lab/LouderMe/actions/runs/48601954429) SUCCESS. Windows [job 149350707536](https://github.com/michels-lab/LouderMe/actions/runs/48601954331/job/149350707536) checked out virtual merge `0cc540897e50e7ec701a2f6f3996e834914c603b` on previous base `ffee23fe`; actual packaged native direct installed/portable step passed. No sound output or physical device evidence.
- Refresh #225 non-force with current main and unchanged two product blobs: `3f0016e6097be9dee321662fc5dee306b2a10530`; [Windows 48603693725](https://github.com/michels-lab/LouderMe/actions/runs/48603693725), [MSIX 48603693691](https://github.com/michels-lab/LouderMe/actions/runs/48603693691) queued when checked. #224 combined `ffbdcd9898ee3a2e89ab217c59d6099bd910ffa4` [Windows 48602830457](https://github.com/michels-lab/LouderMe/actions/runs/48602830457), [MSIX 48602830389](https://github.com/michels-lab/LouderMe/actions/runs/48602830389), [Android 48602830097](https://github.com/michels-lab/LouderMe/actions/runs/48602830097) pending. Do not transfer prior green to fresh combined heads.
- MASTER_SYNC_BLOCKED: master report current-table alignment/concurrent master changes prevented verified central write in two attempts; no central update claimed. Local checkpoint `57f87fa5fe82cb65a3018124d091cccb543a5afd`; reconcile only LouderMe row on latest master and regenerate/validate current table. This is administrative, not a product gate. Complete combined #224/#225 exact-head CI, integrate without source collisions, verify main. Native global: signed disposable VM and external-app physical gain/EQ/rollback; native direct: owner low-volume A/B. No new release until applicable gates.

---

## 2026-12-10 Monterrey — Granada: native A/B root correction and PnP convergence

**33% → 33% (4/12 acceptance milestones).** Windows first; official 0.1.22/Android 0.1.15 unchanged. #223 PnP-owned virtual endpoint identity merged 12817e2f after 5/5 exact PR workflows and identical tested merge tree. #224 prior 3/3 green; combined-base refresh ffbdcd98 0/3 observed workflows SUCCESS. #225 9c2c50aa adds 192 kHz direct A/B PCM phase encoding, encoded per-lane gain/EQ and cancellation/completion checks; 2/3 observed workflows SUCCESS. Physical native A/B, signed independent global routing and rollback remain unverified.

- #223 source `fb58cf9e07edeb15346921044439f57f84955276`, PR tested virtual merge `1be0c88f32d77cbd749bea78a7104b54b01d7cca`; actual merge `12817e2f1fd89cf5128208aae7e7e162b4235309` has the same tree `a6e6ceb69404b8df6dd6c6bce40290ce287d2a58`. All five exact PR workflows SUCCESS; MSIX, native interop and WDK logs explicitly show checkout of that tested merge and PnP negative fixtures PASS. Unsigned VM kit only; not installed, signed or audible evidence.
- #224 prior `4cdb3e84014708ffd2ca3495e09062da59a24999` 3/3 SUCCESS; no overlap with #223 paths. Non-force merge of current main into branch at `ffbdcd9898ee3a2e89ab217c59d6099bd910ffa4` preserves prior commits and all three product blobs, combined checks not inherited. No source changes beyond integration.
- #225: old 192 kHz stereo A/B single 7,680,000-byte float packet violated the existing 4 MiB adapter ceiling. Encode each 3,840,000-byte phase independently; preserve original PCM peak guard; decode encoded mixer bytes and validate each lane against expected gain/EQ. Cancellation during preparation, first-wins callback receipt, actual aligned consumed frames and negative fixtures (partial, error, missing channel, cancellation, float/24-in-32 192 kHz). Two files, +112/-32 at initial PR creation, no native route/driver, APO or Android changes. Two contents-API writes failed; verified unchanged branch, recovered via Git tree/commit and non-force ref. No local Windows SDK/audio device, no independent agents, no actual hardware proof. Exact CI results at checkpoint only; no release.
- Official release endpoint and two manifest versions/URLs inspected; no new download/re-hash of binaries. User's positive listening applies to existing Global Boost, not native A/B. No milestone increment. Converge #224 and #225 only after exact current-base checks; run signed disposable Windows VM with external-app PCM/EQ, exact endpoint/rollback and owner low-volume direct A/B listening. No Android feature work or new release until applicable gates.
- MASTER_SYNC_BLOCKED until central row and current Markdown table are confirmed on master main; concurrent master changes must be preserved.

Evidence: [1](https://github.com/michels-lab/LouderMe/pull/223) · [2](https://github.com/michels-lab/LouderMe/pull/224) · [3](https://github.com/michels-lab/LouderMe/pull/225) · [4](https://github.com/michels-lab/LouderMe/commit/12817e2f1fd89cf5128208aae7e7e162b4235309) · [5](https://github.com/michels-lab/LouderMe/commit/ffbdcd9898ee3a2e89ab217c59d6099bd910ffa4) · [6](https://github.com/michels-lab/LouderMe/commit/9c2c50aa3d5fda9b5e6a66a81f9067c10254ff15) · [7](https://github.com/michels-lab/LouderMe/actions/runs/48599349194) · [8](https://github.com/michels-lab/LouderMe/actions/runs/48599349363) · [9](https://github.com/michels-lab/LouderMe/actions/runs/48599349668) · [10](https://github.com/michels-lab/LouderMe/actions/runs/48599348931) · [11](https://github.com/michels-lab/LouderMe/actions/runs/48599349257) · [12](https://github.com/michels-lab/LouderMe/actions/runs/48600138858) · [13](https://github.com/michels-lab/LouderMe/actions/runs/48600138967) · [14](https://github.com/michels-lab/LouderMe/actions/runs/48600139008) · [15](https://github.com/michels-lab/LouderMe/actions/runs/48602830389) · [16](https://github.com/michels-lab/LouderMe/actions/runs/48602830457) · [17](https://github.com/michels-lab/LouderMe/actions/runs/48602830097) · [18](https://github.com/michels-lab/LouderMe/actions/runs/48601954575) · [19](https://github.com/michels-lab/LouderMe/actions/runs/48601954429) · [20](https://github.com/michels-lab/LouderMe/actions/runs/48601954331)

---

## 2026-12-10 — Owner listening clarification

Owner clarified on 2026-12-10: the excellent sound and external-app listening were with Global Boost, not the native direct A/B panel. Native direct physical listening and independent global C++ route are not yet accepted; positive existing Global Boost listening is retained. The reported observation is not a native C++ physical test. No milestone or version change. The published 0.1.22 still has verified synthetic packaged native PCM contracts; owner direct listening is pending.

---

## 2026-12-10 — Official native direct Windows release and owner listening feedback

**33% (4/12 full milestones).** Windows 0.1.22 officially published; six public asset digests and both manifests verified. Owner reported excellent listening quality and confirmed testing other apps on 2026-12-10. This is positive real-user audio feedback; exact apps, endpoint, APO state and native global route are not established. #220 98af77ea: 1/5 workflows passed at checkpoint; #221 ade19424: 0/3 workflows passed at checkpoint. External native selective EQ and signed-driver route remain under development; updater dispatcher regression addressed in separate PR.

- Official Windows Setup and Portable v0.1.22 distributed with unchanged Android v0.1.15. Source release exact merge 014e45e904b9c92752a7b98d5beb498bc57d562d; parallel build rerun succeeded; public publisher 48589230140 succeeded; all six digests and both stable feeds verified.
- Owner reports “SE ESCUCHA INCREIBLE” and “SI HICE LA PRUEBA CON OTRAS APPS”. Qualitative positive acceptance of actual use, not independent driver signing, calibrated acoustic measurement, or proof that other applications bypassed APO. No specific app or device inferred.
- #220: real independent-source frequency stimulus, bridge EQ configuration, lane-specific physical measurement, five-phase selective cut/control/repeat, signed VM runner integration and regression fixtures. #221: real WinForms message loop, explicit phase handshake, single-thread update ownership, diagnostics. The initial updater failure did not emit its original exception; scheduling hazard identified, exact historical root cause not independently reproduced. CI pending per snapshot above.

Evidence: [stable release](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.15-desktop-v0.1.22) · [source release run](https://github.com/michels-lab/LouderMe/actions/runs/48584992919) · [Windows rerun](https://github.com/michels-lab/LouderMe/actions/runs/48584991128) · [public publisher](https://github.com/michels-lab/LouderME-Releases/actions/runs/48589230140) · [PR 220](https://github.com/michels-lab/LouderMe/pull/220) · [PR 221](https://github.com/michels-lab/LouderMe/pull/221)

---

## 2026-12-10 Monterrey — Windows native direct v0.1.22 source release

**33% → 33% (4/12).** Native direct Windows 0.1.22: #217/#218 integrated; #219 merged 014e45e9 after 5/5 exact PR CI. Stable source release desktop-v0.1.22 exists with exact installed/portable C++ DSP and nine rendered screenshot hashes validated by release run 48584992919. Parallel main build 48584991128 failed at updater self-test after WINDOWS_UPDATE_SESSION_CONTRACT_PASS; rerun requested, public transfer held pending exact recheck. Global independent application audio and signed driver remain unverified.

- #217 and #218 completed and merged; #219 introduces normal-product direct PCM playback, six Boost levels, seven EQ bands, and bundled native C++ in installed/portable Windows. PR CI passed all five workflows.
- Stable source release run 48584992919 succeeded on exact merge SHA; verified actual installed/isolated portable native checks and nine running-form screenshots. Windows Setup SHA-256 f215e650429b4956c1e3205d738c337b5a4d9db8b5a8168f2ac84ba18eb1783e; Portable SHA-256 4f09a1b7fee70033ac727e51ca9334ce4a04cc9e4dbe4ab7f88fc35b6c2f53fb. No public feed update yet. No hardware or global native driver acceptance.
- Parallel Windows build failed at verify_release_identity.ps1 line 37 after update session PASS. Exact cause not established; source release and PR passed same gate. Requested failed-job rerun, not a bypass. Confirm exact main build rerun 48584991128, then transfer source Windows 0.1.22 with unchanged Android 0.1.15 to official unified distribution; verify all six assets and feeds. Owner direct listening and global driver acceptance remain separate.

Evidence: [pull/217](https://github.com/michels-lab/LouderMe/pull/217) · [pull/218](https://github.com/michels-lab/LouderMe/pull/218) · [pull/219](https://github.com/michels-lab/LouderMe/pull/219) · [commit/014e45e904b9c92752a7b98d5beb498bc57d562d](https://github.com/michels-lab/LouderMe/commit/014e45e904b9c92752a7b98d5beb498bc57d562d) · [runs/48578398310](https://github.com/michels-lab/LouderMe/actions/runs/48578398310) · [runs/48584992919](https://github.com/michels-lab/LouderMe/actions/runs/48584992919) · [runs/48584991128](https://github.com/michels-lab/LouderMe/actions/runs/48584991128) · [tag/desktop-v0.1.22](https://github.com/michels-lab/LouderMe/releases/tag/desktop-v0.1.22)

---

## 2026-12-10 Monterrey — Granada native route convergence and external-source evidence

**33% → 33% (4/12).** Native audio convergence: #214 (5/5 exact PR workflows) merged e7a0c060, #215 (3/3) merged 46f8e54c, #216 (3/3) merged f3ab2fa1. New #217 371f6446 bounded VM subprocess/rollback gate, native and catalog trust CI PASS, Android/WDK pending; #218 239b81f9 independent source completion and sticky endpoint/format continuity, corrected obsolete static checks, exact CI pending. Physical external-app DSP/EQ, production driver signing and release acceptance remain unverified.

- #214/#215: all exact PR checks green; compared current main drift and merged without source collisions. #216: stopped PCM receipt conservation, bounded retained tail, no suppression or flush, independent positive/negative/persisted validation; 17 added adversarial cases; exact native/Android/WDK PR workflows SUCCESS, then merged. No signed or physical audio proof inferred from hosted CI.
- #217: 120-second virtual and 45-second physical parent subprocess deadlines, safe argument handling, failure propagation and owned-process cleanup; initial push 48570305300 failed on the old unbounded invocation source marker. Corrected the contract to require bounded invocation and ordered receipt; exact final native PR and push and catalog trust checks SUCCESS; remaining PR checks pending at checkpoint.
- #218: source completion uses actual full aligned PCM consumption, callback lifetime and exact sticky route/format checks. Original WDK 48571170850 failed two static assertions (old method name and bare capture enum); replaced with actual capture activation prohibitions and completion/continuity assertions at 239b81f9. All new exact checks pending at checkpoint, no prior PASS transferred.
- No physical machine or signed VM used, no signing keys created, no release. No independent agents executed. Existing stable Windows 0.1.21 and Android 0.1.15 unchanged. Independent-source selective EQ remains unimplemented as a complete physical A/B campaign. Converge #217/#218 only after exact required checks; validate combined main, run owner-authorized signed disposable Windows VM including external-app PCM, selective EQ, cleanup and rollback. Production signing and stable release gates remain separate.

Evidence: [pull/214](https://github.com/michels-lab/LouderMe/pull/214) · [pull/215](https://github.com/michels-lab/LouderMe/pull/215) · [pull/216](https://github.com/michels-lab/LouderMe/pull/216) · [pull/217](https://github.com/michels-lab/LouderMe/pull/217) · [pull/218](https://github.com/michels-lab/LouderMe/pull/218) · [commit/e7a0c0601de654071ccb003b44031dcaad182ab8](https://github.com/michels-lab/LouderMe/commit/e7a0c0601de654071ccb003b44031dcaad182ab8) · [commit/46f8e54c8a3421d055e6e985b803b11fe44db716](https://github.com/michels-lab/LouderMe/commit/46f8e54c8a3421d055e6e985b803b11fe44db716) · [commit/f3ab2fa184dbdbdd4dd30d7133be73d811cb1b47](https://github.com/michels-lab/LouderMe/commit/f3ab2fa184dbdbdd4dd30d7133be73d811cb1b47) · [commit/371f64468731be5cd1fd55fed420039f36ad3100](https://github.com/michels-lab/LouderMe/commit/371f64468731be5cd1fd55fed420039f36ad3100) · [commit/239b81f94f91f3e0c023cefd1a85c07f2e23d205](https://github.com/michels-lab/LouderMe/commit/239b81f94f91f3e0c023cefd1a85c07f2e23d205) · [runs/48569596059](https://github.com/michels-lab/LouderMe/actions/runs/48569596059) · [runs/48569596104](https://github.com/michels-lab/LouderMe/actions/runs/48569596104) · [runs/48569596288](https://github.com/michels-lab/LouderMe/actions/runs/48569596288) · [runs/48570837962](https://github.com/michels-lab/LouderMe/actions/runs/48570837962) · [runs/48570837808](https://github.com/michels-lab/LouderMe/actions/runs/48570837808) · [runs/48570305300](https://github.com/michels-lab/LouderMe/actions/runs/48570305300) · [runs/48571170850](https://github.com/michels-lab/LouderMe/actions/runs/48571170850)

---

## 2026-12-10 — #214 route UI follow-through

Candidate predecessor 322cf6bee1645dd6d05f14e99b7b442656856915: exact native CI 48565072946, Android 48565073640, MSIX 48565072936 and Windows 48565073043 SUCCESS at observation; WDK pending, no result transferred to final candidate. Extend the same epoch guard to modal high-gain consent, Boost/EQ/reset success/error UI callbacks, exact start pair after modal, and Stop for an unconfirmed exited child. Preserve fail-closed controls when teardown is uncertain. No actual endpoint, VM, audio playback or release.

---

## 2026-12-10 Monterrey — Granada native route acceptance hardening

**33% (4/12), no additional acceptance milestone claimed.** Owner requested a final release to test independent audio. Current stable Windows 0.1.21 still uses APO; native virtual driver production signing, authorized disposable VM and physical route are not verified. Distribution standby must not be bypassed by a laboratory build. Source baseline `601e0e79742df5a09bb8bfd9b2c63d10e60c422f`; no open PR at intake. Three functional fixes on `granada/native-route-acceptance-hardening-20261210`: bind queued GUI controls to the original process/epoch before asynchronous gates; detect stalled short PCM tails and sustained tiny render callbacks; require per-lane native gain and selective EQ A/B acceptance, not only aggregate amplitude. Regression fixtures added to existing native/Store contracts. No hardware, production signing, new release or independent agent run. CI pending at source commit; verify exact head and repair before integration. Independent review recommended for VM signing/rollback and physical-path readiness. Eight Sources v2.0 and live authority checked; current Windows-first policy preserved. No Android feature change.

---

## 2026-12-09 Monterrey — Granada final convergence: #212 and #213 integrated

**33% → 33% (4/12).** [#213](https://github.com/michels-lab/LouderMe/pull/213) merged [17ec40d](https://github.com/michels-lab/LouderMe/commit/17ec40d427594fbabffec476058b3c978cc1204a) after exact `7ead228b828b07b7ffbc2ce49a36846472c4ba57` [Windows 48469247199](https://github.com/michels-lab/LouderMe/actions/runs/48469247199), [MSIX 48469247255](https://github.com/michels-lab/LouderMe/actions/runs/48469247255), [Android 48469247307](https://github.com/michels-lab/LouderMe/actions/runs/48469247307) all SUCCESS. Main drift and merge comparison to tested head contain ten documentation/governance paths only. Actual [Windows job 148888991294](https://github.com/michels-lab/LouderMe/actions/runs/48469247199/job/148888991294) logged new manifest-before/after-transfer, withdrawal, replacement, cancel, final audio gate and previous installed upgrade/uninstall/render tests PASS. Android actual installed compatibility completed; no Android feature change. Together with #212 integrated 72557d45, two PRs converged and new updater implementation +194/-8 across five files. File Steward replacement 48468937934 SUCCESS, matching source-bound receipt; independent current-head external attestation still pending. Existing #192 and #202 acceptance gates remain open for actual physical recovery/upgrade. No duplicate branch, no independent agent, no real publisher withdrawal or live installer download/launch, no signed VM or acoustic test, no release. Stable 0.1.21 Windows / 0.1.15 Android remains unchanged; distribution standby. Next Windows block: inspect actual startup/install or crash recovery issues without weakening gates; signed disposable VM and physical device remain separate. Recommend independent read-only review of updater consent/race boundaries and privileged APO/VM recovery.

---

## 2026-12-09 Monterrey — #213 exact Windows updater regression checkpoint

Exact `7ead228b828b07b7ffbc2ce49a36846472c4ba57` [Windows job 148888991294](https://github.com/michels-lab/LouderMe/actions/runs/48469247199/job/148888991294) SUCCESS: logs confirm WINDOWS_UPDATE_SESSION_CONTRACT_PASS, WINDOWS_UPDATE_TWO_SURFACE_UI_CONTRACT_PASS, fresh stable manifest before/after download, withdrawal, replacement, cancellation and final audio gate PASS, strict manifest contract, installed render geometry and Setup/Portable upgrade/uninstall PASS. [MSIX 48469247255](https://github.com/michels-lab/LouderMe/actions/runs/48469247255) SUCCESS. Exact PR CI 48469247307 in_progress; 48469247255 success; 48469247199 success; Android build job 148888991858 SUCCESS, installed emulator job 148889804192 tracked separately. [#212 merge Windows 48468937892](https://github.com/michels-lab/LouderMe/actions/runs/48468937892) SUCCESS. File Steward proof at 7d004897314cbbdcc1f187ba608aba7305c9838d binds audited SHA 72557d456d08804de6744cab90996b17390033ef, run 48468937934 attempt 1, same inventory fingerprint as SUMMARY, report-only diff and retained artifact 16365081574; independent external current-head attestation not asserted. Master [96c731d](https://github.com/michels-lab/Michel-Software-Standards/commit/96c731db25a220005218d92dcc92dbcda79b10e5) readback and [governance CI 48469463139](https://github.com/michels-lab/Michel-Software-Standards/actions/runs/48469463139) SUCCESS. No live installer download/launch, physical acceptance or release; 33% unchanged. Reenter existing #213 and integrate only after all exact gates pass. Independent read-only review recommended: verify #213 manifest revocation and consent timing on exact SHA, #212 privileged configuration rollback limitations, signed disposable VM and physical route; no other agent executed.

---

## 2026-12-09 Monterrey — Granada #212 convergence and #213 stable update authorization

**33% → 33% (4/12).** [#212](https://github.com/michels-lab/LouderMe/pull/212) merged [72557d4](https://github.com/michels-lab/LouderMe/commit/72557d456d08804de6744cab90996b17390033ef) after exact `980b41a5b7154d285cdee70a57bffc5cb27316b0` [Windows 48453846430](https://github.com/michels-lab/LouderMe/actions/runs/48453846430), [MSIX 48453846429](https://github.com/michels-lab/LouderMe/actions/runs/48453846429), [Android 48453846420](https://github.com/michels-lab/LouderMe/actions/runs/48453846420) SUCCESS. Main drift only ten documentation/governance paths. Actual [Windows job 148836622731](https://github.com/michels-lab/LouderMe/actions/runs/48453846430/job/148836622731) logs confirm historical profile migration, APO consent/rollback/duplicate refusal, listening exact restore, startup Setup/Portable upgrade/uninstall, installed render geometry. Not actual APO/UAC or physical-device acceptance. P0 #192 remains open.

Master queue P0 File Steward [48454161583](https://github.com/michels-lab/LouderMe/actions/runs/48454161583) investigated: source c197da53 audit completed, publication refused competing_inventory_snapshot on remote d137beb7; protective refusal, no code defect or relaxed gate. Replacement exact merge-head [48468937934](https://github.com/michels-lab/LouderMe/actions/runs/48468937934) SUCCESS; independent external exact-current attestation remains separate. No rerun of obsolete source or duplicate governance implementation.

New functional [#213](https://github.com/michels-lab/LouderMe/pull/213) [7ead228](https://github.com/michels-lab/LouderMe/commit/7ead228b828b07b7ffbc2ce49a36846472c4ba57), one commit, five files +194/-8. #202 / M10: stale previously consented manifest could authorize an installer despite feed withdrawal/replacement; install predicate missed pending Boost/EQ commits and active audio gestures. Reuse current shared Home/About lease and installer SHA/launch lock; bounded official feed revalidation with no-cache/no-store before transfer AND launch, full manifest equality/newer version; failed/cancelled revalidation revokes shared consent, explicit fresh check required. Final audio guard after awaited feed. New controller, service and lease fixtures for changed installer/portable hash/tag/version, withdrawn release before/during transfer, cancellation and late audio; no live download/launch. Exact CI 48469247199 in_progress; 48469247255 in_progress; 48469247307 in_progress. [Audit](https://github.com/michels-lab/LouderMe/blob/7ead228b828b07b7ffbc2ce49a36846472c4ba57/docs/audits/GRANADA_2026-12-09_WINDOWS_UPDATE_FEED_REVALIDATION.md). CDN and post-check changes remain possible; no signature or physical upgrade claim.

Five non-PR open issues at intake, one PR converged then one new PR. No observed competing product writer, no persistent reservation. Eight Sources v2.0 reviewed, live authority checked. No actual signed VM/physical audio or independent agent execution. Recommend read-only independent review of update consent/launch and privileged APO/VM recovery; no production mutation. Stable release unchanged Windows 0.1.21 / Android 0.1.15, six asset names verified, no rehash/release. Distribution standby, Android functional work held. Reenter existing #213 exact CI, resolve failure and merge only when applicable gates pass. No new acceptance milestone.

---

## 2026-12-09 Monterrey — #212 final candidate, direct-include safety and exact CI handoff

Final [#212](https://github.com/michels-lab/LouderMe/pull/212) candidate [980b41a](https://github.com/michels-lab/LouderMe/commit/980b41a5b7154d285cdee70a57bffc5cb27316b0), four commits, five files, +403/-62. Ten added fixtures cover five ambiguous direct Include spellings alone and alongside canonical include, checking unchanged files and no permission grant, across status, connect, apply, import and diagnostic. No inference about nested foreign includes. Predecessor ae5e847 [Windows job 148835027916](https://github.com/michels-lab/LouderMe/actions/runs/48453379830/job/148835027916) logged PASS for exact historical settings migration, revision/restore, portable preferences, two generations and crash injection, consent-only APO connection/rollback, listening fingerprint/restoration, output route and slider commits; installer build succeeded but final job cancelled after supersession. [MSIX 48453379840](https://github.com/michels-lab/LouderMe/actions/runs/48453379840) succeeded at predecessor only. Do not transfer these results to final SHA. Exact final CI: 48453846420 in_progress; 48453846430 queued; 48453846429 in_progress. [Audit](https://github.com/michels-lab/LouderMe/blob/980b41a5b7154d285cdee70a57bffc5cb27316b0/docs/audits/GRANADA_2026-12-09_WINDOWS_APO_CONSENT_TRANSACTION.md). No actual elevated APO setup, hardware test, kill/power-loss atomicity, or release. 4/12 unchanged. Reenter existing #212; verify all exact applicable gates, fix any failure before merge, and preserve P0 #192 and signed native VM acceptance. No independent agent launched; recommend second review of privileged connection and rollback, and signed VM procedure.

---

## 2026-12-09 Monterrey — Granada #211 convergence and #212 stable Windows APO configuration protection

**33% → 33% (4/12).** [#211](https://github.com/michels-lab/LouderMe/pull/211) merged [5f7a3dd](https://github.com/michels-lab/LouderMe/commit/5f7a3ddb0fa53b7b1e26a708c09e83c240f9f62b) after all four exact `c3bc5406295c942f18651493a208632c4a27aa13` PR workflows SUCCESS: [native 48431380965](https://github.com/michels-lab/LouderMe/actions/runs/48431380965), [WDK 48431381071](https://github.com/michels-lab/LouderMe/actions/runs/48431381071), [MSIX 48431380934](https://github.com/michels-lab/LouderMe/actions/runs/48431380934), [Android 48431380986](https://github.com/michels-lab/LouderMe/actions/runs/48431380986); native push 48431370447 success. Main drift only ten documentation/governance paths. Stable 0.1.21 Windows / 0.1.15 Android and six asset names verified; no rehash/publication.

New Windows stable-path [#212](https://github.com/michels-lab/LouderMe/pull/212), exact candidate [ae5e847](https://github.com/michels-lab/LouderMe/commit/ae5e847c8a19ca32e05fe0d39e9f9418c87a3094), three commits, five files +350/-60. Prioritize P0 #192 and route protection over another laboratory-only block. Source review found ordinary Apply automatically linked config.txt, created missing managed target and truncated files without rollback; duplicate direct includes could appear configured. Implement explicit-consent-only link after limited grant, neutralize/archive exact old generated disconnected gain with verified SHA-256 backup, reject unknown filters/duplicate include and invalid UTF-8, bounded reads, deny-write main and exclusive managed writer, rollback exact bytes on catchable failure, preserve BOM and original main prefix, normal slider saves but never reconnects. Existing temporary diagnostic remains separate. Added regression fixtures in ordinary Windows contract, not a Developer Edition. First candidate 32e746d [Windows 48452848773](https://github.com/michels-lab/LouderMe/actions/runs/48452848773) passed the new APO engine contract log but failed overall APO step (listening probe fixture relied on implicit link); fixed fixture in 39e59fc, added foreign filter/status guards at ae5e847. No older CI transferred to final. Exact CI 48453379890 in_progress; 48453379840 in_progress; 48453379830 in_progress. [Audit](https://github.com/michels-lab/LouderMe/blob/ae5e847c8a19ca32e05fe0d39e9f9418c87a3094/docs/audits/GRANADA_2026-12-09_WINDOWS_APO_CONSENT_TRANSACTION.md). No local dotnet/pwsh; hosted tests required.

Five non-PR open issues at intake, one PR converged then one new PR opened. No observed competing product writer, no persistent reservation per current owner mandate. No independent agent executed; recommend read-only second review of privileged APO setup and signed VM installation/rollback. Catchable failure rollback is not kill/power-loss atomicity; nested/alternate foreign includes and unrelated external tools not certified. No actual APO/UAC, VM or physical audio operation. Preserve #48 closed history and M11 incomplete. P0 #192 remains open; physical cleanup/upgrade acceptance not proven. Distribution standby; no Android feature, no publication. Reenter #212 exact Windows/MSIX/Android CI, repair actual failures and integrate only all applicable gates pass. 4/12 unchanged.

---

## 2026-12-09 — #211 exact DSP and compatibility checkpoint

Exact `c3bc5406295c942f18651493a208632c4a27aa13` [Windows C++ job 148758597538](https://github.com/michels-lab/LouderMe/actions/runs/48431380965/job/148758597538) and [Linux C++ job 148758598045](https://github.com/michels-lab/LouderMe/actions/runs/48431380965/job/148758598045) both passed 2/2 CTest executables (own DSP and C ABI). New tests invoked by native suite: 24 rate/layout pairs, linked peak ratio, quiet gain, dry return, combined EQ and malformed PCM reference parity. [Native managed bridge job 148758598025](https://github.com/michels-lab/LouderMe/actions/runs/48431380965/job/148758598025) passed existing 21 seven-band format/band combinations, 11 conversion matrices x60 fragmented packets and route, queue, receipt and silence controls. Native PR and push successful; exact CI 48431381071 pull_request in_progress; 48431380965 pull_request success; 48431380934 pull_request success; 48431380986 pull_request in_progress; 48431370447 push success. [#48](https://github.com/michels-lab/LouderMe/issues/48) was closed as completed at 21:54:57 UTC before this campaign; no automatic reopen, but acceptance criteria for signed VM, actual physical audio, rollback and true peak remain unverified, M11 unchanged. No separate agent dispatched. Recommend read-only independent review of the signed-VM install/restore path and linked limiter distortion/true-peak limits. No device operation or publication. Master earlier checkpoint 2ab7b510af004e34d369b43d2bd703ee8b471a29 verified by readback; update latest results bounded to LouderMe row. 4/12, 33% unchanged. Reenter existing #211; merge only after all applicable exact workflows succeed and main diff is safe.

---

## 2026-12-09 — Granada #210 convergence and #211 native linked peak protection

**33% → 33% (4/12).** [#210](https://github.com/michels-lab/LouderMe/pull/210) integrated [8cb4588](https://github.com/michels-lab/LouderMe/commit/8cb45880209ceb7a246eb198c47a751305a7fc73) after all four exact `c0f32899483df37908726ff899c1a38ae0b3e6da` PR workflows passed: [native 48415119147](https://github.com/michels-lab/LouderMe/actions/runs/48415119147), [WDK 48415119145](https://github.com/michels-lab/LouderMe/actions/runs/48415119145), [MSIX 48415119167](https://github.com/michels-lab/LouderMe/actions/runs/48415119167), [Android 48415119199](https://github.com/michels-lab/LouderMe/actions/runs/48415119199); native push 48415067204 success. Main advance before merge only documentation/governance paths.

New product DSP [#211](https://github.com/michels-lab/LouderMe/pull/211), exact [c3bc540](https://github.com/michels-lab/LouderMe/commit/c3bc5406295c942f18651493a208632c4a27aa13), two commits, six files, +140/-9 at checkpoint. Numerical reproduction using Python: input 0.8/0.2, 300% gain, old independent knee output approximately 1.0/0.6, relative level 4.437 dB instead of input 12.041 dB; linked limiter 1.0/0.25 preserves 12.041 dB. Fixed shared frame attenuation including hard ceiling in transitions, no heap allocation, same mono knee, exact valid dry bypass. Clamp invalid finite oversized samples before recursive EQ, sanitize NaN/Inf. C++ regressions: 24 rate/layout combinations, proportional combined EQ/Boost, quiet 3x, bypass, malformed input reference and C ABI; corrected fixture warmup so silent lane has no prior signal. [Audit](https://github.com/michels-lab/LouderMe/blob/c3bc5406295c942f18651493a208632c4a27aa13/docs/audits/GRANADA_2026-12-09_NATIVE_LINKED_LIMITER.md). Exact CI 48431380934 pull_request in_progress; 48431380965 pull_request in_progress; 48431380986 pull_request in_progress; 48431381071 pull_request in_progress; 48431370447 push in_progress. No local source build (git DNS unavailable); numerical reproduction not old-suite execution. No acoustic true-peak, hardware, signed-driver or published feature claim.

Intake five non-PR open issues (canonical #48 not returned in open list; preserve its actual state rather than reopen automatically), one open PR, no stacked/draft. Converged existing candidate then opened one new product DSP PR. No persistent reservation or concurrent writer observed; no independent agent run. Stable release unchanged 0.1.21 Windows / 0.1.15 Android, six asset names verified, not rehashed. Standby distribution and Android features preserved. Reenter existing #211 exact CI and fix failures before merge. Recommend independent review of actual VM driver install/restore before physical validation; no access to authorized signed disposable VM or physical devices. No new verified acceptance milestone.

---

## 2026-12-09 — #210 exact native regression and convergence checkpoint

Candidate `c0f32899483df37908726ff899c1a38ae0b3e6da`: [native PR 48415119147](https://github.com/michels-lab/LouderMe/actions/runs/48415119147), [native push 48415067204](https://github.com/michels-lab/LouderMe/actions/runs/48415067204) and [MSIX 48415119167](https://github.com/michels-lab/LouderMe/actions/runs/48415119167) SUCCESS. Actual [Windows managed/native job 148700987059](https://github.com/michels-lab/LouderMe/actions/runs/48415119147/job/148700987059) logs confirm new virtual positive and negative receipt checks, energy/peak continuity, persisted 100/150 and silence evidence, evidence-bound v2 offline replay, 21 native EQ combinations and existing physical negative regressions passed. Exact PR workflows at checkpoint: 48415119145 in_progress; 48415119147 success; 48415119199 in_progress; 48415119167 success. WDK derivation and Android build stages successful; final packaging/installed checks tracked separately. Master prior checkpoint [381a34b](https://github.com/michels-lab/Michel-Software-Standards/commit/381a34b29c18cd33fa9915ae1b2cedebbd279ce8) and [governance CI 48415662895](https://github.com/michels-lab/Michel-Software-Standards/actions/runs/48415662895) verified. No merge until required checks succeed, no physical or release evidence; 33% (4/12). No duplicate implementation, no persistent reservation, no live writer after handoff.

---

## 2026-12-09 — Granada #209 integration and #210 PCM receipt integrity

**33% → 33% (4/12).** [#209](https://github.com/michels-lab/LouderMe/pull/209) merged [7cb5fa61](https://github.com/michels-lab/LouderMe/commit/7cb5fa61b233c66eadd68cb034f6e7ce6a9b9b30) after exact `0a3131cceafa38f9ae5eda278138681a660b7f88` native [48412566119](https://github.com/michels-lab/LouderMe/actions/runs/48412566119), [WDK 48412566095](https://github.com/michels-lab/LouderMe/actions/runs/48412566095), [MSIX 48412566215](https://github.com/michels-lab/LouderMe/actions/runs/48412566215), [Android 48412566083](https://github.com/michels-lab/LouderMe/actions/runs/48412566083) and native push 48412508915 SUCCESS; merge compared to tested head differs only in ten documentation/governance/report paths. No signed or installed driver or physical audio claim.

New [#210](https://github.com/michels-lab/LouderMe/pull/210), [c0f32899](https://github.com/michels-lab/LouderMe/commit/c0f32899483df37908726ff899c1a38ae0b3e6da), 1 commit, 11 files, +196/-58. Python device-free reproduction (48000 samples, amplitude 0.02 at 880 Hz): matched440 7.96e-19, RMS 0.0141421, peak 0.02; old virtual silence gate accepts, strengthened energy/peak threshold rejects. Add full-precision virtual wire metrics, shared positive/negative live and persisted gate, compare virtual capture/source durations, retain physical RMS/peak/coherence and negative dropped frames; reject incomplete historical receipts rather than fabricate values. Existing receipt bundle layout retained. Adversarial PowerShell fixtures and static integration assertions. Exact PR CI 48415119167 in_progress; 48415119199 in_progress; 48415119145 in_progress; 48415119147 success; push 48415067204 success. [Audit](https://github.com/michels-lab/LouderMe/blob/c0f32899483df37908726ff899c1a38ae0b3e6da/docs/audits/GRANADA_2026-12-09_NATIVE_PCM_RECEIPT_INTEGRITY.md). No local pwsh or dotnet installed; native execution via hosted CI only.

Intake 6 open non-PR issues, 1 PR, no drafts or stacked PR; converged #209, opened one #210 in #48 family. Current master mandate removes persistent reservations for human/chat work; no new claim, no concurrent writer interfered with. No Claude analyst log found (404 on expected path and no matching tree entry); no external agent dispatched. Reviewed Windows #192 and #202 existing persistence/update safety implementation; no duplicate branch. Distribution remains standby; stable 0.1.21 Windows / 0.1.15 Android, six asset names checked, no rehash or publication. Physical device/VM/signature and owner acceptance unavailable. Reenter #210 exact CI, fix failure if any before merge; signed disposable VM remains separate. No new verified acceptance milestone.

---

## 2026-12-09 — #209 Android regression checkpoint

Exact candidate `0a3131cceafa38f9ae5eda278138681a660b7f88`: [Android CI 48412566083](https://github.com/michels-lab/LouderMe/actions/runs/48412566083) SUCCESS, including installed Home/About. 3/4 PR workflows successful (native, MSIX, Android); full WDK workflow still pending at this observation. No merge or new release; 4/12 acceptance milestones unchanged. Reenter existing #209, not a new implementation branch. The WDK gate and physical acceptance remain distinct.

---

## 2026-12-09 — #209 exact native regression and handoff checkpoint

Native [PR CI 48412566119](https://github.com/michels-lab/LouderMe/actions/runs/48412566119), [push CI 48412508915](https://github.com/michels-lab/LouderMe/actions/runs/48412508915) and [MSIX preflight 48412566215](https://github.com/michels-lab/LouderMe/actions/runs/48412566215) completed SUCCESS on `0a3131cceafa38f9ae5eda278138681a660b7f88`. Actual [managed/native job 148691842162](https://github.com/michels-lab/LouderMe/actions/runs/48412566119/job/148691842162) logged PASS for opposite-phase and single-lane contamination, shared endpoint identity/volume/mute/cancellation fence, 100/150/100 gain/dry-repeat adversarial checks, and all 21 EQ format/band combinations (target 0.6309–0.6310, control 0.9986–1.0000, repeat 1.0000). [WDK derivation](https://github.com/michels-lab/LouderMe/actions/runs/48412566095/job/148691842546) SUCCESS, full kit still in progress. [Android build](https://github.com/michels-lab/LouderMe/actions/runs/48412566083/job/148691842213) SUCCESS, installed screenshot job still in progress. Do not merge before both remaining workflows complete. No physical/driver signing or stable release evidence. Master checkpoint 97cb3c60e6af2c7685f5b229232a088100176b24 previously synchronized and [governance CI 48413111177](https://github.com/michels-lab/Michel-Software-Standards/actions/runs/48413111177) SUCCESS. Current checkpoint needs bounded central reconciliation. No active master LouderMe claim; hand off existing #48/#209 branch and preserve pending gates. Windows first; Android feature and distribution standby. Progress unchanged 4/12.

---

## 2026-12-09 — Granada #208 integration and #209 native gain route evidence fence

**33% → 33% (4/12).** [#208](https://github.com/michels-lab/LouderMe/pull/208) merged [609bc1f2](https://github.com/michels-lab/LouderMe/commit/609bc1f271cd66587ac70c53a76a5d218b95b2a3) after all four exact candidate `063c8e817e0493168b071fb49e7eef475fc0076b` workflows SUCCESS: [48382884936](https://github.com/michels-lab/LouderMe/actions/runs/48382884936), [48382884991](https://github.com/michels-lab/LouderMe/actions/runs/48382884991), [48382885173](https://github.com/michels-lab/LouderMe/actions/runs/48382885173), [48382884993](https://github.com/michels-lab/LouderMe/actions/runs/48382884993). Merge comparison: nine documentation/governance/report paths only; no product source drift. Previously executed 21/21 native EQ format/band combinations; no physical test.

New [#209](https://github.com/michels-lab/LouderMe/pull/209) candidate [0a3131cc](https://github.com/michels-lab/LouderMe/commit/0a3131cceafa38f9ae5eda278138681a660b7f88), 1 commit, 7 files, +289/-156. Local independent Python numeric reproduction: 440 Hz 0.025 plus opposing 880 Hz 0.08 stereo, mono coherence 1.0 vs lane coherence 0.298275; peak 0.09814. All-channel RMS and per-lane coherence, shared direct gain/EQ/one-shot route/volume/mute/format fence, cancellable inter-phase pauses and cleanup, 100/150/100 dry-repeat control and unified numeric phase evidence. Authored regressions for stereo and localized surround contamination, route changes, cancellation, invalid metrics and dry repeat. Exact PR workflows at checkpoint: 48412566215 in_progress; 48412566095 in_progress; 48412566119 success; 48412566083 in_progress. Push native workflow 48412508915 success. Local git DNS unavailable; dotnet/pwsh absent; no local C# build or execution claimed. [Candidate audit](https://github.com/michels-lab/LouderMe/blob/0a3131cceafa38f9ae5eda278138681a660b7f88/docs/audits/GRANADA_2026-12-09_NATIVE_GAIN_ROUTE_EVIDENCE_FENCE.md).

Intake 6 non-PR open issues, 1 PR; #208 integrated, #209 open in existing #48 family; no active LouderMe master claim observed, issue-scope reservation recorded. No independent analyst log found in tracked tree; no separate agent dispatched. Stable feed metadata matched 0.1.21 Windows and 0.1.15 Android; six release assets, not rehashed. Windows-first, Android features and distribution held; no device/default/driver/user-data mutation. Sampled fence cannot detect changes entirely between polls; direct loopback is not independent third-party routing or acoustic proof. Reenter #209 exact CI and repair failures before merge, then signed disposable VM/real external-app audio/rollback, target updates and owner acceptance. No new acceptance milestone earned.

---

## 2026-12-09 — #208 exact final native CI evidence

Exact `063c8e817e0493168b071fb49e7eef475fc0076b` native workflow [48382884936](https://github.com/michels-lab/LouderMe/actions/runs/48382884936) completed SUCCESS on Linux and Windows C++ and Windows managed/native bridge. Actual [job 148585405622](https://github.com/michels-lab/LouderMe/actions/runs/48382884936/job/148585405622) re-executed all 21 EQ measurements: target 0.6309–0.6310, control 0.9986–1.0000, dry repeat 1.0000. Logs also confirmed 21 silence adversarial cases, 44 positive-source adversarial cases plus final scope/identity regressions, and 41+ gain adversarial fixtures. WDK [48382884991](https://github.com/michels-lab/LouderMe/actions/runs/48382884991) derivation job SUCCESS after correction of stale 17-case integration assertion; kernel package job still separate. Exact workflow snapshot: 48382885173 in_progress; 48382884991 in_progress; 48382884936 success; 48382884993 in_progress. No merge until all applicable checks complete; no physical tests or distribution. Global acceptance 4/12 (33%).

---

## 2026-12-09 — Granada #208 seven-band direct native EQ and physical proof integrity

**33% → 33% (4/12).** Intake: no open PR/claim; six non-PR issues. #206 and #207 remain integrated. New [#208](https://github.com/michels-lab/LouderMe/pull/208) under canonical #48 reservation, 3 commits, 15 files, +478/-39. Candidate `063c8e817e0493168b071fb49e7eef475fc0076b`. Initial exact native push/PR runs [48381409609](https://github.com/michels-lab/LouderMe/actions/runs/48381409609) and [48381466152](https://github.com/michels-lab/LouderMe/actions/runs/48381466152) completed SUCCESS. Actual [managed/native job 148580314239](https://github.com/michels-lab/LouderMe/actions/runs/48381466152/job/148580314239) executed all seven band centers 60/150/400/1000/2500/6000/12000 Hz in PCM16 mono 44.1 kHz, PCM24 stereo 48 kHz and float32 stereo 96 kHz: 21/21 numeric combinations PASS; target ratios 0.6309–0.6310 for -4 dB, distant control 0.9986–1.0000, dry repeat 1.0000. This is actual digital native DSP + managed PCM adapter evidence, NOT physical audio.

Implementation: opt-in direct selected endpoint five-phase selective EQ comparison, only 100% Boost and single-band cut, frequency-tagged verifier and per-lane/post-DSP quiet peak bounds, exact mix/volume/mute sampled fence, cancellation and owned monitor reap, full natural playback completion before cleanup. Follow-up fixes old independent 440-Hz evidence reader threshold mismatch (min amplitude, peak, RMS/coherence identity, exact source-frame bounds, stderr/unique markers), detects non-440 physical background RMS/peak during negative control, rejects subthreshold/unmatched monitor durations in offline numeric replay without changing receipt schema. Existing archived JSON lacks RMS/peak; those checks apply to live log intake, not independent authentication. No source recording or route/default mutation in this session.

CI convergence: initial d2a8bc13 native workflows passed; follow-up 1a024b69 WDK derivation [48382642373](https://github.com/michels-lab/LouderMe/actions/runs/48382642373) failed because a static Python fixture expected 17 instead of 21 negative cases. Final candidate updates exact count and asserts four new cases; no weakening. Final exact workflows at receipt: 48382885173 in_progress; 48382884936 in_progress; 48382884991 in_progress; 48382884993 in_progress. Earlier CI is not final SHA proof. [Audit](https://github.com/michels-lab/LouderMe/blob/063c8e817e0493168b071fb49e7eef475fc0076b/docs/audits/GRANADA_2026-12-09_NATIVE_SEVEN_BAND_EQ_EVIDENCE.md).

File Steward: exact successful main run 48377822602 on dc1fb530; d976e975 differs only five generated report paths. Parent brand hashes match d92418d1525a47fe6c1a8374a622b9497697cf63. Shared managed block drift remains; live queue held other tasks while exclusive claim active and no parallel-safe scope. No separate analyst execution; no hardware access, driver install, signed VM, Android feature, publication or stable binary mutation. Stable louderme-android-v0.1.15-desktop-v0.1.21 (6 assets, metadata only). Current acceptance blocked until signed VM/physical/external-app EQ/rollback, not by synthetic DSP. Review #208 and no duplicate candidate.

---

## 2026-12-09 — Final #207 integration receipt

[#207](https://github.com/michels-lab/LouderMe/pull/207) merged as [a10be517](https://github.com/michels-lab/LouderMe/commit/a10be517519b625d6aad5093c5ff33ee1a5afbde) after 3/3 exact candidate `2e8f45cd6b14b3886709f3beb810355f7445d342` workflows SUCCESS: [48376439136](https://github.com/michels-lab/LouderMe/actions/runs/48376439136), [48376439345](https://github.com/michels-lab/LouderMe/actions/runs/48376439345), [48376439208](https://github.com/michels-lab/LouderMe/actions/runs/48376439208). Windows desktop build job passed atomic Boost/EQ interrupted-write contract, APO activation/status/isolation contract, real compact-window About/scroll, Setup and Portable build and installed launch; MSIX native diagnostic contract PASS; Android build and installed debug Home/About PASS. Release-only signing/publish jobs skipped intentionally. Merge comparison: 10 documentation/report paths only; no product source drift. No release or physical audio claimed.

**33% → 33% (4/12).** Two source PRs integrated in this Granada; one new P0 functional PR, 2 commits, 5 files, +325/-23, regression tested by hosted Windows. Existing legacy data retained; no device/account mutation. Parent mark canonical; File Steward exact run 48377163038 success on audited 792824fd with five generated-only report paths to observed 323d7db8; later HEAD needs its own bound proof. Shared agent block still differs from live canonical; master queue held other writes during this claim. Master concurrent compare-and-swap rejected two earlier updates; refreshed and synchronized bounded LouderMe row, final merged state to be reconciled again. No independent analyst execution. Stable feed metadata confirmed 0.1.21 Windows and 0.1.15 Android, six assets, no binary rehash. Signed VM and actual hardware remain blocked.

---

## 2026-12-09 — Granada #206 integration and P0 #207 settings revision fence

**33% → 33% (4/12 acceptance milestones).** #206 merged as [fabca561](https://github.com/michels-lab/LouderMe/commit/fabca5618a31104bb6142aba7b28163409764ceb) after all three exact workflows SUCCESS: [48366978981](https://github.com/michels-lab/LouderMe/actions/runs/48366978981), [48366979025](https://github.com/michels-lab/LouderMe/actions/runs/48366979025), [48366978995](https://github.com/michels-lab/LouderMe/actions/runs/48366978995). The merge differs from tested candidate only in ten documentation/progress/governance paths; Windows Setup/Portable, MSIX contract and Android installed regression succeeded. Native driver signature/physical sound still unverified.

New [#207](https://github.com/michels-lab/LouderMe/pull/207), exact candidate [2e8f45cd](https://github.com/michels-lab/LouderMe/commit/2e8f45cd6b14b3886709f3beb810355f7445d342), 2 commits, 5 files, +325/-23. Existing #193/#194 recovery generations, export/import and legacy migration retained. Reproduced source-level lost-update defect: sequential stale writer passes old exclusive file-share gate after newer writer exits. Added exact-byte revision (fallback generations bound when primary invalid), compare under writer lock before mutation, verify published primary and both generations, refresh revision, reject stale preview/export/import and reload controls without stale retries. Avoid route-only save of pending DSP changes; ordinary managed APO apply must match committed values under lock; import neutral check under same gate, reject active imported state, strict bounded APO inspection and new negative regression fixtures. Exact CI: 48376439208 in_progress; 48376439345 in_progress; 48376439136 in_progress. Earlier candidate b744baf6 superseded; not interchangeable. Local dotnet/pwsh unavailable. [Audit](https://github.com/michels-lab/LouderMe/blob/2e8f45cd6b14b3886709f3beb810355f7445d342/docs/audits/GRANADA_2026-12-09_WINDOWS_SETTINGS_REVISION_FENCE.md).

Intake: 6 non-PR open issues, one open PR, no draft/stacked PR, no active LouderMe claim. Converged #206 then claimed canonical P0 #192. New #207 is one independent source PR. Other governance tasks currently waiting in master queue (contract drift remains; File Steward proof bound to earlier SHA; parent mark already canonical); no parallel-safe scope, no duplicate branch. No relevant independent analyst source found in tracked tree. No hardware/device or user data touched. Old binaries/external APO writers cannot be constrained by the cooperating writer lock, no claim of atomic preferences+physical audio. Windows-first, Android feature and distribution standby; stable remains 0.1.21 / 0.1.15; no release. Reenter #207 exact CI, preserve canonical #192 and #48 open.

---

## 2026-12-09 — Granada #205 integration and #206 Windows diagnostic lifecycle

**33% → 33% (4/12).** #205 merged as [40763960](https://github.com/michels-lab/LouderMe/commit/407639607fe6f6785d6942a25f9e2a646adfb42b) after 5/5 exact-head `9ea8e748f1d4522a1d7712994bfc398d8f1c0041` workflows SUCCESS: [48362738182](https://github.com/michels-lab/LouderMe/actions/runs/48362738182), [48362772846](https://github.com/michels-lab/LouderMe/actions/runs/48362772846), [48362772843](https://github.com/michels-lab/LouderMe/actions/runs/48362772843), [48362773150](https://github.com/michels-lab/LouderMe/actions/runs/48362773150), [48362772991](https://github.com/michels-lab/LouderMe/actions/runs/48362772991). Merge tree differs from tested head only by ten documentation/progress/governance paths. WDK kernel build, INF/CAT and complete unsigned isolated VM kit succeeded; Actions artifact IDs 16315166342 and 16314794290 retained, API digest metadata observed (not downloaded/rehashed). Android build and installed Home/About regression completed. No hardware, signature, installation or store approval inferred.

New [#206](https://github.com/michels-lab/LouderMe/pull/206) candidate [12437500](https://github.com/michels-lab/LouderMe/commit/1243750014c1786d32e41cb5e984df065bbe398d), 2 commits, 5 files, +312/-101: consolidate two read-only diagnostics with 8192-character bounded stdout/stderr each, exact case-sensitive JSON field set/known codes, reject forged claims, nonempty stderr and contradictory exit; cancel and await owned process exit on close, prevent stale UI and check cancellation before launch/after readiness; require explicit selection even for sole endpoint. Device-free envelope, size, cancellation and reap policy tests plus actual local Windows cmd child fixture authored in existing store contract; not yet executed on candidate at this snapshot. Static source review only locally; dotnet/pwsh unavailable and git remote DNS blocked. Prior candidate 4ef97442 superseded by close-await completion; earlier checks do not certify new SHA. Exact CI: 48366978981 in_progress; 48366979025 pending; 48366978995 in_progress. [Audit](https://github.com/michels-lab/LouderMe/blob/1243750014c1786d32e41cb5e984df065bbe398d/docs/audits/GRANADA_2026-12-09_WINDOWS_NATIVE_DIAGNOSTIC_LIFECYCLE.md).

Intake: 6 open non-PR issues, 1 open PR, no active LouderMe claim; #205 converged; #206 opened in same canonical #48 family under exclusive reservation. Canonical parent marks already match exact master blob d92418d1525a47fe6c1a8374a622b9497697cf63, no rewrite. Master shared child-agent contract differs from both managed copies; separate ready governance task, not mixed into functional candidate. No independent analyst logs in tracked source tree; no independent reviewer execution claimed. No new release, driver install, physical sound, Android feature, provider, or percentage increase. Windows-first and distribution standby. Close and process start cannot be made atomic; normal close waits, forced disposal is cancellation-only fallback. Reenter #206 exact CI; no duplicate PR.

---

## 2026-12-09 — Granada #204 integration and #205 final evidence binding

**33% → 33% (4/12).** [#204](https://github.com/michels-lab/LouderMe/pull/204) merged as [c6cd5567](https://github.com/michels-lab/LouderMe/commit/c6cd5567b39305281397c7dbf65cbd9bf845d4fd) after 6/6 exact-head workflows SUCCESS on `badb65f6ae9b8d0035793761836917d7b0e33a51`: [48358225832](https://github.com/michels-lab/LouderMe/actions/runs/48358225832), [48358206928](https://github.com/michels-lab/LouderMe/actions/runs/48358206928), [48358225959](https://github.com/michels-lab/LouderMe/actions/runs/48358225959), [48358225846](https://github.com/michels-lab/LouderMe/actions/runs/48358225846), [48358225851](https://github.com/michels-lab/LouderMe/actions/runs/48358225851), [48358225805](https://github.com/michels-lab/LouderMe/actions/runs/48358225805). Native C++/.NET/PowerShell guards, WDK x64/INF/CAT and unsigned VM kit, trust, MSIX preflight and Android regression passed. Compared merged tree with candidate: only eight documentation/progress/governance paths differ. No signed or installed driver, physical audio, EQ or store approval inferred.

New [#205](https://github.com/michels-lab/LouderMe/pull/205), candidate [9ea8e748](https://github.com/michels-lab/LouderMe/commit/9ea8e748f1d4522a1d7712994bfc398d8f1c0041), two commits, seven files, +355/-3: SHA-256 binding of 14 exact redacted records, bounded regular-file reads, digest snapshots bracketing measurement and cleanup, independently expected kit/session, offline numeric/silence/identity/cleanup replay, schema-v2 final PASS only after verification. Positive JSON roundtrip plus 14 new adversarial fixtures authored; static source inspection confirmed allowlist, validator, integration order and fixtures; local PowerShell/.NET unavailable. CI snapshot: 48362772846 queued; 48362772991 queued; 48362772843 success; 48362773150 queued; 48362738182 success. [Candidate audit](https://github.com/michels-lab/LouderMe/blob/9ea8e748f1d4522a1d7712994bfc398d8f1c0041/docs/audits/GRANADA_2026-12-09_NATIVE_DEFAULT_EVIDENCE_BINDING.md). Hash binding is not independent signature/authentication or atomic cross-file locking; no real-device or new release claim. Existing explicit-endpoint route preserved. Android feature branch held; distribution standby. Continue canonical #48, do not duplicate PR.

---

## 2026-12-09 — Granada #204 native CI failure and test harness repair

Prior head b5b306ec4a83ae61af6c65dbb60658032bc82f9b: trust and MSIX workflows SUCCESS, native [48355803785](https://github.com/michels-lab/LouderMe/actions/runs/48355803785) FAILURE in [managed/native job 148488564031](https://github.com/michels-lab/LouderMe/actions/runs/48355803785/job/148488564031), step 17. C++ Windows/Linux DSP, .NET bridge and independent source builds succeeded; device-free default selection, six role-transition negatives, eight final receipt negatives, exact input provenance and same-session default A/B six negative fixtures passed. PositiveSourceCheck legacy 36 adversarial cases passed, then script-scope boolean $rejected overwritten numeric counter; final downgrade negative reached increment and failed. Fix separates default-case flag from counter and asserts final numeric count 37; no production guard weakened. New candidate [badb65f6ae9b8d0035793761836917d7b0e33a51](https://github.com/michels-lab/LouderMe/commit/badb65f6ae9b8d0035793761836917d7b0e33a51), 5 commits, 13 files, +491/-26. WDK/Android old head still running at recheck; old evidence not promoted to new SHA. No merge, release, devices or owner acceptance. Exact new CI pending; 4/12 unchanged.

---

## 2026-12-09 — Granada #204 candidate: OS-default source and reversible routing

**33% → 33% (4/12).** [#204](https://github.com/michels-lab/LouderMe/pull/204), candidate `b5b306ec4a83ae61af6c65dbb60658032bc82f9b`, 4 commits, 13 files, +490/-26. Optional explicit-consent manual disposable-VM mode, real OS Multimedia default lookup with expected virtual endpoint fence, sticky route change detection, Console/Multimedia virtual and Communications unchanged, same tuple bound to 100/150 and silence controls, original three roles restored and checked after owned-device removal; strict final receipt binds session, kit, source, run, role tuples and measured ratio. No automated OS route setter or unattended enablement; stable APO path preserved. No physical/device/signing/release action. Candidate not merged.

Exact [trust workflow](https://github.com/michels-lab/LouderMe/actions/runs/48355803690) SUCCESS; [WDK derive](https://github.com/michels-lab/LouderMe/actions/runs/48355803669/job/148488568579) 61 Python tests PASS, native relay/frame clock PASS. [Full WDK](https://github.com/michels-lab/LouderMe/actions/runs/48355803669), [native DSP](https://github.com/michels-lab/LouderMe/actions/runs/48355803785), [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48355804529), [Android regression](https://github.com/michels-lab/LouderMe/actions/runs/48355803753) incomplete at snapshot. Superseded candidate runs are not current proof. Source audit confirms 16/16 legacy input guards paired with full kit validation and final receipt after cleanup. Local .NET/PowerShell unavailable; git remote DNS blocked. No hardware evidence.

Intake main `10352b8548a3ccaad1c055bb498a5445b4ee2099`: File Steward [48353319953](https://github.com/michels-lab/LouderMe/actions/runs/48353319953) SUCCESS for audited c0496ad3421598292298164235f6171fc3dfd731, master independently REPORT_ONLY_DRIFT_VERIFIED for intake head (five generated files only). Point-in-time proof. Stable Android 0.1.15 / Windows 0.1.21 unified tag, six assets and 3/3 feed URL/digest metadata matched; no fresh binary hash. Eight Sources and master rules reviewed; contrarian, user advocate and architect lenses used by one assistant, no independent live agent. Chose manual reversible route, not automatic policy mutation. #48 issue-scoped reservation; no separate master claim. #192 inspected, no parallel-safe scope declaration, no competing branch. No Android features or release. Full exact CI and physical Windows acceptance remain.

---

## 2026-12-09 — Granada #201 and #203 integration receipt

**33% → 33% (4/12).** Windows first. Eight exact-candidate workflows passed across two integrated PRs; no release, signing or physical acceptance claimed.

- [#201](https://github.com/michels-lab/LouderMe/pull/201) merged `5f5f70cd099551123c1932be4dc50fdcf3787434`, tested candidate `d6d0283835e3ea12bc82af30673233106e5f323a` 5 commits/10 files +421/-37. [WDK run 48342676841](https://github.com/michels-lab/LouderMe/actions/runs/48342676841), job 148441430737, actual x64 SYS, INF/CAT validation, unsigned archive and complete extracted runtime kit: VM_KIT_RUNTIME_PROVENANCE_PASS. Source receipt `28529f9e7d7b44bca4de39e6328200620c8ae1cd` tree exactly candidate; inner ZIP SHA256 `70cf9ab925692e51bae422c4b7170b4730cc271cfe9ae7b14ed9ca6165ab6270`; [artifact 16304638109](https://github.com/michels-lab/LouderMe/actions/runs/48342676841/artifacts/16304638109) metadata verified, not downloaded/rehashed. Other four workflows already recorded green; merge differs from candidate only in ten report/bitácora/documentation files. #48 remains open, unsigned kit is not physical/production proof.
- Post-merge File Steward [48350068401](https://github.com/michels-lab/LouderMe/actions/runs/48350068401) SUCCESS, proof audited `5f5f70cd099551123c1932be4dc50fdcf3787434`, fingerprint agrees with summary, observed child `b068a932ce9bc40dff22f2b8da4fa11392e20654` differs only in five generated audit files. Master ecosystem report independently recorded REPORT_ONLY_DRIFT_VERIFIED for that observed SHA. Six old broken relative links gone; remaining POTENTIAL_UNLOGGED_CHANGES reconciled by this receipt. [Master #87 follow-up](https://github.com/michels-lab/Michel-Software-Standards/issues/87#issuecomment-7558592348). Point-in-time evidence, not current-head guarantee after new source/receipt.
- [Issue #202](https://github.com/michels-lab/LouderMe/issues/202) / [#203](https://github.com/michels-lab/LouderMe/pull/203) merged `f2d055ba40144ed61d14b805cff9d223ce2b570f` from exact candidate `0834a6555e53c537aa9d86c0321b695837a356bb`, 4 commits/8 files +561/-139. Merge tree equals candidate. Shared Home/About update lease; cancel on request/close, stale display/progress/launch fences, audio recovery gate at download and launch, one successful shell launch per app session, strict canonical v1 UTF-8 feed parser. Existing official URL/hash/atomic staging/verified launch preserved; no actual stable update launched in QA. Old manifest identity invalid after refresh; installer success is not install completion. If installer cancelled after successful shell launch, restart app before retry.
- [Windows 48351644709](https://github.com/michels-lab/LouderMe/actions/runs/48351644709) SUCCESS job 148473528443: WINDOWS_UPDATE_SESSION_CONTRACT_PASS, WINDOWS_UPDATE_TWO_SURFACE_UI_CONTRACT_PASS, WINDOWS_UPDATE_MANIFEST_STRICT_CONTRACT_PASS, INSTALLED_AND_PORTABLE_UPDATE_SESSION_CONTRACT_PASS, installed historical profile, startup/visual and uninstall preservation PASS; actual hosted EXE launch. [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48351644614) SUCCESS unsigned full-trust package preflight, not Store acceptance. [Android](https://github.com/michels-lab/LouderMe/actions/runs/48351644792) SUCCESS job 148475505745 actual installed Debug Home/About render, instrumentation -1 and cache/relaunch PASS; signing/release skipped. New updater fixtures used synthetic transport and shell callbacks, not live network installation. No independent AI execution claimed.
- Stable Android 0.1.15 / Windows 0.1.21 unified tag unchanged, six assets; 3/3 binary SHA256 metadata and URLs match feeds, no binary download/re-hash. No Android feature, design redesign, signing policy or distribution reactivation. Physical sign-in, device listening/APO, signed VM with real PCM/default routing/rollback, actual stable target upgrades, store and historical signing archive acceptance remain.

---

## 2026-12-09 — Granada #201 candidate and recovered reservation

- Owner explicitly authorized recovery of the orphaned exclusive File Steward claim. Master [9e50bdaf](https://github.com/michels-lab/Michel-Software-Standards/commit/9e50bdafc91c3ff2cbb049f8fbfa4091dfc1dd63) preserves handoff history; exact coordination and File Steward workflows [48339786570](https://github.com/michels-lab/Michel-Software-Standards/actions/runs/48339786570) and [48339787035](https://github.com/michels-lab/Michel-Software-Standards/actions/runs/48339787035) SUCCESS. Existing exact-current child proof is not thereby accepted; competing-inventory guard unchanged.
- [PR #201](https://github.com/michels-lab/LouderMe/pull/201), candidate `d6d0283835e3ea12bc82af30673233106e5f323a`, 5 commits, 10 files, +421/-37: full independent ZIP SHA-256/source/run pin, exact extracted payload and checkout scripts, revalidation at runtime boundaries, owned PnP removal and consent retained. New kit and trusted Python required. Windows/Linux test matrix [23/23 each](https://github.com/michels-lab/LouderMe/actions/runs/48342677156), [signed-catalog trust](https://github.com/michels-lab/LouderMe/actions/runs/48342676821), [native C++/managed bridge](https://github.com/michels-lab/LouderMe/actions/runs/48342676921), [Android regression](https://github.com/michels-lab/LouderMe/actions/runs/48342676838) SUCCESS. Android emulator actual Home/About and cache/relaunch PASS; release jobs skipped. Inherited Windows case-only alias fixtures failed in earlier candidate 9532e4ee; fixed with actual ambiguous enumeration/ZIP negatives, no production guard weakened. [WDK](https://github.com/michels-lab/LouderMe/actions/runs/48342676841) source derivation and x64 SYS build PASS; still provisioning tools for INF/CAT when checked. No claim of full kit success, merge, real driver installation, native physical audio or release. Source baseline remains #200; candidate recorded separately.
- Six broken relative documentation links corrected to three existing targets; no historical content deleted. Windows first; Android only regression; distribution standby, no version change. Progress 33% (4/12), M11 unverified. No independent agent execution. #48 remains open; signed disposable VM/real external PCM/physical default-route/rollback evidence pending.

---

## 2026-12-09 — Granada #200 integration receipt

- [PR #200](https://github.com/michels-lab/LouderMe/pull/200) integrated as `e171b006c7f5c9576f90774e971d6746b48f1d01` after exact candidate `9c4b1252d4aa2d6964c6ba1eca0bad0fbe60d15f` [Windows](https://github.com/michels-lab/LouderMe/actions/runs/48324084804), [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48324084796), [Android](https://github.com/michels-lab/LouderMe/actions/runs/48324084848) all SUCCESS. Actual hosted installed startup/Setup/Portable upgrade/uninstall, preferences and recovery preservation, APO safety, rendered UI and Android compatibility PASS. Release steps skipped. Physical sign-in/policy, elevated different-user HKCU, historical uninstall logs, real target upgrade, audio/native-route acceptance still pending. No release/version change, Android features, independent agent or owner-device access. Canonical identity 9/9 exact, stable feeds and asset metadata matched; no binary rehash. 33% (4/12), [child progress receipt](https://github.com/michels-lab/LouderMe/blob/782e0d1248ca40e6b450467ad609a5a1af9b41d6/docs/PROJECT_PROGRESS.md), [master synchronization](https://github.com/michels-lab/Michel-Software-Standards/commit/21ae6143c0f83cebe9d313eced38d40f11bb3601). #199 remains open for acceptance, issue scope reservation released, distribution standby.

---

## 2026-12-09 — Granada Windows startup consent candidate (#199)

- Base `7c05308a21c76f97a5df6e7e5726a354bf297c91`; Windows first under live master mandate, distribution standby. Existing File Steward claim excluded. Source defect: nonempty HKCU Run was incorrectly treated as this executable's registration; failed mutation left checkbox state unverified, read errors could interrupt loading saved audio settings. Prior Setup task replay and unconditional uninstall ownership were unsafe for coexistence with Portable. No field incident or physical sign-in claimed.
- Windows normal app distinguishes absent/current/other/unreadable/packaged, verifies mutation readback, explicit transfer only with confirmation and exact preflight snapshot; stale or duplicate sign-in invocation exits quietly. Windows Startup Apps policy remains separate; registry compare/write is optimistic, not atomic across external writers. Store task integration is not changed.
- Setup preserves existing startup registrations using Inno's createvalueifdoesntexist, and only the startup task uses unchecked checkedonce to prevent previous opt-in replay; unrelated task preferences are unchanged. Uninstall removes only exact current-copy command. Historical installers that already recorded unconditional removal, elevated different-user HKCU and physical sign-in remain separate gates.
- Existing installed settings contract adds synthetic negative fixtures for conflicting commands, denial, readback failure and stale consent. Hosted-only historical upgrade script now verifies actual synthetic Run entries across Setup/Portable coexistence, opt-out, explicit opt-in and uninstall, with exact candidate Setup hash. Installed compact UI now verifies the actual other-copy indeterminate state, and a stale sign-in invocation must exit promptly. No owner-device registry access; no physical audio, Android features, Developer Edition, version or release change. Candidate tests not executed at commit time; no PASS claimed.
- Perspective synthesis (single assistant, not separate agents): do not infer Windows sign-in from registry; preserve existing choices instead of auto-repairing; prefer simple explicit transfer and readback over new background service; no elevated or packaged workaround. #199 open until exact CI and remaining physical acceptance. Progress remains 4/12 (33%).

- Exact candidate `fb946badfc6fc06ec9a13e453cb1ae7b1f101379` Windows run [48323505449](https://github.com/michels-lab/LouderMe/actions/runs/48323505449), job 148372238572: compile, startup/settings contract, APO, compact layout, portable publish PASS; package guard FAIL because the expanded installer label removed its expected literal. Restored approved original phrase and retained the explicit existing-entry qualifier; did not weaken the guard. Installer build/runtime not reached on that SHA. New exact-head CI required.

---

## 2026-12-09 — Granada Windows independent bridge continuity candidate (#48)

- Baseline main `10510a601fdaf89891f1de387959ed6f62c19be8`, previous #194 integrated. Windows-first master contract v2026-12-09.3 remains current; Android feature work parked, distribution standby. #48 is tracked in product issues but not assigned a current master action-queue task ID; issue-level scope reservation recorded, no fabricated agent/claim. No independent analyst log located in tracked master/child trees; no separate live agent claimed.
- Root causes in existing bridge: periodic role/format polling can miss A→B→A; stdin EOF leaves an interactive child alive; setter receipt precedes successful PCM admission; render/capture shutdown may be unconfirmed and former GUI released ownership even after denied kill; pre-flush occupancy snapshot is racy with render reads. Source-level reproduction of polling blind spot plus deterministic negative fixtures, not a physical incident.
- Implemented supported NAudio event subscription across all attempts, sticky selected device/default/format fault, no new route without explicit consent; callbacks only set atomic latch. PCM gate suppresses stale output before/after queue reads and closes on stop/fault/EOF. Already handed-off hardware buffers cannot be recalled; polling remains as independent cross-check.
- Real control path now confirms tagged DSP only after successful processing and render-queue admission; repeated IDs rejected. Interactive handshake protocol=2 rejects old kits. Terminal accounting reconciles submitted/suppressed/retained/flushed after acknowledged capture/render stop; observer uses fixed scratch. No raw PCM persisted.
- GUI serializes start/stop, retains exact child until verified exit, bounds write/stop/kill/wait; stale command/epoch cannot kill or update a replacement. Unknown termination blocks new route/controls, close retries, and clean exit requires valid final PCM receipt plus zero exit code. Explicit experimental mode remains separate from stable APO path. Do not interpret queue acceptance as audibility.
- Verification planned through existing native C++/managed device-free contracts and Windows installed/MSIX gates; no success claimed until exact-head results. Physical signed VM, external app PCM and rollback remain #48 open. No new release, version, certificate, device action or new Android feature.

---

## 2026-12-09 — Granada Windows-first portable preferences and historical upgrade candidate

- Current owner priority changed during this campaign: master contract 2026-12-09.3, canonical blob 22bdb4b1aabfc98fe89b213239d7292d74ff7ff2, source master e566be21fcdf2792d24d2f6b413f8917ee90001a. Windows first; preserve already-written Android feature work unmerged at branch `granada/android-durable-recovery-20261209` commit `61ae15505e34b3d83be94d004ecfc51a8fd56a5b`. No further Android feature development or integration until authorized. Windows-only branch owns this candidate. Relevant analyst/Claude logs were not found in the live master or child tracked trees; no independent analyst execution claimed.
- Windows: export selected Boost and seven EQ bands in bounded, checksummed versioned `.lmprefs` to owner-selected location. Atomic non-clobbering file publication, readback, strict foreign/malformed/newer schema rejection, exact selection preview, preserve local endpoint/startup/volume, restore disabled only. Read-only managed APO neutral guard prevents applying over an active or ambiguous managed config. Actual physical audio remains separate.
- Corrected #193 migration gap verified in historical v0.1.19 source 09f50a02c6feff6e8173fe9b4741bef607501333: five-field JSON lacks OutputDeviceId; accept exactly that historical schema, preserve bytes and seed two recovery copies, no arbitrary partial or future schema downgrade. Preserve malformed backup originals; repair only from known valid generations or explicit selection. Initial duplicate generations are same first committed state; distinct later edits rotate history. Same-volume recovery does not protect against deletion of all app data or drive failure; independent export required.
- Existing settings and APO contracts expanded with negative fixtures and real compact UI backup-action reachability. Build and future authorized release both use exact historical v0.1.19 Setup and portable digest pins, hosted runner only, synthetic disabled 275% legacy profile, candidate Setup replacement, exact installed EXE settings/UI contract, retained primary and generations after uninstall. Historical installer includes retired shortcut; it is never invoked and candidate must remove it. No new Developer build or release. CI pending at candidate preparation; no success claimed.
- Progress 4/12 (33%) unchanged until required physical acceptance; #192 remains open. Android 0.1.15 / Windows 0.1.21 stable unchanged; distribution standby. Source-only branch and master claim `louderme-cleanup-recovery`. No physical audio, real owner data, driver, store, startup registry setting or release mutation on owner devices.

---

## 2026-12-09 — Granada durable preferences integrated

**33% → 33% (4/12)**. [PR #193](https://github.com/michels-lab/LouderMe/pull/193) merged `0e3afed220d1ef8fc843321d71e5d0a14d9cd14c`; six exact-head workflows on `0d70c683e3ac2d01741e720463a8843b2d68456f` succeeded: [Windows](https://github.com/michels-lab/LouderMe/actions/runs/48291045849) · [Android Direct](https://github.com/michels-lab/LouderMe/actions/runs/48291046040) · [Play](https://github.com/michels-lab/LouderMe/actions/runs/48291046081) · [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48291046042) · [signing hygiene](https://github.com/michels-lab/LouderMe/actions/runs/48291046422) · [File Steward](https://github.com/michels-lab/LouderMe/actions/runs/48291045844). Windows job 148258289352 confirmed atomic Boost/EQ, two recovery generations, cache isolation, interruption, schema/owner JSON preservation and finite clamping, installed visual gate. Android job 148261011760 confirmed actual APK identity, installed Home/About and instrumentation seed/clean/verify PASS, result -1, ANDROID_PREFERENCES_CACHE_AND_RELAUNCH_PASS. Release jobs skipped. Local 66 assertions across seven exact-blob Kotlin methods PASS with stubs; previous EQ corrupt fixture FAIL reproduced. Exact shell syntax and five mock ADB tests PASS; initial mock positive had wrong argument index corrected in harness only. No local SDK/.NET; platform CI supplies runtime evidence.

Windows local same-volume prior valid snapshots may omit latest preference changes. Android private SharedPreferences survive tested cache-only cleanup, not all-data removal. Recovery effects disabled; actual APO/physical audio separate. Independent export/restore and Android two recovery generations remain open in [#192](https://github.com/michels-lab/LouderMe/issues/192). Master #153 merged, new canonical contract sync separate. No real owner data, release, signer change or device audio claims. Stable Android 0.1.15 / Windows 0.1.21 unchanged, distribution standby. Issue-level scope reservation; no corresponding master task at start and no live agent claimed. File Steward advanced main during receipt preparation; re-read nonoverlapping report delta, preserve it.

---

## 2026-12-09 — Granada P0 durable preferences candidate (#192)

- Windows normal product: bounded strict legacy JSON validation, separate two recovery generations (previous committed states), exact damaged-primary preservation, exclusive writer gate, verified same-directory staging and atomic publication. Unknown/oversized schema is retained, not silently downgraded. Recovery is read-only until a user-initiated save; Boost/EQ disabled on recovered values. UI distinguishes persistence failure from applied audio and will not apply an unsaved effect. Existing APO files are not silently rewritten during recovery; actual signal must be checked.
- Android normal product: private SharedPreferences stores remain independent of cache; strict restoration rejects malformed/truncated/nonfinite/out-of-range EQ gain strings and missing CUSTOM payload. No permission, storage location, boot preference, or signing change. Existing Android allowBackup policy, independent export and actual cache-clear/reinstall acceptance are separate pending tasks.
- Tests added to existing Windows `--check-settings-contract` and Android `EqualizerStorageResilienceTest`: independent fixture, two committed generations, missing/corrupt primary, damaged backups, unknown/duplicate schema, cache isolation, early/late injected write interruption, conflicting writer, invalid EQ payload and valid seven-band roundtrip. These are source fixtures, not executed CI evidence yet.
- Scope: source-only, no physical audio, driver, real owner data, release/version change or distribution reactivation. Global progress remains 4/12 (33%) until a milestone's required evidence exists. Master #153 is a separate candidate; this P0 follows #192 and does not claim master policy integration.

---

## 2026-12-09 — Granada final integration receipt

[#190](https://github.com/michels-lab/LouderMe/pull/190) exact head `0b435fa697843364f7ada9533d151f9998e70c5a` all four workflows completed SUCCESS: [Windows 48283270331](https://github.com/michels-lab/LouderMe/actions/runs/48283270331), [Android Direct 48283270274](https://github.com/michels-lab/LouderMe/actions/runs/48283270274), [Play 48283270265](https://github.com/michels-lab/LouderMe/actions/runs/48283270265), [MSIX 48283270267](https://github.com/michels-lab/LouderMe/actions/runs/48283270267). Windows job 148231217066 actual logs: updater publisher URLs/SHA-256/atomic download PASS; seven current PNG hashes; BRAND_VISUAL_GEOMETRY_PASS and BUILD+INSTALL+LAUNCH PASS. Android actual installed Home/About and build/unit jobs PASS, final signed release/publish jobs skipped. Rechecked current main delta: instruction files, audit/progress and reporting only, zero overlapping product files. Merged `ebb437ad03cd40760e4253e0f39d7a49183f0747` using exact head. No release or real in-place update. M08 remains accepted, 4/12=33%; M10 physical acceptance remains pending. Campaign total three merged PRs (#189, #191, #190), three open canonical issues (#33 owner post-release review, #40 administrative signing archive, #48 physical native route).

---

## 2026-12-09 — Granada: identity acceptance and cross-platform update integrity

- [#189](https://github.com/michels-lab/LouderMe/pull/189) integrated `6f05fa89b973a094a45814ab52548ea7e6b4d9c6` after six exact-head workflows at `58145930e3a81bbe9e89deac16d7139a437cf61a`. Real [Windows CI 48203975462](https://github.com/michels-lab/LouderMe/actions/runs/48203975462) actual logs (01:23:05 UTC): seven current PNG hashes and installed EXE/Portable/Setup provenance verified, BRAND_VISUAL_GEOMETRY_PASS, BUILD+INSTALL+LAUNCH PASS. [Android 48203975593](https://github.com/michels-lab/LouderMe/actions/runs/48203975593) installed emulator Home/About success, final signed release jobs skipped. Play, MSIX, hygiene and steward all SUCCESS. No new stable release.
- [#191](https://github.com/michels-lab/LouderMe/pull/191) integrated `42b5062cb037c33db3afbb76fa64ecbddb7716c1` after exact-head `5702467a630580f120c28109c8640defceacccd1` [Android CI 48282633625](https://github.com/michels-lab/LouderMe/actions/runs/48282633625) PASS. Both managed instruction blocks exactly match canonical master blob `80a32630db7c6756b72ca9a0825ec88c167d457a`, all local prefixes/suffixes preserved. Live integrated main comparison: 9/9 configured canonical product/parent/portrait hashes match, master corrected desktop-about-hierarchy and rendered-brand-gate ordered token checks pass. M08 source/installed automation/governance accepted: 3/12→4/12, rounded 25%→33%. Human visual review after publication and acoustic/physical acceptance remain separate, no pixel review claimed by this chat.
- [#190](https://github.com/michels-lab/LouderMe/pull/190) candidate `0b435fa697843364f7ada9533d151f9998e70c5a` (9 files): Windows exact tag/version/Setup/Portable binding, rejects downgrade/equal, 64 KiB feed and bounded trusted HTTPS redirects, staged digest already existing, new rehash/lock immediately before launch from Home/About, no external installer in MSIX. Android exact stable release/APK/version-name/code, current nonempty equal signer set (no rotation authorized), bounded stream with length/hash, atomic version/hash-addressed staging and synchronous manifest pointer, prior verified cache retained until new pointer commits, only owned cache cleanup, corrupt preference recovery, checked byte stream to PackageInstaller, user confirmation, abandon only own uncommitted session, no duplicate active or automatic retry of verified cache/pending install on Activity recreation. No new permissions, version, signer or publishing. Native PackageInstaller/Windows update on actual hardware pending.
- Independent local Kotlin 1.9/JVM compiled the exact two source blobs VerifiedApkTransfer `df1fdf41c1a7fa3657d27181e7d13471a7306357`, DirectUpdateManifest `efb95ffd97e356b224d69050aec23c8655ec470e` from #190 head; 100 assertions PASS (negative lengths/truncation/hash, cancellation at multiple read boundaries, preserved prior bytes, separate cache identity, signer equality, automatic prompt decision and trusted URL/version). Unused Android JSONObject stub throws; JSON parser/framework/session not exercised locally. First edit script aborted on ambiguous anchors before writes; split by platform. Previous revision `19ea32211a13b679e3ddfca202400b331f362d23` Windows 48282471865, Play 48282471873 and MSIX 48282471692 PASS; Direct superseded/cancelled. Intermediate revision Play 48282980365 PASS. Exact current head: LouderMe Google Play AAB preflight (no publication): success (48283270265); LouderMe Android CI & Direct Release: in_progress (48283270274); LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked): success (48283270267); Build LouderMe Desktop for Windows: success (48283270331). No transfer of old green CI to latest revision.
- Issue #33 stable shipping technical provenance already verified in historical run 44048560498 / 44202331212; current public six asset SHA metadata match source six, no new binary download or re-hash. Historical issue comments explicitly retain post-release owner review; keep open. #40 remains administrative archive retirement, no download/deletion; #48 signed authorized VM and real audio pending. Distribution remains standby. No unrelated repo or live agent execution. Current 4/12; no partial milestone credit.

---

## 2026-12-08 Monterrey / 09 UTC — Granada: Android integration and canonical identity/render convergence

- [#188](https://github.com/michels-lab/LouderMe/pull/188) merged `594eb069fe990886ad44684c25972c67771b8929` after exact head `001d975fd91f497546a4aa0f4ae091f05fc2190c` Direct [48200941409](https://github.com/michels-lab/LouderMe/actions/runs/48200941409) and Play [48200941421](https://github.com/michels-lab/LouderMe/actions/runs/48200941421) SUCCESS, including installed emulator Home/About. No new stable publication or physical phone acceptance.
- [#189](https://github.com/michels-lab/LouderMe/pull/189) candidate `58145930e3a81bbe9e89deac16d7139a437cf61a`: master identity blob comparison 9/9 configured targets match (four repaired parent-brand copies, three product SVG and two portraits unchanged); extra canonical desktop lockup also checked by common ten-file offline guard. No canonical bitmap recompression. About retains real portrait/studio, product-first order and five icon/name contacts; 1024x700 showcase spacing and initial viewport assertions, compact remains scrollable. Actual startup splash bounds/image capture, Home header geometry and seven PNGs bound to installed EXE/portable/Setup provenance; stale capture directory refused. Android/Windows use one canonical byte check and negative fixtures. Studio slogan canonicalized.
- First Android run [48202967060](https://github.com/michels-lab/LouderMe/actions/runs/48202967060) failed because old workflow pinned stale master hashes. Fixed by common guard across Direct/Play and Windows. Prior [48203389551](https://github.com/michels-lab/LouderMe/actions/runs/48203389551) Play and shared identity tests PASS; [48203389582](https://github.com/michels-lab/LouderMe/actions/runs/48203389582) Windows failed on canonical SVG checkout bytes (Git blob itself matches master, LF; CRLF materialization suspected). Added LF checkout attributes and SVG-only CRLF normalization + negative test retaining binary strictness. Exact latest head checks: LouderMe Google Play AAB preflight (no publication): in_progress (48203975699); LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked): in_progress (48203975711); Android Signing Artifact Hygiene: success (48203977866); Build LouderMe Desktop for Windows: in_progress (48203975462); LouderMe Android CI & Direct Release: in_progress (48203975593); File Steward - product domain PR validation: success (48203975574). Do not transfer old CI or declare real viewport proof before current run passes.
- Master [#145](https://github.com/michels-lab/Michel-Software-Standards/pull/145) merged `29eb3ad2e52a41169198841c38b7d757181d10c7` after [48203684476](https://github.com/michels-lab/Michel-Software-Standards/actions/runs/48203684476) governance including cross-app/identity validation passed. LouderMe-only QA configuration now checks actual dark derivative name and ordered installed visual pipeline, not old filename or marker in wrong source. No other project records touched. Source status active; distribution standby; #40 admin legacy signing archive still open, no download/delete; #48 authorized VM/physical route and #33 physical/in-place acceptance remain open. 25% (3/12), no release.

---

## 2026-12-08 Monterrey / 09 UTC — Granada: native kit convergence and Android effect/restore safety

- [#187](https://github.com/michels-lab/LouderMe/pull/187) exact PR head `95a68aa0e60805a7449d119f969906f87bd68c90`: [WDK/host](https://github.com/michels-lab/LouderMe/actions/runs/48197518307), [native DSP](https://github.com/michels-lab/LouderMe/actions/runs/48197518373), [Android](https://github.com/michels-lab/LouderMe/actions/runs/48197518420), [signed-catalog source guard](https://github.com/michels-lab/LouderMe/actions/runs/48197518299) SUCCESS. Merged `462e231701f51c3439316914d1a3b60dad2deadb` after checking no overlapping product changes. Actual WDK logs confirm x64 SYS 250640 bytes, Desktop INF/CAT validation, exact unsigned driver ZIP and complete offline VM kit built/self-verified. Build merge-ref `27fb9cd65fb3b22eaa4f3a91b6e84403ea9b80d0` parents include exact #187 head and base; comparison with integrated merge contains only docs/governance paths. Retained nonexpired Actions VM kit (artifact metadata, not independently downloaded/rehash) expires 2026-12-16 UTC. Unsigned catalog, no install or physical PCM proof. No production signature or Store claim.
- [#188](https://github.com/michels-lab/LouderMe/pull/188) candidate `001d975fd91f497546a4aa0f4ae091f05fc2190c`: preserve chosen Dynamics fallback across level changes, unity before limiter configuration and gain only after protection setter success, explicitly disable limiter below threshold; require control before hardware writes and avoid stale acoustic claims. Process-local Boost/EQ observations distinct from saved intent, broadcast payloads no longer accepted as evidence; invalid persisted writes and boot restore rejected, foreground service startup failure stops/reports ERROR. EQ typed snapshot, complete hardware band plan with unmapped neutral, check ownership/bypass before setting bands, release rather than claim false bypass. Valid 275/300 preserved. No new permission, UI redesign, version or publishing.
- Local independent Kotlin 1.9/JVM harness: verified exact Git blob hashes for 11 production files from head `82b261448fcfe5b0bd5cc84527bf116fd7d3404f` (all unchanged at final candidate), 2,112 assertions passed across all 201 integer gains, invalid restore/limiter rejection, typed stores, live state and band mappings; Android Context interface stub only, no Android hardware/framework test. Exact prior [Direct](https://github.com/michels-lab/LouderMe/actions/runs/48200378054) and [Play](https://github.com/michels-lab/LouderMe/actions/runs/48200378065) CI compiled but one old test out of 55 still expected invalid 999→300/negative→100 boot restore. Replaced contradictory automatic-restore expectations with reject/null, retained valid 275/300 and slider clamp tests; no production logic changed in this last correction. Final exact-head CI: LouderMe Google Play AAB preflight (no publication): queued (48200941421); LouderMe Android CI & Direct Release: in_progress (48200941409). Do not merge before green.
- Read-only branding audit confirms parent mark/lockup hash drift vs current master while desktop canonical lockup blob already exists; do not replace approved visual surface blindly. #40 remains admin-only historical archive access/backup/retirement review, no sensitive archive downloaded or removed. #33 physical/in-place update remains open. Inventory before: 3 issues, 1 implementation PR, 0 drafts/stacked; now 3 issues, #187 merged, #188 active, no release. Progress unchanged 3/12 = 25%; no physical/owner acceptance inferred.

---

## 2026-12-08 Monterrey / 09 UTC — Granada: native route teardown, relay lifetime and lab cleanup

- [PR #186](https://github.com/michels-lab/LouderMe/pull/186) candidate `9e34ac18829bd06f70d6487f7de7ffa874148a74` native [48195896544](https://github.com/michels-lab/LouderMe/actions/runs/48195896544) and Android [48195896717](https://github.com/michels-lab/LouderMe/actions/runs/48195896717) PASS; merged `8a06e5fb912fff0508089a9553b73cb895558ace`. Post-merge native run 48196886342 PASS, Android post-merge run separate. Current main at campaign receipt base `7b755635b9233eb0fd7701e24fcec51e3a74bebf`.
- [PR #187](https://github.com/michels-lab/LouderMe/pull/187) candidate `95a68aa0e60805a7449d119f969906f87bd68c90`: kernel lab relay detaches buffer under PCM copy lock, wipes/free outside lock; invalid nonempty null packets reset old epoch, reinitialize starts silent. Lifecycle caller still owns miniport lifetime/serialization; no physical driver install. Host concurrency fixtures race shutdown and read/write. Windows bridge requires actual capture and observer stop receipts, attempts all owned stops, checks final format/default roles, rejects cancelled proof; terminal routing fence cannot repin after drift. Exact ID selection rejects duplicate endpoint records. Independent frame-aligned PCM scratch and speaker map checks reject malformed conversion before FIR mutation. Lab cleanup only uniquely confirmed own instance, no ambiguous partial removal; bounded fingerprint subprocess and final PASS after cleanup. On partial unconfirmed installation, revert required disposable VM snapshot.
- Preceding candidate `28efe81ad9a77a1d74caf1d4f9c9143fce4f515e` [48197233915](https://github.com/michels-lab/LouderMe/actions/runs/48197233915) 3/3 native jobs PASS (actual logs: disjoint aligned PCM/FIR state, genuine capture stop receipt, route preflight, format matrices); [48197233948](https://github.com/michels-lab/LouderMe/actions/runs/48197233948) derivation + actual host C++ relay/clock tests PASS; WDK build canceled when new head superseded. Latest exact-head status: LouderME Virtual Render Driver Lab CI: pending (48197518307); Michel's Lab native audio DSP CI: queued (48197518373); LouderMe Android CI & Direct Release: queued (48197518420); LouderMe VM signed catalog source and trust boundary CI: success (48197518299). Do not transfer prior CI to new head. No native signing or physical proof, no extra agents launched. No release.
- Current backlog: 3 open issues (#33, #40, #48), one open implementation PR #187, one integrated #186 in this campaign. #40 still requires admin retirement/access/backup review; no credential download or deletion. Historical private Developer signer setup document now marked retired and not actionable; old data/history preserved. README/audit updated without republishing. Progress remains 3/12 = 25%, no completed additional acceptance milestone. Source/central receipt sync below.

---

## Granada continuation — exact native source validation and base convergence

- Revised native code `7d2ed245d293f31624492919e45d60762d589894` [native run 48195508050](https://github.com/michels-lab/LouderMe/actions/runs/48195508050) passed all 3 jobs (Linux C++/ABI, Windows C++/ABI, managed Windows bridge including new safety and race tests). Source branch originally forked before #185; its older Android workflow could still build retired twin variants. No signing/publication; corrected by merging the validated public-only main into #186 at `9e34ac18829bd06f70d6487f7de7ffa874148a74`. Compare confirms no native code files changed by that base convergence, only the integrated product/governance changes. Current exact-head CI: Michel's Lab native audio DSP CI: in_progress (48195896544); LouderMe Android CI & Direct Release: in_progress (48195896717). Do not transfer prior result to the new head; await relevant checks before merge.
- Checked the ten repositories visible in the organization: only LouderMe and distribution matched names/description; no separate private signing runner visible. Absence from connector results does not prove none exists. No keys or vault access. Source/public stable versions unchanged; progress 3/12 = 25%. Master reactivation now integrated and current progress receipt linked in master dashboard. No physical device or production release.

---

## 2026-12-08 Monterrey / 2026-12-09 UTC — Granada: convergence and native PCM bridge

- Master [#130](https://github.com/michels-lab/Michel-Software-Standards/pull/130) merged at `10d145cf5c85f84f1d3b84e8396c8ddefdd1ed1d`, 5/5 exact-head workflows. Four duplicate master links removed from FoamLens primary evidence only; all were already retained in governance_evidence and no other project's milestone, owner or percentage changed. Live registry source active, distribution standby.
- LouderMe [#185](https://github.com/michels-lab/LouderMe/pull/185) merged at `29200c499fdf2553c7f4b9e1b829f957799d8e9a`; candidate `7b5dcd40c837baab9d9eca517ef85f9df52d596e` all six CI workflows passed, including real installed Windows and Android emulator Home/About, ordinary public Play/Direct builds and store preflights (not publication). Initial Kotlin compile failure fixed in previous candidate. Historical developer data/code retained; source now only Play/Direct. Old released binaries remain unchanged. No owner device test or private signer execution.
- Native [#186](https://github.com/michels-lab/LouderMe/pull/186) candidate `7d2ed245d293f31624492919e45d60762d589894`: additive C ABI checked sample count/channel identity and overflow validation, finite controls, SafeHandle teardown, bounded five-ms EQ retarget coalescing, exact zero-gain bypass, unpadded render payload counts under queue clear/write races. First exact-head CI [48195197240](https://github.com/michels-lab/LouderMe/actions/runs/48195197240): Windows MSVC fixture capture error, Linux flat PCM regression; managed Windows interop passed. Fixed both and retained stronger negative/bitwise tests. Revised [48195508050](https://github.com/michels-lab/LouderMe/actions/runs/48195508050) Linux C++ PASS; Windows/managed + Android workflow pending at this commit. No native driver signed/installed or physical audio proof.
- #40 exact legacy artifact retained, administrative retirement still open; no download, deletion, secrets, or signing. #33 stable exact shipping metadata and provenance verified in previous campaign; physical/in-place acceptance pending. 25% (3/12) → 25% (3/12); no partial milestone inflation. See [local progress](docs/PROJECT_PROGRESS.md). Master baseline synced; continuation central receipt to reconcile. No version bump or release.
  
---

## 2026-12-08 — Granada reactivation: retire independent editions and fail-closed audio recovery

- Owner explicitly reactivated source development and requested extensive Granada. The master admission PR [#130](https://github.com/michels-lab/Michel-Software-Standards/pull/130) is not yet integrated; its governance tests passed but an unrelated FoamLens progress record failed. No dispatch, publication, production signing, device installation or autonomous Granada Engine run.
- Base `732c890e53c17ade9198850d24f0db35a450b3a7`; candidate implementation `b42f3bc1f5d16438f2c46aef1eb2534bbdcb2d9b`. Android now builds only Play/Direct, retains historical developer code/data and disables the private signing template. Windows rejects retired entry flags before UI or settings/audio access; installer no longer creates the obsolete shortcut and removes only that exact shortcut on update. Normal installed/rendered UI, APO, updater, signature and shipping-provenance gates retained. Actual external private signer repository state not inspected.
- Android malformed SharedPreferences recovery now uses one typed snapshot, defaults invalid/missing active gain to 100% OFF, derives dB from accepted percent, retains valid 275/300% and prevents corrupt status from automatic boot/service restore. Windows malformed gain recovery likewise fails closed rather than clamping enabled invalid values to 300%; tests preserve legitimate 275/300. Windows output list now excludes duplicate/offline enumeration entries, retains missing selected ID as unavailable, and tests mixed available/unavailable duplicate IDs.
- Validation: source transformations and review performed; new regression fixtures added, not yet executed on candidate at this log commit. No physical sound, signing, Store admission or final release claimed. No version bump. Prior release provenance remains below.
- Baseline proposed: **3/12 = 25%** (previous unmeasured), [local progress](docs/PROJECT_PROGRESS.md); no milestone increment for pending candidate work. **MASTER_SYNC_BLOCKED** pending central admission/coordination and unrelated progress gate. Next: exact candidate PR Android/Windows CI, no merge while required gates fail; then reconcile #33, security #40 and authorized #48 laboratory path.

---

## 2026-11-17 — Release estable Windows Desktop v0.1.21 publicado y unificado

- **Solicitud explícita del propietario:** publicar el selector oscuro de audio probado en código. [PR fuente #183](https://github.com/michels-lab/LouderMe/pull/183) fusionada en commit `636cabe68b4840ff88836decb3fa01fedf5f8075`; versión Windows/Assembly/File `0.1.21`, notas `desktop/releases/v0.1.21.md`. Android Direct permanece **0.1.15, versionCode 16**, sin nueva compilación ni APK alterada.
- **Release Windows verificado:** [`desktop-v0.1.21`](https://github.com/michels-lab/LouderMe/releases/tag/desktop-v0.1.21) estable, no borrador ni RC. Workflow de [release #44202331212](https://github.com/michels-lab/LouderMe/actions/runs/44202331212) **SUCCESS** con compilación .NET 10, contratos APO, Smoke real de Setup instalado, capturas Home/About/EQ, proveniencia, desinstalador y dos EXE+sha256. Setup SHA-256 `636010b73b8a3fbcd89978ed8a3162b20e8b3307a6965dcf6459ce6c889d5789`; Portable `dfec5625c71e77b32f936be6a2445113950f67440d0f30854167fd711df6ee3a`.
- **Canal oficial conjunto:** [PR distribución #18](https://github.com/michels-lab/LouderME-Releases/pull/18) fusionada; [publisher #44202720915](https://github.com/michels-lab/LouderME-Releases/actions/runs/44202720915) **SUCCESS**; [release unificado](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.15-desktop-v0.1.21) con seis assets de hashes verificados y feeds `louderme/latest.json` Android 0.1.15 y `louderme-desktop/latest.json` Windows 0.1.21. Source tags validados por separado (Android `56d9340b`, Desktop `636cabe6`) para reutilizar la APK ya firmada sin modificarla.
- **Qué cambia:** selector custom oscuro, modo predeterminado separado del listado, etiquetas DEFAULT/MANUAL/OFFLINE, iconos bocinas/Bluetooth/USB/HDMI/audífonos, volumen/mute ligado al endpoint seguro y Boost/EQ persistentes incluso si un dispositivo manual se desconecta durante arranque. Función 100–300% Equalizer APO sigue como antes, sin controlador virtual nativo ni publicación Microsoft Store.
- **Pendiente real:** instalación de Windows v0.1.21 por propietario y evaluación visual del menú abierto, tamaño/DPI, hotplug y control volumen/mute al alternar dispositivos; CI de WinForms no sustituye esta aceptación personal.

---

## 2026-11-17 — Granada: selector Windows oscuro y modo predeterminado independiente (#182)

- **Motivación física/visual:** el propietario confirmó que LouderMe Desktop 0.1.20 funciona, pero el selector de bocinas se mostraba como `ComboBox DropDownList` **blanco** dentro de un panel oscuro y repetía el nombre de la salida en dos filas. Se mantiene el motor/volumen funcionando; este bloque se concentra en interfaz y consistencia.
- **Rediseño en WinForms:** nueva superficie `DarkOutputPicker` completamente pintada con la paleta oficial (Surface2/Line/Cyan), esquinas suaves, nombre del dispositivo con elipsis, estado explícito (DEFAULT/MANUAL/OFFLINE), icono simple de bocina/audífono/Bluetooth/HDMI/USB y menú emergente con renderer oscuro. Mouse, teclado (Enter/Space/↓), tooltip/accesibilidad y menú sin elementos de "seguir el predeterminado" mezclados con dispositivos reales.
- **Separación clara del modo:** checkbox `Follow Windows default output` independiente del menú. El menú muestra únicamente salidas físicas activas; seleccionarlas pone automáticamente modo manual. Si se desactiva seguir Windows, el sistema prefiere el último ID manual disponible, luego la salida actual visible y luego una activa. Si no existe salida segura, permanece en predeterminado sin inventar dispositivos.
- **Jerarquía y densidad:** nombre de salida en una única tarjeta oscura; etiqueta **MEDIA VOLUME** al lado del porcentaje y slider debajo; se elimina el texto largo de cuatro renglones sobre cambio de salida y se sustituye por nota corta más tooltip. Estado de bocina desconectada aparece en la misma tarjeta y deshabilita slider/mute.
- **Integridad de la lógica anterior:** la validación exacta de ID en `AudioDeviceController.TrySetVolumeForOutput/TrySetMuteForOutput` se conserva; no se cambia el dispositivo predeterminado de Windows, no se conecta Equalizer APO, no se redirige una orden a otro dispositivo tras hotplug. Guardado atómico y revocación de drag/resultado de prueba física al cambiar. **Corrección adicional:** dispositivo manual desconectado al abrir ya no impide restaurar el Boost 300% y EQ guardados.
- **Regresiones:** `PlaybackOutputSelectionPolicy` verifica dejar modo default con dispositivo anterior desconectado, duplicados de ID, ausencia total de outputs; `OutputDeviceVisualPolicy` verifica categorías. Los contratos existentes de ID, APO, preferencias y Build/Layout/Visual Windows siguen como gates. No afirmar inspección humana ni validación física sin evidencia del workflow.
- **Estado:** cambios en código. **No se ha creado otra versión instalable ni release**; el último estable público sigue siendo Android Direct 0.1.15 + Windows Desktop 0.1.20, aceptado visual/funcionalmente por el usuario salvo observación estética del selector.

---

## 2026-11-17 — Publicación estable solicitada: Android Direct 0.1.15 + Windows 0.1.20

- **Objetivo:** publicar una versión nueva instalable de ambas plataformas para que el propietario valide el comportamiento en hardware real, sin RC ni Developer Editions nuevas.
- **Versiones fuente:** `app/build.gradle.kts` ahora `versionName=0.1.15`, `versionCode=16` (actualización sobre Android Direct 0.1.14 con su certificado permanente); `desktop/.../LouderMeDesktop.csproj` ahora versión y assemblies 0.1.20 (actualización de Windows 0.1.19).
- **Cambios incluidos:** corrección de persistencia del Boost Android 275/300% al reiniciar (#180); selector Windows de salida exacta para volumen/mute y hotplug seguro (#179); último valor Boost Windows confirmado por teclado, ratón, foco y cierre (#180). No hay driver virtual firmado en las builds tradicionales.
- **Disparadores existentes:** Android Direct firmado mediante flujo `android-ci-release.yml` en push a `main`; Windows Setup/Portable desde `release-louderme-desktop.yml` por `desktop/releases/v0.1.20.md`. Ambas rutas incluyen compilar, pruebas, checksum e instalación/capturas; **el release debe considerarse realizado solo cuando los tags y seis assets existen**. Para publicación unificada, actualizar `LouderME-Releases/louderme/unified-source-request.json` **solo después** de las dos releases fuente, respetando source SHA de cada una y el chequeo de seis hashes.
- **Pendiente postpublicación:** comprobar uso físico Android 300% después de reinicio y Windows volumen por endpoint + Equalizer APO; no afirmar certificación acústica sin ese ensayo. Google Play y Microsoft Store siguen independientes.

---

## 2026-11-15/16 — Granada: Android 300% sobrevive reinicio + Windows slider Boost confiable

- **Fallo funcional Android corregido:** la aplicación permite 100–300%, pero `AudioBoostStateStore.read` todavía truncaba el nivel guardado a 250%, y `BootResumePolicy.percentToRestore` también truncaba 275–300% al reactivar Boost tras un reinicio del teléfono. Esto afectaba un nivel elegido explícitamente por el usuario y la coherencia entre el porcentaje y los dB en la pantalla. **Ahora ambos caminos preservan hasta 300%.**
- **Política única y persistencia:** nuevo `BoostLevelPolicy` define 100–300% para lectura/escritura de SharedPreferences, arranque voluntario al boot, controles de servicio, Activity, presets de notificación y motor de compatibilidad `SessionZeroAudioEngine`. `AudioBoostStateStore.read` deriva dB del porcentaje recuperado (evita reportar 250% junto con ganancia de 300%) y `write` guarda percent+dB normalizados. **No** inicia Boost en el boot sin la preferencia explícita habilitada; no implica que otras apps hayan sido audiblemente amplificadas en el dispositivo.
- **Regresiones Android:** `BoostLevelPolicyTest` cubre niveles 100,125,150,175,200,225,250,275,300, límites aberrantes y dB, además de reactivación opt-in 275/300%; `BootResumePolicyTest` actualiza el límite real 300% y conserva OFF/ERROR/UNSUPPORTED sin autoarranque.
- **Interacción Windows mejorada:** el slider de Boost (100–300%) ahora programa un commit corto después de un cambio de valor y **no requiere** exclusivamente `MouseUp/KeyUp`. El último nivel se aplica al soltar el thumb, terminar con teclado, cambiar de foco o cerrar la ventana; el timer no escribe el archivo APO mientras el usuario mantiene una captura de ratón. Accesos rápidos/checkboxes siguen aplicando de inmediato y cancelan el commit diferido para evitar escrituras duplicadas.
- **Pruebas Windows:** `BoostCommitPolicy.RunSelfTests` se incluye en `--check-apo-contract`, verificando ausencia de escritura durante drag y commit del último valor al finalizar/cerrar. Pruebas Android y Windows deben aprobar en CI antes de integrar.
- **No confundir código con distribución:** no hay nueva APK pública, instalador Windows, certificación de audio físico ni Microsoft Store/Play Store. Estables: Android Direct v0.1.14, Windows Desktop v0.1.19; sin RC ni nuevas Developer Editions. Issue #48 continúa abierto por prueba driver virtual/firma y acústica real.

---

## 2026-11-15 — Granada: selector explícito de salida Windows para volumen/mute

- **Funcionalidad de escritorio real:** nueva lista en la tarjeta **DEVICE VOLUME** con `Follow Windows default output` y salidas render activas (bocinas, Bluetooth, USB, HDMI). El usuario puede controlar volumen/mute 0–100 % de un endpoint específico sin cambiar el dispositivo predeterminado de Windows, sin instalar drivers ni modificar el archivo de Equalizer APO. Boost global 100–300 % y siete bandas no cambian de backend.
- **Sin cambio silencioso en desconexión:** el ID elegido se valida contra los endpoints de salida activos antes de leer/escribir. Si el endpoint se desconecta, se conserva el selector en estado **unavailable**, se deshabilita volumen/mute y NO se selecciona automáticamente otro dispositivo. Si el mismo ID reaparece, recupera los controles; el usuario puede optar por volver al predeterminado. Un drag anterior y el test de escucha quedan invalidados si cambia el dispositivo controlado.
- **Preferencia local y UI:** `OutputDeviceId` se guarda atómicamente en el JSON local (conservando compatibilidad con perfiles previos), validando longitud máxima y no exponiendo el ID en el texto de estado. Lista actualizada mediante sincronización de dispositivos, sin repintarse mientras el desplegable está abierto. El selector se deshabilita mientras se ejecuta el diagnóstico auditivo de -18 dB. Captura Home/ventanas compactas incluye el control.
- **Pruebas:** `--check-apo-contract` incluye casos de salida predeterminada, selección por ID, desconexión, regreso del mismo dispositivo y IDs ambiguos; `--check-settings-contract` prueba persistencia, recuperación ante escritura interrumpida y sanitización. Windows Desktop CI compila WinForms y comprueba instalador y arranque visual. **No se afirma prueba de hardware físico ni nueva versión publicada.**
- **Límites:** cambia el destino del volumen/mute de Windows **únicamente**. No implica que Equalizer APO esté conectado a ese dispositivo; el test de escucha sigue siendo específico de la salida. Microsoft Store y el motor nativo continúan bloqueados por #48 y su validación física/firma. Sin RC ni Developer Editions nuevas.

---

## 2026-11-15/16 — Granada #48: receipt real de aplicación Boost/EQ en callback Windows

- **Defecto funcional:** en la interfaz de laboratorio Windows, `WriteLineAsync/FlushAsync` terminaba y se anunciaba Boost/EQ como correcto aunque el proceso sólo hubiera recibido texto; una captura virtual silenciosa, un callback que no avanzara o un puente muerto podían dejar el DSP intacto mientras el selector parecía actualizado.
- **Protocolo nuevo con ID:** el cliente envía `control <ID> boost/eq/reset`; el lector del puente valida el ID y responde `NATIVE_CONTROL_QUEUED` o `NATIVE_CONTROL_REJECTED`. El ID viaja en el comando inmutable de `DspControlMailbox`. Sólo el callback WASAPI que **realmente ejecuta `ConfigureBoost/ConfigureEqualizer`** publica `LastAppliedRequestId`. Un hilo ajeno al callback informa `NATIVE_CONTROL_APPLIED id=<ID>`, sin I/O ni logs dentro del callback.
- **Fin de falsos positivos:** el cliente acepta únicamente `APPLIED` del ID exacto, proceso y época de sesión actuales. `QUEUED` nunca confirma éxito; rechazo, muerte del proceso o más de 5 segundos sin callback **detienen la ruta** en vez de mostrar como aplicado el volumen anterior. Operaciones serializadas y Stop sigue disponible; se mantienen comandos de laboratorio antiguos sin recibos falsos.
- **Interfaz:** los textos ahora diferencian `callback applied` de volumen audible; un error cancela la sesión y exige reiniciar a 100%. No modifica la amplificación física ni la selección del endpoint. El mayor Boost continúa requiriendo consentimiento.
- **Pruebas de contrato:** el puente `--check-controls` cubre recibos auténticos versus comandos sobrescritos, 0 para legacy, IDs y comandos malformados; Windows `--check-store-contract` comprueba parseo estricto de `QUEUED/APPLIED/REJECTED`, rangos y comandos peligrosos. CI y compilación reales se verifican en PR antes de integrar.
- **Alcance:** source-only para #48. No equivale a prueba acústica, certificación de kernel, aprobación Store ni release. Las versiones estables Android Direct `0.1.14` y Windows `0.1.19` no cambian. Nada de RC ni Developer Edition.

---

## 2026-11-15 — Granada: live native Windows PCM transport + DSP command counters (source only, #48)

- **Functional GUI addition:** the Windows native-route lab window now shows **live counters from the real bridge**, rather than replacing every button message with the generic `bridge running` status. Display includes captured PCM frames (which may be silence), queued render frames, consumed render frames, dropped source frames, queue overflows/resets, underfilled render reads, and published/applied/superseded DSP control commands.
- **Visible audio-quality warnings:** dropped PCM, queue overflow or reset trigger a separate warning; no capture frames displays `Waiting for virtual capture`. Underfilled render reads are labeled as possibly normal during silence, and PCM transport is explicitly **not proof of audible output**, third-party support or an approved/signed driver. Status controls remain independent of the live counters.
- **Safe state and lifecycle:** a strict bounded parser accepts only complete, nonnegative, decimal counter snapshots from the bridge stdout, not arbitrary logs or malformed numbers. A monotonically increasing process-session epoch prevents stale queued UI telemetry from leaking into a new route after Stop/restart; no audio PCM, endpoint IDs, private stream data or new network/reporting service are recorded.
- **Testing:** desktop `--check-store-contract` now exercises valid/silent/lossy transport examples, missing/duplicate/malformed/oversized counters and safe presentation. CI Windows Desktop and Store MSIX preflight are required for integration. This change does not modify the C++ DSP calculation, physical sound levels, the existing stable APO-based EXE or Android.
- **Remaining:** #48 requires an installed signed virtual driver, controlled physical-device signal A/B with a separate app, production driver signing and Store admission. No RC, no new stable release and no Developer Edition work.

---

## 2026-11-15 — Operación Granada: Windows native-route UX/controls (pre-release, #48)

- **Real functional fix:** the native lab GUI previously enabled Start only during device enumeration; selecting the virtual source and physical output afterwards did not recalculate button state, leaving Start disabled on computers with multiple devices. Both endpoint selectors now recompute controls immediately, and Refresh retains only the exact selected endpoint IDs, never silently choosing a replacement after hot-plug.
- **Read-only route diagnosis:** `Check selected route` runs the existing native metadata preflight on exactly the user's source/output without changing Windows defaults, installing a driver or starting playback; clearly reports the result. Start/Stop/diagnostic/control buttons are guarded against overlapping async operations.
- **Atomic DSP escape hatch:** new `reset` command resets Boost to 100%, disables EQ and zeros all seven bands in **one** immutable mailbox publication to the capture callback. The GUI exposes `Reset Boost + EQ (100%)` and synchronizes its displayed values only after accepting the command. When higher Boost is declined or writing fails, it restores the last accepted selection rather than silently changing the DSP to a different level.
- **Regression contracts:** Desktop `--check-store-contract` now covers device identity persistence, disappeared endpoints, ambiguous duplicates and 0/1/many device selections. Native bridge `--check-controls` covers reset command, nonreset variants and invalid-command rejection.
- **Distribution unchanged:** this is source functionality pending CI/merge; no VM installation, signed kernel driver, third-party acoustic proof, MS Store release, Play Store release, new stable binaries or RC. #48 still requires isolated VM hardware/signed-catalog and measured real audio. Developer Edition is not a development priority.

---

## 2026-11-13 — Granada #48: kit de VM integrado (WDK virtual driver + .NET WASAPI + DSP C++ + segunda app)

- **Problema funcional resuelto en la cadena de pruebas:** los únicos artefactos anteriores eran el **controlador virtual WDK sin firma** y, por separado, una interfaz/bridge de audio; la VM no recibía un paquete coincidente y completo con el **mismo código fuente** del kernel, el DSP y la **aplicación independiente**. El flujo WDK ahora, después de validar realmente `StampInf/InfVerif/Inf2Cat`, compila **el C++ DSP de LouderMe**, publica `LouderMeAudioBridge.dll` y `LouderMeIndependentTone.dll` con dependencias .NET 10, ejecuta sus verificaciones PCM/ABI/controles y copia los scripts completos de instalación/medición/rollback.
- **Nuevo resultado de GitHub Actions:** `LouderMe-Windows-VM-TEST-LAB.zip` junto con `.zip.sha256` (en artefacto **privado de Actions de 7 días**, nunca en GitHub Releases). Incluye `driver/` con el ZIP WDK **aún sin firma**, `bridge/` con motor de audio real, `source/` con la aplicación externa generadora de PCM y `lab/` con los procedimientos VM-only.
- **`build_vm_testkit.py`** genera un manifiesto con commit exacto, ID de ejecución y SHA-256 de cada archivo, verifica ZIP interno WDK + checksum externo y rechaza manipulación del DSP, piezas ausentes, alias de mayúsculas, rutas peligrosas, enlaces simbólicos y banderas engañosas de controlador firmado, audio físico verificado o publicación Store. [CI propio](https://github.com/michels-lab/LouderMe/actions/workflows/native-vm-testkit-ci.yml) prueba estos contratos sin instalar dispositivos.
- **La VM necesita todavía:** certificado LAB confiable preconfigurado, snapshot realmente restaurable, Windows SDK SignTool/WDK Devcon y una salida de audio física accesible. El operador debe firmar el catálogo **localmente**, verificarlo con `SignedLabCatalogGuard.ps1`, iniciar la prueba `run_disposable_lab.ps1` con consentimiento explícito y exigir evidencia de una segunda aplicación → render virtual → DSP C++ → salida física y rollback. El kit **no instala, firma ni prueba audio físico en CI**.
- **Estados de producto:** #48 abierto, el EXE estable sigue APO como compatibilidad, desarrollo futuro Windows Store solo con motor propio. No publicar una RC ni un release hasta completar el driver de producción y la ruta sonora física.

---

## 2026-11-12 — Granada #48: VM-local test catalog signing with original WDK provenance

A real WDK-validated **unsigned** driver ZIP is available from [Actions #43342673254](https://github.com/michels-lab/LouderMe/actions/runs/43342673254). The driver will **never** install on an ordinary PC or be offered as a Store binary directly.

**New functional capability:** `prepare_signed_vm_lab.ps1` takes the original WDK Actions ZIP **and its separate SHA256 sidecar**, a pre-existing **CurrentUser\\My Code Signing certificate** whose subject is explicitly marked `LouderMe LAB`, a real Windows SDK `SignTool.exe`, and an entirely new empty output location **inside a disposable VM**. It verifies original provenance and all per-file digests, extracts precisely three WDK files, signs only the copy of the original catalog with the **already-authorized** local LAB key and verifies trust and catalog membership before returning success. No key generation/import, automatic trust-root installation, Windows boot-signing configuration, endpoint selection, driver installation or physical sound playback occurs. If any step fails, staged output is discarded. **A snapshot and VM certificate provisioning must already exist; these cannot be proved or created by GitHub.**

The signed driver installation test (`run_disposable_lab.ps1`) and its manual, self-hosted **isolated VM only** workflow now require the original unsigned ZIP, matching `.zip.sha256`, expected signer certificate thumbprint and SDK SignTool. Before **any** Devcon install, and again **immediately before** the privileged operation, the runner verifies the exact GitHub WDK source manifest, unchanged `INF` and `SYS` digests, locally trusted signature of the **catalog** and Microsoft's documented `SignTool verify /pa`, `/pa /c CAT INF` and `/pa /c CAT SYS` checks. This closes the gap where `Get-AuthenticodeSignature CAT = Valid` alone did not prove that the approved WDK kernel files were actually covered by the catalog. Microsoft reference: https://learn.microsoft.com/en-us/windows-hardware/drivers/install/verifying-the-signature-of-a-test-signed-catalog-file .

**Example use only after provisioning a trusted test certificate and safe VM snapshot** (no personal laptop, no private keys in GitHub Actions):

```powershell
pwsh -NoProfile -File native/virtual-driver/prepare_signed_vm_lab.ps1 -UnsignedLabZip 'C:\VM-LAB\LouderMe-VirtualRender-LAB-UNSIGNED.zip' -UnsignedLabSha256 'C:\VM-LAB\LouderMe-VirtualRender-LAB-UNSIGNED.zip.sha256' -SignToolExe 'C:\WindowsSDK\bin\x64\signtool.exe' -SigningThumbprint '40_HEX_CHARS_OF_VM_LAB_TEST_CERT' -OutputDir 'C:\VM-LAB\signed-catalog-driver' -LabConsent I_ACCEPT_DISPOSABLE_WINDOWS_VM_DRIVER_TEST
```

After successful local catalog test signing, only the already protected, consented manual workflow may install and remove the lab driver in the VM, using the ZIP, SHA sidecar and same thumbprint. `native-vm-catalog-trust-ci.yml` executes syntax + adversarial verification without driver installation or code signing.

**Limits:** this is **test-catalog signing only**, not a Microsoft-signed production kernel driver. A valid VM catalog does **not** establish audio from a separate app or the physical output. The kernel audio route #48 remains open until separately signed, installed and exercised on actual Windows VM/hardware. The working Windows EXE 0.1.19 retains its APO backend as legacy; future Windows Store will use the independently proved engine. No RC, no release.

---

## 2026-11-12 — Confirmación final Granada: INF/CAT/SYS reales en artefacto Actions

- **Producto PR [#172 fusionada](https://github.com/michels-lab/LouderMe/pull/172)**, merge `315ea9cb9059ee953d1f91775b977d5cc83eab72`. Verificación exhaustiva aprobada en [WDK CI #43342673254](https://github.com/michels-lab/LouderMe/actions/runs/43342673254): derivación de la fuente fijada, compilación real `.sys`, `StampInf`, `InfVerif /h`, `Inf2Cat`, comprobación de catálogo **no firmado**, creación y verificación del ZIP con SHA-256, y carga de artefacto **7 días**.
- **Artefacto verificado de GitHub Actions:** `LouderMe-UNSIGNED-VirtualDriver-LAB-c885a988eca74a6503034e65e61e313258506255-43342673254` (artifact ID `13999644741`, aprox. 89 KB comprimido). Se descarga desde el run, **no** está en la página de releases. Contiene `LouderMe-VirtualRender-LAB-UNSIGNED.zip` y su `.zip.sha256`; el ZIP incluye INF/CAT/SYS reales, licencia MS-PL, bitácora de procedencia, checksums y aviso **DO-NOT-INSTALL**.
- **Error real corregido:** Microsoft `Inf2Cat` escribe `loudermevirtualrenderlab.cat` en minúsculas. La derivación admite únicamente ese nombre o la capitalización canónica y rechaza colisiones, archivos inesperados y dobles alias; nuevas pruebas con fixture de Windows pasaron.
- **Siguiente evidencia pendiente:** firma local de prueba dentro de una VM desechable con snapshot (sin modificar seguridad de la PC principal), instalación/rollback real del dispositivo virtual, y comprobación externa de audio → render virtual → DSP C++ → salida física. Firmar un MSIX de Microsoft Store **no firma automáticamente** el controlador de kernel. **Issue #48 sigue abierto; no se hizo release, Store submission ni RC.**

---

## 2026-11-12 — Granada: WDK validated virtual-driver LAB artifact for disposable VM

- **Functional blocker addressed:** existing [Windows WDK driver lab CI #43329002049](https://github.com/michels-lab/LouderMe/actions/runs/43329002049) had already compiled `TabletAudioSample.sys` and passed real Desktop `StampInf`, `InfVerif /h` and `Inf2Cat`, but left the resulting files only inside the ephemeral GitHub runner. It was impossible to carry forward the exact built package as a verifiable lab handoff.
- Added **`native/virtual-driver/package_wdk_lab.py`**, a packaging and verification tool (never executes, signs or installs a driver). Accepts exactly **`LouderMeVirtualRenderLab.inf`, `LouderMeVirtualRenderLab.cat` and `TabletAudioSample.sys`** from the actual WDK job; rejects additional/missing/symlinked inputs, wrong SysVAD identity, demo remnants, missing MS-PL license, unpinned upstream commit, altered manifest, wrong KMDF, non-PE SYS and forged production/physical audio claims.
- The output **`LouderMe-VirtualRender-LAB-UNSIGNED.zip`** contains exactly those three WDK files, original derivation metadata, Microsoft MS-PL license, a **source/runner/build provenance JSON**, individual SHA-256 sums and an emphatic **DO-NOT-INSTALL** notice; paired `.zip.sha256` also generated. Archive verifier rejects duplicate/unexpected entries, corrupted bytes, tampered digests and success-claim forgeries.
- The WDK workflow now performs a **catalog signing-state gate** on the real `Inf2Cat` output, invokes ZIP builder and verifier *only after successful full WDK INF/CAT qualification*, checks the ZIP's SHA-256 and retains an artifact in Actions for **7 days**. No production release asset, private key, certificate, driver installation, Windows test mode, default-device switch or store submission.
- Cross-platform no-driver unit tests exercise clean/invalid package sets, checksum tampering, ZIP duplicates, unsupported identities and claims. The artifact **still needs a separately trusted lab-signed catalog, disposable snapshot-backed VM and an independently confirmed physical output** before `run_disposable_lab.ps1` can perform its consented PnP/audio tests. **Do not install this unsigned lab package on a user's PC**. Issue [#48](https://github.com/michels-lab/LouderMe/issues/48) remains OPEN.
- Distinction: the present public **Windows Desktop 0.1.19** still uses APO for supported global effects, only as legacy compatibility. Future Microsoft Store path is independent of APO; no new stable release or RC was made here.

### Reproducing unsigned driver LAB handoff

Run [Virtual Render Driver Lab CI](https://github.com/michels-lab/LouderMe/actions/workflows/native-virtual-device-ci.yml) on the connected development branch (or after integration). The **driver_build** job must finish with actual `package_validated=true`. In its artifacts, select `LouderMe-UNSIGNED-VirtualDriver-LAB-<commit>-<run>`. It contains a ZIP plus `.zip.sha256`, each named as an **unsigned catalog**. Verify the ZIP and per-file hashes before any local VM signing process; never pretend an unsigned Inf2Cat catalog is a trusted driver.

Unzip or test only in an authorized isolated VM after obtaining local lab driver-signing/trust under that VM's security policy; source code for the VM runner requires a **pre-signed trusted catalog** and refuses a non-VM or an existing unowned LouderMe root device. Do not disable Secure Boot or modify boot signing policies automatically. Local test-signing **is not a substitute** for Microsoft's production driver signing and Store certification.

---

## 2026-11-12 — Granada: ruta experimental Windows con sesión GUI nativa y Boost/EQ en vivo

- **Desarrollo funcional:** nueva clase `NativeRouteSession` para enumerar endpoints de reproducción, imponer selección exacta LouderMe Virtual → físico, ejecutar preflight `--diagnose-route`, lanzar `LouderMeAudioBridge.exe` con motor C++ (comienza al **100%**) y enviar controles reales `boost`/`eq` al callback PCM mediante stdin. Incluye drenaje de streams, espera del sentinel de WASAPI y parada con `stop`/timeout/fallback sobre el hijo **propio**. No toca la salida default ni instala driver.
- **Interfaz:** panel WinForms `NativeRouteLabForm` en MSIX, con lista virtual/física, inicio y parada explícitos, 9 niveles de Boost 100–300 con segunda autorización si supera 150%, siete bandas de EQ y diagnóstico de transporte PCM sin llamarlo audio/acústica verificada. Bloquea inicio si no hay dispositivo virtual; el producto MSIX principal continúa sin habilitar efectos que no haya confirmado.
- **Puente experimental:** `NATIVE_PCM_ROUTE_STARTED` después de iniciar el render/capture WASAPI y `stop` en stdin para salir por limpieza normal. Pruebas del contrato del parser en `--check-controls` y checks de selección en `--check-store-contract`.
- **Límite:** hasta disponer de un **driver virtual firmado e instalado** y pruebas en una Windows real con otra aplicación ruteada, se trata de funcionalidad de laboratorio para uso supervisado, **no un lanzamiento Microsoft Store**. Android/Play y releases GitHub permanecen intactos. No RC.
- **Registro técnico:** [guía y fronteras de Store nativo](docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md).

---

## 2026-11-12 — Continuación Granada: diagnóstico puente nativo real dentro de MSIX

- Nueva superficie Windows Store: **Check native engine (read-only)** ejecuta el puente `LouderMeAudioBridge.exe --diagnose-route` empaquetado, con validación de respuesta JSON, timeout de 8 segundos y protección contra presentar `STATIC_PREFLIGHT_READY` como reproducción audible. El puente no instala drivers ni modifica predeterminados.
- La GUI empaquetada **oculta las acciones Equalizer APO**, no realiza recuperación ni escrituras de configuración APO y bloquea controles Boost/EQ hasta integrar la propia ruta virtual → DSP → físico. El producto GitHub v0.1.19 mantiene su funcionamiento previo sin cambios de versión.
- CI MSIX ahora construye el puente NAudio self-contained y la **biblioteca C++ real** `louderme_audio_c.dll`, exige ambos archivos reales en el paquete, ejecuta regresiones C++ PCM/ABI + `--check-native` y `--check-pipeline` con el ejecutable distribuible, y comprueba empaquetado MakeAppx. **Sigue sin driver independiente firmado ni prueba de audio de otras apps**. [Estrategia y frontera](docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md).
- Estado de publicación: **ninguna Store autorizada**, ningún driver kernel simulado, ningún release nuevo. Revisión PR + CI aún por verificar antes de integrar este bloque.

---

## 2026-11-12 — Preparación técnica Google Play + Microsoft Store, SIN nueva dependencia APO

- **Dirección del propietario:** **no** avanzar la futura ruta de audio Windows a través de Equalizer APO. El producto Desktop público v0.1.19 conserva APO únicamente como backend anterior de compatibilidad mientras se integra la ruta **nativa propia** del [issue #48](https://github.com/michels-lab/LouderMe/issues/48), relacionada con [#46](https://github.com/michels-lab/LouderMe/issues/46). No afirmar que nuestro driver virtual esté firmado, integrado ni instalado.
- **Google Play:** nueva ejecución exclusiva de preflight `.github/workflows/play-store-aab-preflight.yml`; produce `bundlePlayRelease`, unit tests y verificación de paquete/manifest/base DEX, `targetSdk 36`, identidades `com.michelslab.louderme` y permiso `REQUEST_INSTALL_PACKAGES` aislado en Direct. Firmado **opcional** con los secretos `LOUDERME_PLAY_UPLOAD_*`; sin firma/clave confiable el AAB no se anuncia como publicable. Usuario **aún sin Play Console**.
- **Microsoft Store:** propietario **ya tiene Partner Center**. Nuevo preflight `.github/workflows/ms-store-msix-preflight.yml` para crear un **MSIX GUI** con recursos oficiales, `runFullTrust`, manifiesto y comprobación de checksum payload. No se crea certificado ni se sube a la tienda. Cuando faltan Identity/Name y Identity/Publisher reales se usa marcador **Preflight** no subible, sin fingir identidad final.
- **Aislamiento:** `StorePackageContext` reconoce empaquetado MSIX y evita que la aplicación lance instaladores EXE externos o se registre con la clave de arranque antigua desde Store. Versión GitHub EXE/Direct sigue intacta. No se continuará probando o desarrollando APO en la ruta Store, aunque el código heredado del producto estable todavía lo use.
- **Bloqueo honesto de Store Windows:** **no enviar como amplificador global** un paquete cuya GUI se empaqueta sin el motor Windows nativo funcional; hace falta prueba en equipo real de audio de segunda app → ruta propia → DSP → salida física, y resolver firma/distribución del driver kernel. Microsoft Store firma paquetes MSIX, **no firma automáticamente drivers kernel**; la ruta Windows Hardware Developer exige EV y aprobación según Microsoft.
- **Estado:** código y pipelines **en preparación/validación**, no se crean releases nuevos ni se modifican los dos feeds estables por esta labor. Guías: [tiendas, motor propio y fronteras](docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) y [Play readiness](docs/PLAY_STORE_READINESS.md). Sin RC ni suposiciones de certificación.

---

## 2026-11-12 — ACEPTACIÓN DEL PROPIETARIO: LouderMe 300% funciona en la versión estable publicada

- **Confirmación directa:** tras la distribución Android Direct **v0.1.14** y Windows Desktop **v0.1.19**, el propietario comunicó que **ya comprobó que todo funciona**. Se registra como **aceptación funcional del usuario** de las versiones públicas y del objetivo de Boost hasta **300%**, sin incidencias nuevas reportadas en esta revisión.
- **Producto y publicación:** [bundle estable unificado](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.14-desktop-v0.1.19); [Android release](https://github.com/michels-lab/LouderMe/actions/runs/43315685300), [Windows release](https://github.com/michels-lab/LouderMe/actions/runs/43315685361) y [publisher unificado](https://github.com/michels-lab/LouderME-Releases/actions/runs/43326490451) finalizaron correctamente; firmas/instalaciones/6 assets y feeds de actualizaciones verificados en los pipelines.
- **Distinción de evidencia:** la prueba manual afirmada por el propietario no incluye datos crudos, medición acústica SPL, A/B cuantitativa, marca/modelo ni prueba de cada aplicación externa. Por tanto se puede afirmar **«el propietario confirmó que LouderMe funciona»**, pero NO «se midió volumen acústico 3×» ni «el driver Windows nativo independiente funciona». El 300% sigue representando +9.54 dB de amplitud digital solicitada.
- **Estado de entregable:** ampliación al 300% **entregada, publicada y aceptada por el propietario**; no se requiere otro release por este cambio. Se conservan separados los pendientes de ruta física/driver Windows #48, publicación en Google Play y comprobaciones específicas de firma de Windows.
- **Registro detallado:** [acta de aceptación funcional](docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md). Las entradas históricas con «pendiente de probar» reflejan su momento de redacción y no invalidan este estado posterior. Sin RC ni nueva compilación.

---

## 2026-11-12 — FINAL verified stable release: LouderMe Android Direct 0.1.14 / Windows Desktop 0.1.19 (Boost 300%)

- **Source shipped:** PR [#165](https://github.com/michels-lab/LouderMe/pull/165) provides end-to-end 300% UI, service, runtime, DSP/ABI and tests. PR [#166](https://github.com/michels-lab/LouderMe/pull/166) advances Android Direct to `0.1.14`/`versionCode 15` and Windows to `0.1.19`, adding an actual on-disk Equalizer APO `Preamp: +9.54 dB` integration regression, versioned notes and Windows stable-release guard. Main release source SHA `09f50a02c6feff6e8173fe9b4741bef607501333`.
- **Source release CI success:** Android Direct run [43315685300](https://github.com/michels-lab/LouderMe/actions/runs/43315685300) passed all seven jobs including stable signer, final signed APK installed + Home/About, Developer installed, package metadata, and final source tag `v0.1.14`. Windows run [43315685361](https://github.com/michels-lab/LouderMe/actions/runs/43315685361) passed .NET/WinForms, APO/preferences/Developer, canonical branding, Setup/Portable and installed launch/uninstall; tag `desktop-v0.1.19`. Both tags resolve to the same source SHA.
- **Unified release success:** distribution PR [#14](https://github.com/michels-lab/LouderME-Releases/pull/14) merged in commit `f1bc8ec6e66860054083268aa486bcbbe4966a32`. [Unified pipeline 43326490451](https://github.com/michels-lab/LouderME-Releases/actions/runs/43326490451) succeeded, released [Android v0.1.14 + Windows v0.1.19](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.14-desktop-v0.1.19) with six immutable assets, checked source tags and SHA-256 sidecars, and updated `louderme/latest.json` and `louderme-desktop/latest.json`. Asset hashes: APK `dd61f42d9c528a5294b12e0aeb46ca23a78f52960ae11ae87595afb00202470e`, Windows Setup `fe58241970223b82feb71e4ebc65a320cf9d67bf9b87b982027282647a6da00f`, Portable `f8e750bc9ed9b661b89cf7b9ed29371ad436679f4fb2d2c679c139defbcc837e`.
- **Boundaries remain explicit:** 300% means target +9.54 dB digital amplitude gain, not a claim of perceptually threefold volume, third-party Android sound capture, or physically verified gain. The Windows release uses installed Equalizer APO and does not ship the unsigned experimental Windows driver. Real device audio A/B, native independent Windows physical route [#48](https://github.com/michels-lab/LouderMe/issues/48), Google Play and verified Authenticode signature remain open. No RC, beta, or cross-product publication.

---

## 2026-11-12 — Operación Granada: preparación estable 300% en Android 0.1.14 y Windows 0.1.19

- Alcance funcional: PR #165 integrado añadió botones 275/300%, slider Android 1%-paso y Windows hasta 300%, almacenamiento/lectura, engine session-0 y C++/C ABI/managed bridge, sin alterar el tope experimental de prueba física 150%.
- Evidencia ya confirmada: validación Android (tres jobs: variantes/unit tests, instalación Home/About en emulador, Developer instalado) y Windows (instalador/setup/portable) y DSP nativo (Ubuntu/Windows/interop) en PR #165. Son pruebas automatizadas, NO A/B acústico real.
- Nueva comprobación end-to-end Windows: prueba del archivo APO aislado a 300%, exige `Preamp: +9.54 dB` y coincidencia de preferencias; release gate estable rechaza volver a slider/persistencia/onda de 250%.
- Preparación de versiones no publicadas: Android v0.1.14/versionCode 15, Desktop v0.1.19, notas específicas por plataforma. Los workflows requieren compilación, signing permanente, instalación/capturas del APK firmado, checksums, instalación real Windows y procedencia antes de crear tags.
- Publicación **NO afirmada** en este apunte: solo podrá considerarse realizada con tags de origen válidas, seis assets verificables y feeds del repo `LouderME-Releases` actualizados por el publisher. Prohibido fingir firma, modificar manualmente manifest o afirmar Boost de terceros/driver Windows por prueba CI.
- Límites abiertos: audio real Samsung/teléfono y PC+APO; driver nativo y ruta física #48/#74; distribución Google Play y firma Authenticode no verificadas. Sin RC/beta.

---

## 2026-11-10 — FINAL stable release published: Android Direct 0.1.13 / Desktop 0.1.18

- **Owner explicitly approved:** `op granada y dale release`. PR [#164](https://github.com/michels-lab/LouderMe/pull/164) merged at source SHA `01702015f1242775a474dfd9c7544207d4ccc23b` after exact-head desktop Windows installer/portable smoke tests, Android variants/unit tests/emulated Home/About, installed Developer audit and signer hygiene.
- **Source publication:** [Android stable v0.1.13](https://github.com/michels-lab/LouderMe/releases/tag/v0.1.13), run [42875824043](https://github.com/michels-lab/LouderMe/actions/runs/42875824043), signed with pinned permanent certificate, installed final signed APK and verified candidate screenshots; [Desktop stable v0.1.18](https://github.com/michels-lab/LouderMe/releases/tag/desktop-v0.1.18), run [42875824138](https://github.com/michels-lab/LouderMe/actions/runs/42875824138), Setup/Portable + installation/visual smoke. **Both tags resolve to the same source SHA and both are normal non-prerelease releases.**
- **Unified public delivery:** [LouderMe Android 0.1.13 + Windows 0.1.18](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.13-desktop-v0.1.18), publisher [run 42878001844](https://github.com/michels-lab/LouderME-Releases/actions/runs/42878001844) **success**. Six assets present and official updater feeds verified against actual GitHub asset digests. APK SHA256 `d918398e49aace02c71d221ec27b8dad4b23bba1d8992e2cd8a1163821925cee`, Setup `d634ff32d4f6c8ce67d766046579acf51e66b7e66b5efbc8d866a0f90bd9edb4`, Portable `c4f8fbc3caf071f15d30a84b1ebbe608973126fae22d6851c1cdd46f12efa3d8`.
- **Regression fixed during preparation:** removed stale Android public v13 Developer flavor fallback, replaced hardcoded v0.1.12/v13 test assertions with dynamic public metadata and a negative regression; amended over-broad check that incorrectly rejected the *valid* Developer-only code 10001. Failed intermediate CI was not bypassed; latest exact-head PR and main release workflows passed.
- **Explicit postrelease gates still OPEN:** Android S26 Ultra real-world acoustic A/B and Google Play distribution, Windows physical APO attachment/sound measurement and standalone signed native virtual driver + independent-app physical route [#48](https://github.com/michels-lab/LouderMe/issues/48). Driver laboratory source was not packaged. Do not claim authenticated Windows publisher code signing or real acoustic gains from runner-only QA. No RC, no cross-product release.

---

## 2026-11-10 — Operación Granada: preparación de release estable Android 0.1.13 + Desktop 0.1.18

- **Autorización:** el propietario solicitó `op granada y dale release`; esto permite intentar la versión final, **no** obviar los gates de firma, instalación, renderizado real o audio físico.
- **Identidad:** origen Android v0.1.12 (versionCode 13) y Desktop v0.1.17; nuevos números de versión únicos Direct v0.1.13 (versionCode 14) y Desktop v0.1.18. Los feeds oficiales `LouderME-Releases/louderme/latest.json` y `louderme-desktop/latest.json` aún apuntan al último stable público anterior y no se alteran sin binarios y comprobación de firmas.
- **Corrección funcional de publicación:** el workflow Android afirmaba `versionCode='13'` al verificar la separación de la versión Developer, aunque Gradle pudiera avanzar a v0.1.13; esto hace fallar una release legítima nueva. El workflow ahora lee `steps.version.outputs.version_code` y usa el valor para verificar el APK Direct. La prueba `tools/test_louderme_android_version_contract.py` reproduce y rechaza el literal anterior y la ausencia del binding dinámico.
- **Cambios acumulados por publicar:** #159 recuperación de cambios de ruta Android; #161 volumen/Mute Windows ligado a salida actual, #162 guardado fluido del ecualizador, About/branding y errores corregidos. #160/163 son código del laboratorio nativo Windows y **NO se anuncian como controlador físico distribuido**.
- **Hallazgo CI y causa raíz:** la ejecución intermedia `42873054760` falló en `test_android_developer_signed_contract.py`: la prueba seguía exigiendo `versionName = 0.1.12` y `versionCode = 13` literales. El flavor Developer también tenía `developerVersionCodeOverride ?: 13`, con riesgo de instalar una versión incorrecta tras avanzar el público. Se eliminó el fallback fijo y el test ahora extrae la versión real de Gradle y rechaza el literal histórico. No se debilitó el gate ni se trata un CI intermedio fallido como éxito.
- **Segundo hallazgo CI y causa raíz:** en el commit `90dea8c`, Android compiló correctamente v0.1.13, pero la prueba recién introducida `test_louderme_android_version_contract.py` rechazó el **código Developer 10001**, porque buscaba cualquier `versionCode='n'` del YAML. Se corrigió el detector para rechazar solamente un `versionCode` literal junto a la **identidad exacta del paquete público** `com.michelslab.louderme`, sin tocar ni falsificar la prueba Developer 10001. Se exige nueva CI exact-SHA antes de integrar.
- **Gates:** tests Gradle por flavor, Developer instalado con persistencia, Home/About emulados, APK Direct final con firmante inmutable y SHA-256; Desktop .NET/WinForms APO+layout, Setup/Portable instalados y verificados, pruebas exact-source y checksums. Las tags de origen son `v0.1.13` y `desktop-v0.1.18`, no deben existir antes del pipeline. Luego el repositorio de distribución verifica ambos orígenes y publica/actualiza feeds.
- **Estado al preparar esta rama:** solo versión y notas subidas. **Release no publicado; CI de PR, firmado final, físico Android S26 Ultra A/B y físico Windows/driver #48 aún no confirmados.** El driver SysVAD experimental está excluido, y tampoco se certifica Boost global audible en PC ni canal Play de producción. Sin RC/beta; si algún gate obligatorio falla, bloquear publicación hasta arreglar causa raíz, no inventar evidencia.

---

## 2026-11-09 — Operación Granada: speaker-position PCM de Windows por canales reales (PR #156)

- **Defecto funcional:** el laboratorio multicanal comprobaba que hubiera tono 440 Hz en todos los canales 5.1/7.1, pero no distinguía si Windows intercambiaba canales (p. ej. front-left/back-right) o copiaba la misma señal a todas las bocinas. La igualdad de amplitud no prueba identidad espacial.
- **Código:** la app independiente incorpora modo *speaker-map* con señales distintivas 440+53·i Hz para cada speaker. El puente virtual WASAPI decodifica a float32 en scratch preasignado y comprueba la frecuencia correspondiente a cada posición y ausencia de frecuencias ajenas (crosstalk), con máximo 30% respecto a la correcta; rechaza canales perdidos y cambios de posición. No abre salida física ni aplica DSP en ese modo.
- **Laboratorio de VM:** después del 440 Hz de fuente externa, el runner de VM ejecuta por separado la fuente y el monitor del mapa de posiciones para 2/6/8 canales. Registra evidencia numérica en la bitácora inmutable, conserva los controles de silencio *antes y después* y exige prueba de mapa antes de aceptar ganancia 100/150 cuando hay más de un canal. Mono solo requiere su prueba causal 440 Hz.
- **Pruebas:** señal independiente PCM16/24/24en32/float32 para 2, 5.1 back, 5.1 side y 7.1; vector de WASAPI fragmentado, canales ausentes/intercambiados, todos a 440, contaminación, ausencia de fuente, fraude de marcadores y cotas. Compilación nativa Windows/Ubuntu, scripts PowerShell, WDK y Android se revisan en CI. **No se afirma sonido físico ni firma/distribución:** #48 requiere controlador instalado en VM autorizada y loopback real. Sin RC ni release.

---

## 2026-11-09 — Granada: Boost 100/150 no compara canales ni tasas diferentes (candidato)

- **Corrección funcional de prueba:** antes la aceptación de Boost Windows podía comparar el nivel al 100% con fuente estéreo y al 150% con fuente 5.1/7.1. La diferencia de downmix podía parecer ganancia de DSP. El gate ahora exige idénticos canales y cantidad de tramas en ambos pases. Si se exige prueba virtual previa, los dos pases deben coincidir también con los canales/tramas registrados por la fuente virtual.
- **Regresiones PowerShell** sin hardware: 2ch→6ch, cambio 48→44.1 kHz, canales 3/4/5/7, muestras virtuales falsas o ausentes, discrepancia virtual-física y casos positivos con 6 y 8 canales. Conserva controles de silencio, SHA-256 de ejecutables y endpoints, frames realmente consumidos y razón de ganancia 1.30–1.70. Documento: docs/audits/GRANADA_2026-11-09_SOURCE_FORMAT_AB_GAIN.md. Sin RC/release; #48 requiere pruebas en VM con bocinas.

---

## 2026-11-09 — Granada: completar prueba de fuente independiente 5.1/7.1 y detectar canales perdidos (candidato)

- **Fallo funcional corregido:** el laboratorio de Windows seguía rechazando una señal de una app separada con 6 u 8 canales, aunque ya se habían integrado generador, downmix y driver. Ahora acepta *solo* 1/2/6/8, verifica dos segundos de PCM, un único marcador real, cero errores del proceso y registra número de canales/tramas de la fuente en evidencia inmutable.
- **Fallo de comprobación de audio:** antes una media de ocho canales podía aprobar 440Hz incluso si faltaba una bocina; ahora se calculan proyecciones 440Hz por canal, preasignadas y verificadas en la ruta real del capturador virtual. Se rechazan canales perdidos en 5.1 trasero/lateral/7.1 y máscaras ambiguas sin cambiar la monitorización de salida física. Pruebas PowerShell y C# de señales PCM16/24/24en32/float32 y falsos marcadores. Gates CI Windows nativo y Android antes de merge; **no** son ensayos con driver firmado instalado ni bocinas. Auditoría docs/audits/GRANADA_2026-11-09_VIRTUAL_SURROUND_SOURCE_PROOF.md; #48 sigue abierto, sin release.

---

## 2026-11-09 — Granada: sesión WASAPI invalida formatos PCM renegociados (candidato)

- **Ruta funcional Windows:** si Windows Sound/USB/HDMI/Bluetooth cambia el formato de un endpoint sin desactivarlo, el puente no debe seguir transformando PCM con el formato viejo. Captura una identidad de muestra rate/bitdepth/validbits/mask/subtype por fuente y salida, y verifica en la hebra de gestión cada segundo; cualquier cambio libera WASAPI y devuelve interrupción recuperable (75), no altera salida default.
- **Pruebas** por CI de rate, stereo/mono, 5.1 back/side/7.1, PCM24-in-32 e IEEE float. No se afirma que sonido físico pasó; WDK #151 y firma/VM #48 siguen pendientes. Sin release. Auditoría: docs/audits/GRANADA_2026-11-09_LIVE_WASAPI_FORMAT_EPOCH.md.

---

## 2026-11-08 — Granada: formatos 5.1/7.1 anunciados realmente al render SysVAD (candidato)

- El `speakerwavtable.h` de Microsoft fijado en el proyecto **solo ofrecía 2ch/16-bit**; aunque el relé transportara 8ch, Windows nunca habría negociado la fuente 5.1/7.1. `prepare_sysvad.py` ahora anuncia formatos WAVEFORMATEXTENSIBLE de 6/8ch, 44.1/48/96k, PCM16/24/24in32/float32, máscaras front/back/side exactas en host y engine; mantiene default stereo/indices y descarta formatos ilegales.
- Pruebas de derivación: parche exacto contra código original, 72 formatos, invariantes de tabla y rechazo de drift upstream. Sin driver instalado ni autorización de Windows, y WDK INF/CAT bloqueado por instalación SDK en CI. Auditar: docs/audits/GRANADA_2026-11-08_WAVERT_SURROUND_FRAMES.md. Sin release.

---

## 2026-11-08 — Granada: kernel SysVAD LAB 5.1/7.1 sin tramas cortadas (candidato)

- **Bloqueo del driver:** el FIFO de captura WaveRT admitía solo mono/estéreo y 65520 bytes, tamaño NO divisible por tramas 7.1 de 32 bits. Nuevo FIFO de 65376 bytes (múltiplo de 288) y transporte explícito 5.1 trasero/lateral + 7.1, con máscara integrada en identidad del stream para nunca cruzar canales ante cambio de formato.
- **Ejecución real en pruebas:** encabezado kernel host con 5.1/7.1, PCM16/24/float32, circularidad con sobreescritura, expulsión de formatos ambiguos, silencio sin fuente y clock 44.1k a 192k en tramas de hasta 32 bytes. Mantiene pruebas concurrentes y DRM. Auditoría: docs/audits/GRANADA_2026-11-08_WAVERT_SURROUND_FRAMES.md. Driver sigue sin instalar/firmar; falta verificar si pin SysVAD anuncia multicanal en VM (#48). Sin release.

---

## 2026-11-08 — Granada: fuente Windows independiente 5.1/7.1 (candidato)

- **Prueba funcional ampliada:** el proceso separado de Windows ahora puede enviar PCM de 6/8 canales con máscaras 5.1 y 7.1 a endpoint virtual; el puente acepta ese audio real para su prueba con DSP nativo y bocinas estéreo, en vez de bloquearlo por la cantidad de canales.
- **CI:** casos de PCM16/24/24en32/float32 en 44.1/48/96 kHz, exactitud de bytes por canal y rechazo de máscaras ambiguas; script de evidencia virtual reconoce 6/8 sin cambiar controles sin fuente. El driver instalado y firma real aún son #48. Auditoría: docs/audits/GRANADA_2026-11-08_INDEPENDENT_SURROUND_PROOF.md. Sin release.

---
## 2026-11-08 — Granada: ruta Windows 5.1/7.1→estéreo real (candidato)

- **Funcionalidad:** antes la ruta virtual→física rechazaba 6/8 canales cuando las bocinas o audífonos eran estéreo. Nuevo downmix de máscaras oficiales 5.1 traseras/laterales y 7.1, speaker-aware, preserva izquierda/derecha, mezcla central y envolventes a -3 dB, excluye LFE y normaliza para evitar clipping por suma. Se aplica después del DSP nativo y antes de WASAPI físico, con coeficientes preasignados sin alocación por callback.
- **Pruebas:** vectores por canal, silencio LFE, canales laterales/traseros, rechazo de máscaras ambiguas, amplitud saturada, interop 6/8→2 con fragmentos 96→48, preflight. Gate Windows CI exact SHA; evidencia física y firma del driver #48 siguen pendientes. Auditoría: docs/audits/GRANADA_2026-11-08_SURROUND_DOWNMIX.md. Sin RC ni release.

---

## 2026-11-08 — Granada: invalidar prueba audible al cambiar salida Windows (candidato)

- **Fallo funcional:** el resultado 'Yes' del test de -18 dB seguía mostrado después de cambiar de bocinas a Bluetooth/HDMI, aunque nunca se había probado ese endpoint. Ahora un cambio o desconexión de salida invalida la respuesta y avisa que se debe revisar Equalizer APO Configurator.
- **Implementación:** el test guarda identidad de salida + revisión antes de empezar y revalida ambas después de la respuesta; también detecta A→B→A visto por la UI. Mejor manejo del dispositivo anterior si falla la búsqueda del nuevo.
- **CI:** casos deterministas del contrato en --check-apo-contract, existente en build y release Windows. Auditoría: docs/audits/GRANADA_2026-11-08_OUTPUT_CHANGE_EVIDENCE.md. CI exact-head pendiente; no release ni prueba física #48.

---
## 2026-11-08 — Granada: preferencias Windows Boost/EQ resistentes a cortes (candidato)

- **Problema:** File.WriteAllText truncaba directamente desktop-settings.json, y un cierre durante guardado podía perder ajustes de siete bandas y Boost. Se implementa stage .tmp, flush, rename atómico, normalización finita, preservación del archivo anterior ante error y lectura no destructiva del archivo legado corrupto.
- **Pruebas reales:** --check-settings-contract con disco temporal, interrupción inyectada entre flush y rename, validación byte a byte de preferencias anteriores y separación estable/Developer. Gate en CI build+release y prueba de paridad. Auditoría: docs/audits/GRANADA_2026-11-08_ATOMIC_AUDIO_PREFERENCES.md. Pendientes CI de SHA exacto y prueba física #48; sin release.

---

## 2026-11-05 — Granada: PCM24 válido en contenedor Windows de 32 bits (candidato)

- **Corrección funcional:** Windows permite 24 bits significativos a la izquierda de un contenedor de 32. El puente y la app fuente los rechazaban o los confundían con float32, pese a que el kernel LAB ya los transportaba. Conversión nativa sin alocaciones por callback, padding inferior verificado, mismo subtipo y máscara de canales; fuente independiente, monitor virtual, tono físico y preflight se alinean.
- **Pruebas añadidas:** rail negativo/positivo, PCM24/32 ↔ packed PCM24, padding inválido, no aceptar PCM32 entero o float32 parcial, 44.1/48/96 kHz y 1/2/8 canales virtuales. Requiere CI exact-head de Windows + Android y prueba física en VM aparte; #48 permanece abierto. Auditoría: docs/audits/GRANADA_2026-11-05_PCM24_IN_32_WINDOWS.md. **No release**.

---

## 2026-11-05 — Granada: actualizador Windows atómico (candidato)

- **Bug funcional:** descargar directamente sobre LouderMe-Setup-vX.exe podía corromper un instalador anterior si la conexión se cortaba o el hash fallaba.
- **Cambio:** staging .part, tope 256 MiB, Content-Length y SHA-256, cancelación y reemplazo final solo después de verificar. Pruebas herméticas del actualizador real preservan instalador bueno frente a SHA falso, truncamiento, tamaño excesivo y cancelación. Auditoría: docs/audits/GRANADA_2026-11-05_ATOMIC_WINDOWS_UPDATE.md. Requiere CI Windows exact-head; sin release.

---

## 2026-11-05 — Operación Granada: precisión WAVEFORMATEXTENSIBLE y canales Windows (candidato)

- **Riesgo corregido:** PCM24 con bits válidos inferiores al contenedor y layouts 5.1/7.1 distintos podían interpretarse como datos equivalentes. Validación del puente, preflight y captura virtual; el generador independiente también rechaza formatos ambiguos. El caso multicanal exige máscaras explícitas e idénticas; tests de extensible real, PCM24/float32 y ocho canales.
- **CI requerido:** compilación .NET 10 Windows y autopruebas de formatos, memoria, captura virtual, preflight y fuente independiente sobre el SHA exacto del PR. Sin prueba de audio real firmado, hardware ni release; #48 permanece abierto. Auditoría: docs/audits/GRANADA_2026-11-05_PCM_LAYOUT_VALID_BITS.md.

---

## 2026-11-04 — Granada: comprobar bytes de cada captura Windows en gate de publicación (candidato)

- **Causa:** el validador de distribución Windows comparaba el EXE instalado, portable, Setup y metadatos del manifest, pero no abría ni comparaba el SHA256 de las seis capturas reales. Una imagen intercambiada/eliminada DESPUÉS del gate visual podía pasar la comprobación de procedencia final.
- **Corrección candidata:** verificación de existencia, ruta canónica Home/About/Equalizer a 600×520 y 900×700, límites de directorio, dimensiones, 64 hex SHA256 y hash de archivo ACTUAL en `tools/verify_windows_shipping_provenance.py`, con seis digests inmutables en `shipping-provenance.json`. Los dos workflows Windows ya llaman al mismo validador antes del lanzamiento, por lo que el cambio altera un gate real y no solo documentación.
- **Regresiones herméticas:** reemplazar o borrar screenshot entre gates, SHA falso/ausente, ruta a otro archivo o directorio, dimensiones falsas y archivo reutilizado. Deben rechazar el candidato ANTES de escribir informe de PASS. No se simula Windows ni revisión humana. [Auditoría](docs/audits/GRANADA_2026-11-04_WINDOWS_SCREENSHOT_BYTES.md).
- **Pendiente:** CI exact-head Windows del PR, después instalación física/firmada y aceptación del release verdadero por separado. Android firmado ya cuenta con validador propio; #33 permanece abierto y la distribución estable queda sin cambios.

---

## 2026-11-04 — Operación Granada: PCM24 en ruta Windows de app independiente (candidato)

- **Problema:** la derivación SysVAD experimental ya admite transporte de PCM24 en frames completos, pero `PcmFormatAdapter`, el capturador virtual-only y el generador de otra aplicación Windows rechazaban ese formato. Un endpoint de 24 bits podía silenciar o impedir las pruebas pese a tener un relé kernel compatible.
- **Cambios en rama `feat/granada-pcm24-virtual-route-20261104`:** codificación/decodificación signed 24-bit little-endian en 3 bytes con extensión de signo y conversión float32 sin asignaciones por callback; soportado tanto como entrada virtual y como mezcla física negociada. Generador de app independiente, tono interno, monitor y preflight se alinean con PCM24. PCM32 entero/24 válido en 32 bits permanecen rechazados explícitamente.
- **Pruebas nuevas:** valores extremos de signo, cuantización a un LSB en rail positivo, matrices PCM24 44.1/48/96k mono/estéreo/8ch, fragmentación, silencio, paquetes PCM24 truncados/sobredimensionados, fuente independiente y rutas de tono. Windows CI (build .NET 10, auto-pruebas de adaptador/captura/tonos y C++ DSP) debe validar el SHA del PR. Ninguna autoprueba representa sonido real.
- **Punto de reentrada:** confirmar CI exact-head y después ensayo aislado en VM con driver permitido, antes/después de silencio, proceso independiente → loopback virtual → DSP → salida física, firma y rollback del driver. Issue #48 sigue abierto. **Sin release nuevo**; versión pública Android 0.1.12 + Windows 0.1.17.

---

## 2026-11-03 — Operación Granada: reloj WaveRT + PCM equivalente + loopback PCM16 integrados

- **PR #140** integrado (`191d231f79767e9938e8a07e7f1b47bc1a969d20`): reloj WaveRT basado en frames completos a 44.1/48/96 kHz, protección de reanudación (máximo 250 ms por callback). CI derivación SysVAD, WDK x64/INF-CAT y Android verde.
- **PR #141** integrado (`62cf79f6deaf8550b269aad529cfcab37c2108c7`): relé kernel ya compara clase canónica PCM/float32, bits significativos y máscara de canales; transferencias seguras entre headers legacy/extensibles, sin confundir PCM32 con float32. CI [SysVAD 41750929581](https://github.com/michels-lab/LouderMe/actions/runs/41750929581) y [Android 41750929534](https://github.com/michels-lab/LouderMe/actions/runs/41750929534) completado en verde.
- **PR #142** integrado (`34ed5241e9ca642ab81d99276433123ff84cc3ca`): prueba de loopback virtual del puente Windows admite PCM16 además de IEEE float32, decodifica a scratch preasignado y mantiene evidencia 440 Hz sin generar audio en modo externo. Dos PRs paralelos conciliados con commit de merge de ramas sin perder ninguna bitácora; [CI nativo 41753066000](https://github.com/michels-lab/LouderMe/actions/runs/41753066000) y [Android 41753066043](https://github.com/michels-lab/LouderMe/actions/runs/41753066043) completados en verde.
- **Estado de producto:** issue #46 está cerrado administrativamente; la aceptación física y firma de distribución del driver siguen explícitamente pendientes en **#48 abierto**. No se ha instalado ni probado el driver en VM real con PCM externo→DSP→salida física, ni se certifica audio acústico o captura global de Windows.
- **Sin release:** última distribución pública `louderme-android-v0.1.12-desktop-v0.1.17`. No instalar driver de laboratorio en equipo de uso diario.

---

## 2026-11-03 — Granada: captura virtual PCM16 o float32 desde aplicación separada (candidato)

- El puente virtual-only `--probe-virtual-external` rechazaba PCM16 antes de empezar WASAPI por exigir `IsFloat32`, aunque el DSP y su adaptador ya soportaban PCM16. El tono propio también escribía bytes de float32 incluso si el endpoint era PCM16.
- Nueva clase `VirtualLoopbackProbePcm`: decodificación a float32 con scratch preasignado, identidad numérica 440 Hz inalterada; captura externa sin generador ni salida física. Tono propio codificado PCM16/float32 según mezcla.
- Nuevas pruebas `--check-virtual-formats` en CI Windows: 44.1/48/96 kHz, mono/estéreo, tonos por fragmentos variables, silencio, NaN, paquete PCM16 desalineado, packet mayor al buffer y PCM24 aún incompatible con el adaptador.
- [Auditoría](docs/audits/GRANADA_2026-11-03_PCM16_VIRTUAL_LOOPBACK_PROBE.md). No instala ningún driver ni prueba sonido en hardware; #46/#48 siguen pendientes; sin release.

---

## 2026-11-03 — Operación Granada: compatibilidad PCM vs WAVEFORMATEXTENSIBLE (candidato)

- PR #140 fusionado en `main` como `191d231f79767e9938e8a07e7f1b47bc1a969d20`: reloj WaveRT por frames sin drift a 44.1 kHz, con recuperación acotada después de pausas y CI WDK/Android aprobado.
- Hallazgo P0 del audio: el relé render→loopback rechazaba PCM estándar vs PCM extensible (o IEEE float32 estándar vs IEEE float32 extensible) por tener etiquetas de formato distintas aunque las muestras fueran byte-idénticas. Eso podía causar silencio total pese a ser compatible a nivel de audio.
- Implementado match por tipo canónico PCM/float32, valid bits, canales, sample rate, nBlockAlign, channel mask y subtype reconocido. Los casos PCM32↔float32, mono/stereo incompatible, canales surround y 24-valid-in-32↔32-valid son rechazados; no hay conversión de muestras.
- [Auditoría y pruebas](docs/audits/GRANADA_2026-11-03_CANONICAL_WAVEFORMAT_PCM_MATCHING.md). Requiere CI exact-head, VM con driver de laboratorio instalado y prueba de audio física antes de cerrar #46/#48. No release.

---

## 2026-11-03 — Operación Granada: precisión temporal de frames WaveRT (candidato)

- PR #139 integrado en `main` como `7a522590afc2deee52f18f07098a63c6275addda` con CI WDK/Android verde: el loopback de SysVAD ya no intenta inicializar su generador sintético PCM-only cuando el formato es float32.
- **Bloqueo detectado a 44.1 kHz:** el algoritmo original del sample calcula avances como bytes enteros con carry de milésimas de byte. A 24-bit estéreo, intervalos sucesivos de 1ms dan 264/265 bytes; 265 rompe un frame de seis bytes y el relé de LouderMe descarta PCM. Se agregó `LouderMeLabFrameClock.h`: acumular fracciones en milésimas de frame, publicar solo desplazamientos alineados, limitar la recuperación de una VM suspendida a 250 ms de trabajo por callback, evitar wrap de ULONG y reiniciar carry al hacer STOP.
- `prepare_sysvad.py` inyecta el helper en ambos pines LAB render/loopback; se registra su SHA-256. Test C++ sobre implementación real en tasas 8/44.1/48/96/192 kHz, bloques 2/3/4/6/8 bytes y movimientos variables. [Auditoría](docs/audits/GRANADA_2026-11-03_WAVERT_FRAME_CLOCK.md).
- **Pendiente CI WDK y VM física**. No se ha instalado el driver, publicado release, ni validado audio arbitrario de Windows; #46/#48 continúan abiertos.

---

## 2026-11-03 — Operación Granada: apertura WASAPI float32 del loopback (PR candidato)

- PR #138 integrado en `main` por commit `b3a7909aefbb3f45fa7f6d822a5c56da1cbf2b03`, con CI WDK/Android verde. La política de copia vacía PCM antiguo y el tamaño de WAVEFORMATEXTENSIBLE se valida con 22 bytes.
- **Causa encontrada en fuente upstream:** `ToneGenerator::Init` de SysVAD rechaza `WAVE_FORMAT_IEEE_FLOAT`, aunque `g_DisableToneGenerator=1`. Antes del cambio, el pin de loopback LouderMe ejecutaba esa inicialización y podía fallar durante la apertura, pese a tener un relé render→loopback correcto.
- El parche del código SysVAD impide esa inicialización en loopback, conservando `FillLouderMeLoopback`; tests de derivación revisan el contrato y deben pasar WDK x64 real. [Auditoría](docs/audits/GRANADA_2026-11-03_FLOAT32_LOOPBACK_INIT.md).
- Pendiente CI exact-head y la validación real de audio PCM en VM autorizada. Issues #46/#48 abiertos; sin release nuevo.

---

## 2026-11-03 — Granada: invalidación de audio al revocar copia + WAVEFORMATEXTENSIBLE (PR candidato)

- Tras fusionar #136/#137, se corrigió un riesgo en kernel: cuando DRM, CopyProtect o loopback restringido impiden leer el stream, el relé vacía la cola anterior. Si la política vuelve a permitir copia, solo se distribuye PCM renderizado después del cambio.
- Validación de formato extensible corregida a `cbSize >= 22` bytes del contrato de audio Windows, no `sizeof` dependiente de padding ABI. Tests host rechazan extensiones parciales (20/21 bytes).
- Prueba real C++ host del mismo buffer de SysVAD con productores/capturas/reseteos simultáneos, validación de 24-bit frame indivisible y ausencia de asignaciones de memoria en callbacks; anclas de derivación comprueban el descarte en cambios de política.
- [Auditoría](docs/audits/GRANADA_2026-11-03_PCM_COPY_POLICY_AND_EXTENSIBLE_ABI.md). Pendiente CI exact-head y ensayo de instalación/escucha en VM. Sin release; issues #46/#48 permanecen abiertos.

---

## 2026-11-03 — Granada: integración de ruta PCM y corrección de frames (cerrado en source)

- **PR #136** integrado (`e4bb181af533ed0d342a17813cb40c94afe7e8f9`): transporte explícito de PCM consumido del render WaveRT al loopback virtual del SysVAD experimental; pruebas host FIFO, derivación fuente Microsoft fijada y compilación real WDK/x64 aprobadas.
- **PR #137** integrado (`3df61269965ed46d6776b49551ed00d76cb7ec90`): buffer de 65520 bytes compatible con frames estéreo 24-bit, alineación de posición DMA/paquetes, subtipos PCM/IEEE float32 validados y descarte de audio residual al cambiar formato. Exact-head `617ff5eb81857fe9ebc04f5b0c0627524d09ba94`: [driver/WaveRT/INF-CAT CI 41699629719](https://github.com/michels-lab/LouderMe/actions/runs/41699629719) y [Android/install QA CI 41699629876](https://github.com/michels-lab/LouderMe/actions/runs/41699629876) en verde.
- **No hay evidencia de audio real en VM con dispositivo instalado, paquete firmado de producción, SPL audible ni integración global Windows**. Se mantienen abiertos #46/#48. Sin release nuevo; distribución pública estable permanece en Android 0.1.12 + Windows 0.1.17.

---

## 2026-11-03 — Granada: integridad de frames y formatos PCM (candidato)

- PR #136 integrado en `main` como `e4bb181a` tras CI SysVAD derivación + WDK completo y Android verde. Ahora hay transporte experimental render DMA → loopback dentro del kernel.
- Se encontró riesgo de corrupción: buffer de 65536 bytes no divisible entre frames de 6 bytes (24-bit estéreo); modificado a 65520 bytes. Se rechazan paquetes desalineados en origen y destino. Capturas incompatibles limpian el buffer para evitar un positivo falso.
- Solo formatos PCM 16/24/32 y float32 IEEE declarados correctamente (tag o GUID extensible), canales/tasas/byte rate consistentes. C++ host test amplía cobertura de overflow/wrap 24bit, sample type, formatos erróneos y limpieza de datos residuales. [Auditoría](docs/audits/GRANADA_2026-11-03_PCM_FRAME_FORMAT_INTEGRITY.md).
- Pendiente CI WDK exact-head e instalación/prueba en VM con driver LAB firmado. Sin release, #46/#48 siguen bloqueadores.

---

## 2026-11-03 — Operación Granada: PCM real render → loopback en código fuente SysVAD (candidato)

- PR #135 integrado en `main` (`4dfac8ec`) con los tres workflows en verde; exige controles virtuales sin señal antes/después del PCM de un proceso externo.
- Nuevo trabajo P0 #46/#48: el driver LAB derivado de SysVAD ahora tiene ruta explícita **PCM consumido del DMA de render → cola no paginada por miniport de 64 KiB → buffer WaveRT loopback**, en lugar de la ruta original de generación de tono silenciado.
- Rechaza incompatibilidad de formato, contenido con restricciones de copia, underflow y ausencia de fuente sin inventar PCM; límites de memoria/latencia/copia y limpieza definidos en `LouderMeLabPcmRelay.h`. Se parchean tres fuentes Microsoft verificadas con anclas exactas; tests de cambios inesperados y hash manifest.
- [Auditoría técnica](docs/audits/GRANADA_2026-11-03_SYSVAD_RENDER_PCM_RELAY.md). **Pendiente compilación WDK exact-head y verificación en VM Windows con driver de laboratorio firmado e instalado**. Sin equipo físico probado, sin nueva versión, sin release; issues #46/#48 abiertos.

---

## 2026-11-02 — Operación Granada: controles de silencio virtual antes/después (PR candidato)

- Después de #134, nueva verificación **virtual WASAPI sin DSP/altavoz**: captura sin fuente de 5 s ANTES y DESPUÉS del PCM 440 Hz emitido por un proceso Windows diferente. Debe rechazar el tono con salida 3, medir amplitud matched440 <=0.003 y verificar el cierre real del monitor. Un endpoint inactivo puede registrar 0 frames en estos controles, pero el positivo requiere PCM real no silencioso.
- `VirtualSourceSilenceCheck.ps1` más pruebas adversariales; `probe_independent_virtual_pcm.ps1` ejecuta controles y anota archivos JSON `virtual-no-source-before/after`, inmutables por sesión; `IndependentGainCheck.ps1 -RequireVirtualProof` requiere los tres archivos con hashes de endpoint/bridge/fuente idénticos antes de aceptar el A/B físico.
- [Auditoría detallada](docs/audits/GRANADA_2026-11-02_VIRTUAL_LOOPBACK_SILENCE_CONTROLS.md). No se ha corrido en VM con SysVAD firmado/instalado, sin release, issues #46/#48 abiertos.

---

## 2026-10-30 — Operación Granada: fuente externa → loopback SOLO virtual (candidato)

- Se añadió el modo Windows `--probe-virtual-external`: el puente NO crea tono ni `WasapiOut` ni un DSP/altavoz físico. Marca `EXTERNAL_VIRTUAL_READY` después de arrancar la captura y exige PCM 440 Hz del proceso Windows independiente. Una prueba exitosa crea `VIRTUAL_EXTERNAL_PROOF` con amplitud/coherencia.
- Nuevo `probe_independent_virtual_pcm.ps1`: ejecución acotada de ambos procesos, arranque causal, controles de identidad/sesión, umbrales numéricos, redacción de IDs y archivos de evidencia inmutables; aborto antes de la ruta DSP/física si falla. Integrado en el laboratorio VM y en los contratos Python/PowerShell y el CI de Windows.
- Causa técnica bajo revisión: el SysVAD de Microsoft contiene un generador de tono de captura; desactivarlo no demuestra un transporte render→loopback funcional. Se requiere prueba real de PCM externo en una VM con driver firmado. [Diagnóstico técnico](docs/audits/GRANADA_2026-10-30_INDEPENDENT_VIRTUAL_PCM_STAGE.md).
- Pendiente CI exact-head y ensayo hardware. No hay nuevo instalador/release y #46/#48 siguen abiertos.

---

## 2026-10-30 — Operación Granada: físico nativo antes de SysVAD en VM desechable (candidato)

- #46/#48: `run_disposable_lab.ps1` requiere, ANTES de Devcon, una prueba real de Boost 100/150 desde DSP C++ propio hacia el endpoint físico elegido y su WASAPI loopback. El proceso se limita a 40 s, se registran resultados numéricos sanitizados y se exige exactamente una señal `PHYSICAL_LOOPBACK_NATIVE_GAIN_AB_PASS`. Cualquier falta, salida distinta o fallo → no instalar driver.
- Recomprueba hashes de siete insumos y la identidad de los dispositivos predeterminados antes y después. El resto del laboratorio conserva el método de driver SysVAD, app independiente, controles sin señal y retiro del dispositivo propio en `finally`.
- `test_LabInputIntegrity.ps1` fija por contrato el orden pre-Devcon, el rechazo sin evidencia y el techo de tiempo; CI todavía debe pasar en el HEAD exacto. [Auditoría del laboratorio](docs/audits/GRANADA_2026-10-30_PREINSTALL_PHYSICAL_GAIN_GATE.md).
- No hay resultados de hardware en este bloque, ni driver firmado/instalado en un equipo real, ni release nuevo. Versión pública sin cambios.

---

## 2026-10-30 — Operación Granada: medición física comparativa 100% → 150% (candidato)

- Tras integrar #130 (DSP C++ → salida física), se añade un experimento Windows A/B de Boost 100% y 150% en **el mismo** endpoint físico seleccionado. Cada pasada verifica un tono 440 Hz en el WASAPI loopback físico; la comparación exige una subida numérica de amplitud `1.25..1.75`, duraciones comparables y señal válida.
- `--probe-direct-gain` es opt-in (requiere ID explícito y confirmación), no altera dispositivos ni captura audio general; `--check-direct-gain` usa C++ real y PCM sintético para rechazar volumen idéntico, invertido, evidencia ausente y datos no finitos. Se conecta a Windows CI nativo; **la validación física real sigue pendiente**.
- [Auditoría técnica](docs/audits/GRANADA_2026-10-30_DIRECT_PHYSICAL_GAIN_AB.md). #46/#48 continúan abiertos; sin driver instalado ni sistema global de otras aplicaciones, sin nuevo release.

---

## 2026-10-30 — Operación Granada: PR #130 native DSP → physical WASAPI integrado

- [PR #130](https://github.com/michels-lab/LouderMe/pull/130) integrado en `main`, merge `64a8f18f1063b05d0fa277db6b860b3343eac12e`: modo experimental consentido `--probe-direct-dsp`, 2 s de 440 Hz procesado por C++ DSP 100/150%, salida WASAPI elegida y observación por loopback del mismo endpoint; sin depender del driver virtual y sin alterar default.
- [CI exact-head nativo](https://github.com/michels-lab/LouderMe/actions/runs/41141961169): **SUCCESS** en DSP Windows/Ubuntu y Windows bridge, incluido `--check-direct-dsp` con ganancias, formatos, límites y rechazos sintéticos.
- [Android CI exact-head](https://github.com/michels-lab/LouderMe/actions/runs/41141961213): `IN PROGRESS` al fusionar. No usar para afirmar validación Android instalada hasta el cierre real.
- **No hay prueba de reproducción física realizada en este bloque.** El test nativo mide PCM en memoria; aun una ejecución de loopback física no demostraría audibilidad de altavoces, driver firmado, PCM de otras aplicaciones o aplicación global Boost/EQ. Issues #46/#48 abiertos.
- [Auditoría y comandos](docs/audits/GRANADA_2026-10-30_DIRECT_NATIVE_DSP_PHYSICAL_PROBE.md). Sin release; Android estable 0.1.12 y Windows estable 0.1.17 sin cambios.

---

## 2026-10-30 — Operación Granada: DSP propio → salida física sin driver virtual (candidato)

- #46/#48: modo Windows experimental `--probe-direct-dsp` para reproducir **solo una señal propia y breve** por un endpoint físico explícitamente seleccionado, procesada realmente con `NativeDsp` C++, y verificar identidad 440 Hz mediante el loopback WASAPI del mismo endpoint. Sin cambiar predeterminados, instalar drivers ni usar Equalizer APO.
- `--check-direct-dsp`: validación C++ DSP real en memoria de 100%/150%, PCM16/float32 44.1/48/96 kHz mono/estéreo, EQ y errores invalidantes; integrado en Windows Native DSP CI. La prueba física aún requiere PC Windows con permiso del usuario y altavoces a nivel seguro.
- Un PASS de loopback físico **no** implica altavoces audibles ni sistema global de otras apps; la ruta completa con driver SysVAD permanece pendiente. Auditoría: [DIRECT_NATIVE_DSP_PHYSICAL_PROBE.md](docs/audits/GRANADA_2026-10-30_DIRECT_NATIVE_DSP_PHYSICAL_PROBE.md).
- Candidato en rama, pendiente CI exact-head/merge. Sin release y sin modificación Android.

---

## 2026-10-30 — Operación Granada: preflight Windows #129 integrado con CI verde

- [PR #129](https://github.com/michels-lab/LouderMe/pull/129) fusionado en `main`, squash `84e5c003c86e87f1820ddcaed81463b0d6dd3ba8`. `RoutePreflight.Assess` comparte las validaciones de endpoints/formatos entre `--diagnose-route` read-only y la admisión del streaming WASAPI experimental.
- [CI Windows/Ubuntu de DSP y bridge exact-head](https://github.com/michels-lab/LouderMe/actions/runs/41140816315) **SUCCESS**, incluido `--check-route-preflight`. El workflow corregido valida por separado el tono sintético y el preflight.
- [Android CI independiente](https://github.com/michels-lab/LouderMe/actions/runs/41140816323): **IN PROGRESS al fusionar**. No equivale a Android instalado certificado.
- Sin driver firmado/instalado, sin PCM real de terceras aplicaciones ni audibilidad verificada: #46/#48 permanecen abiertos y #74 es antecedente cerrado. No release ni versión nueva (Android 0.1.12, Windows 0.1.17). Ver [auditoría](docs/audits/GRANADA_2026-10-30_NATIVE_ROUTE_PREFLIGHT.md).

---

## 2026-10-30 — Operación Granada: diagnóstico read-only previo a ruta nativa Windows (candidato)

- Issues abiertos #46/#48 (antecedente cerrado #74): agregado `RoutePreflight` de metadatos seleccionados y formato PCM, compartido entre `--diagnose-route` (JSON redacted) y la ruta experimental real, **antes** de iniciar callbacks WASAPI.
- Errores específicos para ausencia de endpoint virtual, ID ambiguo/no seleccionado, feedback fuente/sink virtual, endpoint inactivo, formato ilegible/incompatible, mapeo de canales o tasa no soportados. No se finge driver firmado, PCM externo, resultado audible ni SPL.
- Contrato de regresión: `--check-route-preflight` en Windows Native DSP CI; se comprueban casos seguros e inseguros sin hardware. [Auditoría detallada](docs/audits/GRANADA_2026-10-30_NATIVE_ROUTE_PREFLIGHT.md).
- **Pendiente** el CI exact-head y, por separado, la prueba de driver/VM/PC real. Sin instalación, cambio de endpoint, nueva versión, release ni cierre de issues.

---

## 2026-10-30 — Operación Granada: watchdog del render integrado, sin audio físico certificado

- [PR #128](https://github.com/michels-lab/LouderMe/pull/128) integrado en `main` mediante squash `cdd769a0c6750f577afc9edd4f38a17415f072e4`: guard de progreso en ruta experimental Windows, limpieza existente de endpoints ante atasco, pruebas unitarias de inactividad/recuperación/estancamiento. Cambios registrados en `native/windows-bridge/`.
- [Native audio DSP CI del SHA exacto](https://github.com/michels-lab/LouderMe/actions/runs/41139171359) **SUCCESS**: Ubuntu/Windows DSP + Windows managed/native interop, incluido `--check-recovery`.
- [Android CI del SHA exacto](https://github.com/michels-lab/LouderMe/actions/runs/41139170889): compilación/variantes **SUCCESS** al integrar; dos jobs Android instalados de Home/About y Developer Edition seguían **EN EJECUCIÓN**. No declarar validación instalada de Android hasta que terminen.
- Evidencia de código **NO** equivale a driver instalado/firmado ni a Boost/EQ audible o captura externa probada. #46/#48/#74 y release gates permanecen abiertos. No release; versiones públicas Android 0.1.12 + Windows 0.1.17.

---

## 2026-10-30 — Operación Granada: watchdog de lectura del render Windows (candidato)

- Tras auditar #46/#48/#74 y confirmar cero PR abiertos al iniciar, se creó una única línea funcional experimental para vigilar la ruta de reproducción. `RenderProgressWatchdog` detecta 3 s de PCM realmente encolado (>=50 ms) sin lecturas útiles por el renderer de NAudio, sin confundir inactividad legítima con fallo. `Program.cs` devuelve interrupción recuperable y ejecuta su limpieza de endpoints; `--auto-reconnect` permanece estrictamente opt-in y acotado.
- Incluye pruebas deterministas de progreso normal, inicio en silencio, cola pequeña, atasco, recuperación, drenaje y contadores/reloj inválidos ejecutadas desde `--check-recovery` en Windows Native CI.
- Auditoría y límites: [GRANADA_2026-10-30_RENDER_PROGRESS_WATCHDOG.md](docs/audits/GRANADA_2026-10-30_RENDER_PROGRESS_WATCHDOG.md). **Pendiente CI de SHA exacto y pruebas reales con hardware**; no hay driver instalado ni prueba de audio externo audible. Sin release ni cambio Android.

---

## 2026-10-21 — Operación Granada: real no-stimulus causality gate for native Windows external-source route (candidate)

- Follow-up after merged #88 and #91: the independent source physical-audio VM procedure now brackets 100%/150% measurements with **no-stimulus WASAPI capture before and after**. It must announce EXTERNAL_SOURCE_READY, complete a real five-second physical-monitor window, show one valid numeric measurement with physical frames and no dropped packets, and fail specifically because the externally generated 440 Hz input is **absent**. A different error, missing listener, unexpected PASS, stale result or matched440 contamination >0.003 aborts the laboratory instead of claiming source causality.
- Added `native/virtual-driver/NoSourceControlCheck.ps1` pure validator and 11 device-free malicious/error fixtures `test_NoSourceControlCheck.ps1`; integrated into Windows native CI and static driver source contract. The actual VM script uses this exact validator and protects before/after evidence from stale files; the cleanup still removes only its own root-lab device.
- **No virtual driver installed or signed**, no actual audio playback performed in GitHub, no proof yet of separate-app sound on a user's speakers. This is a **source + CI tested acceptance gate**, not new physical output results. Native Windows routing issues #46/#48 and owner approval remain open. Stable public Android/Windows versions unchanged, no release.

---

## 2026-10-21 — Operación Granada: native Windows physical gain proof contract and Perspective Council review (source candidate)

- After PR #88 merged `7ea4f26` with exact-head Windows native, SysVAD package WDK and Android installed CI green, candidate branch `feat/granada-independent-gain-validator-20261021` extracts physical WASAPI loopback 100→150% gain acceptance into pure `native/virtual-driver/IndependentGainCheck.ps1`. The actual VM route now uses this same production-of-evidence validator, not separately hand-coded if statements.
- Standalone negative fixtures `native/virtual-driver/test_IndependentGainCheck.ps1` reject missing source JSON, wrong/ambiguous boost percentages, fake separate application provenance, inflated generic-system-audio/SPL scope claims, nonfinite or string measurements, silence, non-coherent source and out-of-range numeric gain ratios; native Windows CI executes them without audio hardware.
- Added `docs/product-reviews/2026-10-21-native-windows-audio-evidence.md`: ONE ChatGPT multi-lens PDR (Contrarian, User Advocate, Intelligence Architect and trust) challenges driver/signed endpoint claims, alternative own APO path, safety, observable latency and unsupported AI features, with concrete W1–W5 priorities. It is not independent agent execution or production acceptance.
- **Source candidate pending CI**, not an installed/physically signed driver or tested system-audio amplification. Native issues #46/#48 remain OPEN; public versions unchanged, no release.

---

## 2026-10-21 — Operación Granada: separate Windows process PCM → virtual render → native DSP → physical monitor (source candidate)

- [PR #88](https://github.com/michels-lab/LouderMe/pull/88): add `native/independent-tone/` as a truly distinct NAudio Windows executable which emits bounded 440 Hz PCM16/float32 to a selected virtual render device; no DSP, recording, microphone, default changes or driver installation.
- Bridge `--probe-app-route` captures and processes input but synthesizes **NO tone**. It emits `EXTERNAL_SOURCE_READY` once both virtual and physical WASAPI listeners have started, monitors five seconds, requires correctly identified 440 Hz output plus actual virtual capture frame counts and no drops/resets, and forbids automatic probe retry.
- Dedicated disposable-VM PowerShell runner coordinates separate bridge/source process startup/readiness/exit and cleanup by owned PIDs, redacts endpoint IDs and stores only metadata. Existing lab VM install→virtual loopback→internal physical loopback→**external application physical route**→remove-own-root-device gate now requires this independent proof before VM success. It repeats the genuine external-source physical monitor at **100% and 150%** Boost; measured physical 440 Hz amplitudes must have a **1.30–1.70 gain ratio** or the VM test fails. That is not hardware SPL calibration.
- Native Windows CI builds independent source and runs synthetic source tone identity tests, validates lab PS syntax and fail-closed static cross-process contract; driver CI source derivation/WDK gate remains separate. **Physical VM driver installation, signed package, actual non-silent virtual-app PCM, external loudness and generic OS audio are NOT proven by CI; native issues #46/#48 remain open.**
- Source PR candidate; no public release, version bump, driver installation or owner physical test.

---

## 2026-10-21 — Correction: Perspective Council is for ChatGPT, not Copilot

- Owner clarified these perspectives must help the assistant doing Michel's Lab development. The four mistakenly Copilot-specific perspective profiles are removed, replaced by four provider-neutral `.michelslab/agents/*.md` role instructions, readable through GitHub and usable with the master offline prompt pack.
- No independent AI execution, parallel workers, background process, product code edit or release is claimed. Existing unrelated GitHub/Copilot infrastructure stays unchanged.

## 2026-10-21 — Product Perspective Council agent profiles (branch candidate)

- Added **read-first review agents**: independent Contrarian, User Advocate, Intelligence Architect and Council with product-specific instructions. The Council synthesizes overlooked opportunities, alternative designs and measurable experiments; shared source-of-truth is `michels-lab/Michel-Software-Standards/standards/PERSPECTIVE_COUNCIL_STANDARD.md`.
- Applies to Android/Windows device setup, EQ/Boost UI, provider installation and app update channels, route bypass, clipping, actual PCM and physical-acoustic evidence; do not overstate dB SPL. Product-specific reviews are proposals, not implemented features or established test evidence. No live agent execution, CI validation, installed QA, production code changes or release claimed in this change.

## 2026-10-21 — Operación Granada: live, nonblocking native DSP control handoff (candidate)

- Candidate `feat/granada-native-live-dsp-controls-20261021`: add `DspControlMailbox` with immutable copied seven-band EQ command snapshots, Interlocked single-slot latest-wins publication (no command backlog) and callback-only C++ DSP setters. `NativeDsp.ConfigureBoost` adds bounded native setter; EQ guard removes LINQ from callback path. The existing capture PCM callback alone applies validated pending controls **before** processing its buffer. Per-second LAB counters distinguish commands published/applied/actually overwritten (not processed audio losses or audibility), without logging user audio. `--interactive-controls` plus `--auto-reconnect` is rejected, preventing a stale console reader from outliving the route it controls.
- New strictly experimental `--interactive-controls` (local stdin text only) accepts `boost 100..250`, `eq off`, `eq seven dB values`; malformed/NaN/Inf/out-of-range input rejected without modifying DSP state. Requires explicit virtual source, separate physical sink and `--confirm-experimental`; cannot run during `--probe-route` physical measurement. No listening device or default output is changed without user selection.
- Native Windows CI extends `--check-controls`: actual DSP DLL numeric Boost/EQ PCM checks, state immutability, single-consumer correctness, storm coalescing, invalid inputs and concurrent producer/callback PCM finite/bounded samples. Prior native DSP/Windows bridge infrastructure and tested synthetic stream conversion kept intact.
- **Not proven**: a signed/installed LouderMe virtual endpoint; third-party Windows system audio routing into this bridge; user-facing desktop UI live controls; external audible sound changes, measured physical latency/CPU, production driver signing/install/rollback, or hardware tests. No release candidate/public release or stable version bump; #46/#48 remain open.

---

## 2026-10-20 — Operación Granada: Developer notes safe migration between Android signing identities (candidate)

- Added developer-only **Save notes backup** (Android CreateDocument SAF) and **Restore notes backup** (OpenDocument SAF) to preserve owner annotations across necessary uninstall/reinstall between ephemeral debug signer and permanently owner-signed Developer app. No public Play/Direct audio/version/signature/UI changes, no automatic cloud upload.
- Import validates exact Developer product/package identity, <=2 MB JSON, 1–250 entries, unique IDs, screen, locator syntax, verbatim comment lengths, P0/P1/P2, Open/Investigating/Resolved, timestamps; rejects corrupt/foreign backups before modifying local data. Accepts earlier full Developer JSON report schema when correctly identified.
- Displays new/identical/conflicting/stale-locator counts; offers separate no-overwrite vs explicit replace-existing actions. Merge never deletes unrelated existing notes; unknown old locators survive and remain visible in audit; SharedPreferences commits are synchronous.
- Added JVM JSON parser/merge regression tests and expanded actual installed-emulator inspector QA to require both backup/restore entry points. **The picker/file round trip on the owner's phone remains unverified**, and a new signing certificate cannot update the old debug-signed APK in place; user must export before uninstalling.
- Source PR candidate only; no new public release, APK signing, hardware audio test or private signer provisioning.

---

## 2026-10-20 — Operación Granada: durable, independent Android Developer signing QA (source candidate)

- Candidate branch `feat/granada-developer-android-persistent-signed-channel-20261020`: allow a strictly bounded **Developer-only** versionCode override (`-PdeveloperVersionCode=10001+`) while preserving public Android 0.1.12/code13 and existing release signing.
- New owner-opt-in **manual PRIVATE signing workflow TEMPLATE** (stored outside runnable public `.github/workflows/`; must be deployed into a separate private signer repository) requires four dedicated Developer keystore Secrets and an owner-pinned certificate SHA-256 variable. Signing refuses unconfigured/changed signer; no auto key generation, no stable public release or updater feed mutation.
- Build and independently sign Developer APKs N-1 and N, then verify same-signer **in-place** emulator update retains a real annotated Compose section, runs read-only audit and exports reviewed JSON. Only a passing result produces a seven-day signed owner-QA candidate artifact; unverified staging expires earlier.
- Normal Android CI gains unsigned Developer-release compilation plus safety contract regression tests. `docs/DEVELOPER_ANDROID_SIGNED_CHANNEL.md` gives key setup/migration protocol and warns that debug-signed notes cannot be automatically migrated across signer changes.
- **Current status: source PR candidate, not yet CI accepted or merged; Secrets not provisioned by this change, manual signing not run, no APK released, physical Samsung audio not tested.** Native Windows DSP/virtual endpoint #46/#48 and shipping artifact #33 remain separate.

---

## 2026-10-20 — Operación Granada: Android Developer notes UX follow-up (candidate)

- Candidate branch `feat/granada-android-developer-note-filters-20261020`: filter real persisted owner annotations by All/Open/Investigating/Resolved inside the inspector, with visible/total counts and per-note Edit/Locate/Delete unchanged. Exports and automatic audit still include all underlying notes, irrespective of visual filtering.
- Add pure unit regression tests for every status, verbatim comments, timestamps and no accidental data mutation. The installed Developer emulator flow also exercises actual Resolved→All taps, verifies that the note disappears/returns without deletion, and retains a real filtered-screen PNG. No public app/audio/version/release changes.
- Status: **source candidate**; compilation and installed QA required. This feature does NOT claim Android release or owner-device acceptance.

---

## 2026-10-20 — Operación Granada: Developer Android integrated, pre-release quality gates (candidate)

- PR #79 **merged** into `main` at `c3fdce0f12679855e8957f6606c4c5e8e35c69d8` after exact-head Android run `39402929535` (Play/Direct/Developer compile/unit, installed Home/About capture, actual Developer anchored note persisted across restart and reviewed JSON) and Windows run `39402918588` both **SUCCESS**. Windows Developer #78, Android navigation #80/#81 and Windows readiness audit #82 are also integrated. **Emulator evidence is not owner Samsung/Windows acoustic acceptance**.
- Current pre-release branch `fix/granada-release-dev-smoke-gates-20261020` adds fail-closed Windows shipping checks for `--check-developer-contract`, live `--developer-smoke-test`, **installed** Developer shortcut identity and physically installed WinForms auditor. The identical installed binary test is invoked from normal Windows build CI and from next-version release CI via `desktop/tools/check_developer_installed.ps1`; no test duplication. Android stable `release_guard` additionally depends on the real `developer_qa` installed emulator job, so Developer inspection failure cannot silently flow into a newly signed public APK. These checks must pass Windows CI before source merge; they do NOT create new publishing triggers.
- Release preparedness and separate signed Android/Windows artifact gates: `desktop/docs/GRANADA_RELEASE_READINESS_2026-10-20.md`. Android Developer debug APK is not an official persistent signed Developer distribution. Native audio #46/#48, exact shipping artifact #33, owner Developer acceptance #77 and signing continuity #40 stay tracked.
- **Distribution unchanged:** Android public v0.1.12, Desktop public v0.1.13; no version bump, new release notes, signed publication or public updater changes authorized.

---

## 2026-10-20 — Operación Granada: Android Developer Edition independent workstream (candidate)

**Objective:** establish a physically separate installable Android developer clone for actual Home/About inspection, owner-anchored notes, local audit, privacy-reviewed JSON/AI exports. Contract: master \`DEVELOPER_TWIN_AUDIT_STANDARD.md\`, issue #77, \`docs/DEVELOPER_EDITION_ANDROID.md\`.

**Candidate changes in \`feat/granada-20261020-android-developer-twin\`, not a stable release:**
- Third Gradle flavor \`developer\` with package suffix \`.developer\`, distinct launcher label, no Android app-data backup or boot startup. Retain existing Play and Direct flavors, updates, stable key and source versions unchanged. Disable real updater and auto-start from Developer; preserve actual audio engine and customer UI on its isolated variant.
- Modeless Compose inspection overlay tied to dynamically measured bounds on real Home/About controls (including seven quick boost levels and seven EQ bands); consumes selection touches instead of activating Boost/EQ. Anchored notes preserve exact comments/locators/timestamps/severity/status and survive restarts with package-isolated local storage.
- Developer-only Run Audit checks live state invariants without pretending it measured actual gain; unresolved anchors, corruption and hardware limitations surfaced. JSON and AI prompt include complete user-authored observations and offer owner redaction before ACTION_SEND.
- Tests: developer/debug build plus unit contracts; Play/Direct compilation and package identity regression; actual emulator/owner-device verification still separate and NOT CLAIMED.

**Status:** source candidate. CI exact-head, installed/real UI, touch safety, target Samsung physical audio and owner signoff must be confirmed before completion; Android release must not be published from this development request. Windows twin workstream remains PR #78. Independent native audio #46/#48, source-to-final-binary QA #33 remain open.

### GRANADA continuation — 2026-10-20, recovery after Android emulator regression

- Real CI prior to this block: three product flavors compiled and passed unit tests, but installed Developer workflow failed to reach app UI because Pixel Launcher ANR obscured both public and Developer apps (run 39396543973); **no false pass**.
- Independent recovery PR #81 passed real Home/About installed emulator CI and merged as `d2833bc`. The Developer E2E harness now reuses the same exact single-time Pixel Launcher recovery while refusing to treat dismissal as proof of app readiness.
- Developer CI now coinstalls real public and Developer APKs, checks distinct package identities, tests actual note workflow, and retains diagnostic pixels when E2E fails. Launcher class differs from Developer applicationId; launch uses actual qualified component.
- Corrected Compose Home/About activation order so live bounds are not reset after rendering; added hermetic installed QA-harness tests.
- Status: source candidate; latest full installed E2E acceptance and physical owner verification **pending**, no release.


---

## 2026-10-20 — Operación Granada: Windows Developer audio readiness audit (candidate)

**Implemented in separate branch `feat/granada-20261020-windows-audio-readiness-audit`, pending exact-head CI and integration.** Existing read-only Developer inspector now differentiates missing APO installation, inactive include, actual APO file/config mismatch with isolated Developer settings, and a matching file whose audible signal remains unverified. Adds read-only current default Windows multimedia render endpoint availability probe without leaking endpoint names or altering volume/mute. Pure self-test covers four APO status classifications, and pre-existing Windows runtime inspector checks still run. Product audio engine and public app unchanged. Documentation: `docs/WINDOWS_DEVELOPER_AUDIO_READINESS_2026-10-20.md`.

**Unresolved:** real owner PC proof that APO is attached and affects outside-app music or speech, endpoint Bluetooth/wired checks, clipping/quality and native virtual endpoint driver #46/#48. This block must not claim physical DSP validation and does not authorize a new release.

---

## 2026-10-20 — Operación Granada: Windows Developer Edition inspection + isolated diagnostics (candidate)

**Large-block objective:** make the existing real Windows LouderMe UI inspectable by the owner without corrupting the public edition or falsely claiming that audio has been verified. Main reference: issue #77, Michel's Lab Developer Twin Standard and \`docs/DEVELOPER_EDITION_WINDOWS.md\`.

**Implemented in branch \`feat/granada-20261020-desktop-developer-audit\`, NOT YET RELEASED:**
- Launch \`--developer\` and dedicated Inno Setup Start Menu shortcut, with separate mutex, developer-only settings directory, annotations and diagnostics; preserves the public UI/engine.
- Live pointer inspection of Home/About WinForms controls. Consumes inspection mouse clicks, captures stable target locator, screen, label, severity, exact owner comment, timestamps and status; provides edit/delete and persistent atomic JSON save.
- Read-only audit of real UI tree, About visibility and Equalizer APO configuration readiness; unmatched anchored annotations remain unresolved. Does not claim audible processing.
- Local export of structured audit JSON and AI-repair prompt with both automated findings and verbatim owner annotations. Manual editable review/redaction step; no network upload and no automatic stack, raw input or secret capture.
- Developer mode cannot toggle public Windows startup or install over the customer edition via updater.
- CI additions: contract test for storage isolation/export/persistence/corruption recovery, actual Windows Developer Edition launch and WinForms runtime audit smoke test.

**Validation state:** source staged; remote PR/Windows workflow status to be recorded separately. No local Windows SDK available in this session. No physical-device UI or sound confirmation. Android Developer Edition remains separately pending. Owner Windows v0.1.13 functionality is already recorded in \`docs/WINDOWS_OWNER_AUDIO_VALIDATION_2026-10-12.md\`; native audio path #46/#48 and exact artifact QA #33 are still open. Stable public release must not be published without explicit authorization.

**Granada campaign:** (A) Desktop Developer edition + live notes/export; (B) Android Developer edition (#77), separate platform; (C) native audio physical routing (#46/#48), blocked on signed virtual endpoint/test hardware; (D) final binary visual evidence (#33), independent QA; (E) physical APO and cross-device gain regression, pending owner machine. Skip conflicts/unverified blocks rather than calling them complete.

---

## 2026-10-20 — GRANADA ambiciosa: macro-bloques multi-entregable (regla adoptada)

**Orden del propietario:** evitar correcciones mínimas encadenadas; elegir campañas de desarrollo con aproximadamente **3–6 paquetes sustanciales relacionados y no interferentes**, cuando el backlog lo permita. Cada paquete debe entregar código/experiencia tangible, recuperar estados y bordes, añadir pruebas de regresión y documentar las verificaciones reales. El tamaño no justifica pisar ramas/claims, mezclar cuentas, omitir QA ni dar por concluida una aceptación física pendiente. Si algún paquete está bloqueado por login, hardware, CI o release, aparcarlo con issue/PR/SHA y continuar con otro trabajo seguro. El objetivo es hacer más, **no aparentarlo**. [Estándar maestro](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/OPERACION_GRANADA_STANDARD.md).

**Objetivo de producto para próximas Granadas:** Real Android/Windows volume and EQ behavior, audio-route limitations, updater, Developer Twin, permission and installed regression checks. Do not label output as physical dB without calibrated device evidence.

**Estado de esta entrada:** adopción del protocolo únicamente; no afirma nueva funcionalidad, tests completados, integración de código ni publicación. Todo release/producción exige autorización expresa. Conservar los PRs y pendientes previamente registrados.

# LouderMe — Project Audit Log

Permanent chronological log for decisions, changes, tests, findings, regressions, pending work, and current status.

## 2026-10-05 — Project initialization

### Change / finding
The project was defined as an Android-first general audio booster, not merely a system volume control.

### Product decision
The primary goal is to increase the phone's general audio output so low-volume media can be heard more loudly. User-facing quick controls include 100%, 125%, 150%, 175%, and 200%. Mixer/EQ and predefined mixes are core secondary features. Smart Boost remains experimental and disabled by default.

### Action completed
- Product name selected: **LouderMe**.
- GitHub repository created as `realmichelduarte/LouderMe`.
- Android package fixed as `com.realmichelduarte.louderme`.
- README, proprietary LICENSE, permanent project audit log, architecture notes, project protocol, and About specification prepared.
- Initial Jetpack Compose shell created with boost-level controls, Mixer/EQ entry point, Smart Boost Beta entry point, and About screen.
- Initial version set to `0.1.0`.

### Validation
- Repository naming and package identity reviewed for consistency.
- About reads the version from `BuildConfig.VERSION_NAME` rather than a hard-coded production version.
- No claim of working global amplification has been made.

### Pending
- Prove reliable global audio processing on the target Android/Samsung device.
- Determine the supported system-wide audio-effect path on the target Android version.
- Implement boost engine with limiter/protection.
- Connect 100–200% quick controls to the real audio engine.
- Implement fine boost control, Mixer/EQ, preset persistence, and preset library.
- Implement Smart Boost Beta only after the manual/global path is stable.
- Add automated tests and device validation checklist.
- Produce an installable APK after the audio engine reaches a testable milestone.

### Current status
Foundation release `v0.1.0` prepared. UI shell and project protocol are established; the core global audio engine remains unimplemented and unvalidated.

## 2026-10-05 — Initial release CI setup

### Change / finding
The first two automated release attempts failed during Android SDK environment setup before the app build started.

### Evidence
- Run 1 failed because `android-actions/setup-android@v3` attempted to install the obsolete SDK package `tools`.
- Run 2 failed because the runner's preinstalled `sdkmanager` executable was not exposed on `PATH`.

### Action completed
- Removed the failing `setup-android` dependency.
- Updated the workflow to call the runner's Android SDK manager through its explicit SDK path.
- Updated checkout and Java setup actions to current major versions where applicable.
- Kept release publication gated behind a successful APK build.

### Current status
CI workflow corrected and queued for another validation run. No release will be published unless the APK build succeeds.


## 2026-10-05 — AndroidX build fix

### Change / finding
The release workflow reached the actual Android build successfully, but Gradle stopped at `:app:checkDebugAarMetadata` because the project uses AndroidX dependencies while AndroidX support was not enabled in Gradle properties.

### Evidence
GitHub Actions reported: `android.useAndroidX` was not enabled while the runtime classpath contained AndroidX Compose, Activity, Lifecycle, and related dependencies.

### Action completed
- Added root `gradle.properties`.
- Enabled `android.useAndroidX=true`.
- Triggered a fresh `v0.1.0` validation build.

### Current status
Awaiting the new CI build. Release publication remains gated behind a successful APK build.


## 2026-10-05 — Foundation release v0.1.0 published

### Change / finding
After enabling AndroidX, the next validation build reached Kotlin compilation and reported inconsistent JVM targets: Java was targeting 1.8 while Kotlin was targeting 17.

### Action completed
- Added Java 17 source/target compatibility to the Android module.
- Added Kotlin JVM toolchain 17.
- Re-ran the complete GitHub Actions build.
- Android debug APK compiled successfully.
- Release asset was prepared and uploaded.
- GitHub release `v0.1.0` was published successfully.

### Validation / evidence
- GitHub Actions run: `37291824472`.
- `:app:assembleDebug`: successful.
- Release tag: `v0.1.0`.
- Release title: **LouderMe v0.1.0 — Foundation**.
- APK asset: `LouderMe-v0.1.0-debug.apk`.
- APK size: 28,042,227 bytes.
- APK SHA-256: `42b5e15ca3e7c5e4b0b7b7e7ed7b6ac13eb166b6bc6b224564269dae1ae1600a`.
- Release page: https://github.com/realmichelduarte/LouderMe/releases/tag/v0.1.0

### Current status
The LouderMe foundation now builds successfully and has an installable debug APK release. The global/system-wide amplification engine remains intentionally unimplemented and unvalidated; implementing and testing that engine is the next product milestone.


## 2026-10-05 — v0.1.1 infrastructure and real audio-engine candidate

### Audit finding
A cross-app audit found that updater work had left LouderMe internally inconsistent: build metadata was already 0.1.1, MainActivity expected updater-aware UI, but the Compose UI was still the 0.1.0 signature. The existing workflow also reported green after v0.1.0 existed because it skipped the actual Android build.

### Decisions
- Michel's Lab is now the umbrella product identity.
- Android package migrated before Play publication to `com.michelslab.louderme`.
- Current-commit build validation and release publication are separate CI gates.
- Google Play is the production automatic-update channel.
- Global audio uses session 0 only as an experimental compatibility path because Android deprecates global insert effects on session 0.

### Implementation prepared
- Michel's Lab native About with canonical portrait and official links.
- Google Play update status/actions.
- User-started special-use foreground service.
- LoudnessEnhancer session-0 engine with DynamicsProcessing fallback.
- 100–200% quick levels and fine slider connected to engine requests.
- Engine/output-route diagnostics.
- Unit tests for gain mapping.
- Privacy and Play-readiness documentation.
- New CI that always builds/tests HEAD and publishes only after validation.

### Validation boundary
No claim of reliable system-wide boost is permitted until a physical target-device A/B test confirms external-app audio changes.

### Next
Run branch CI, fix compilation/test issues until green, merge to main, publish v0.1.1, then perform S26 Ultra audio validation.


## 2026-10-05 — LouderMe v0.1.1 validated and published

### Validation
- Release-candidate branch commit: `119b3a4982c411f3304c60e3163129d233cb0dd9`.
- Branch CI run `37299633996`: **success**.
- Branch validation actually executed unit tests, Android compilation, APK package-ID verification, checksum preparation, and artifact upload.
- Squash merge to main: `aec0f7c38923c237f12429c16e8b994622565dd1`.
- Main CI/release run `37299949758`: **success**.
- Main build again executed the full current-HEAD validation before publication.

### Release evidence
- Tag: `v0.1.1`.
- Release: **LouderMe v0.1.1**.
- APK: `LouderMe-v0.1.1-debug.apk`.
- APK size: 28,932,073 bytes.
- APK SHA-256: `e57e9589dc2cae76efaa1c4f697ec3da5a7a917563f2b3edbedebaaddad3102a`.
- Checksum file published alongside the APK.
- Package verified by CI: `com.michelslab.louderme`.

### Current status
The app now has a compiled experimental global-audio compatibility engine and production-oriented update infrastructure. **System-wide amplification is not yet considered validated** because Android deprecates global insert effects on session 0 and the target Samsung device still needs an external-app A/B test.

### Next device test
Install v0.1.1 on the target Samsung phone, play the same Spotify/YouTube passage at a fixed system volume, compare 100% vs 150% vs 200%, and report the in-app engine status/diagnostic implementation. That evidence determines whether session 0 is genuinely useful on the device or a different architecture is required.

## 2026-10-05 — Infrastructure / cloud audit

Added `docs/INFRASTRUCTURE_AUDIT.md`.

LouderMe's core audio path remains fully local. No Supabase/Google backend is required for v0.1.1. The important infrastructure gates are physical audio validation, Play production delivery/update validation and later persistence of mixer/EQ presets. Cloud sync becomes relevant only if account-based preset/profile features are deliberately added.


## 2026-10-05 — Target-device validation and 250% range

### Device validation
Michel reported that LouderMe v0.1.1 audibly increases general/external-app audio on the target Samsung device using the session-0 compatibility engine.

This validates the current path for the intended device, not universally across Android hardware.

### Product decision
Extend manual boost from 200% to **250%**.

New quick levels:
- 225% = +7.04 dB target signal gain.
- 250% = +7.96 dB target signal gain.

### Technical clarification
The displayed dB value is **digital target signal gain**, derived from the amplitude ratio:

`G_dB = 20 log10(A2/A1)`

It is not a measurement or prediction of loudspeaker sound-pressure level (dB SPL). Acoustic output depends on the output device, amplifier/headroom, vendor DSP, limiter/compression behavior, source material, frequency response, and listening geometry.

### Implementation
- All internal boost clamps raised to 250%.
- Slider extended to 250%.
- 225% and 250% quick controls added.
- Quick controls reflowed into two rows.
- UI wording changed to "target signal gain".
- Unit tests extended through 250%.
- Version bumped to v0.1.2 / versionCode 3.

### Status
Pending CI validation and release publication.

## 2026-10-05 — Michel's Lab parent/child governance contract

Added the repository-level Michel's Lab governance declaration:

- `.michelslab/project.yml` identifies `realmichelduarte/Michel-Software-Standards` as the shared standards authority.
- `MICHELS_LAB_PROJECT.md` documents the human-readable reporting contract.
- App-specific implementation evidence remains in this repository.
- Reusable/cross-app decisions are promoted to the master standards repository.
- The master repository polls child status centrally; this repository receives no credential that can write to the master.
- Secret values remain prohibited from both repositories.


## 2026-10-05 — LouderMe v0.1.2 published

### Validation
- Release-candidate branch CI: `37304511063` — **success**.
- Main CI/release run: `37304856564` — **success**.
- Current-HEAD unit tests: passed.
- Android build: passed.
- Packaged application ID: `com.michelslab.louderme`.
- Release publication: passed.

### Release evidence
- Tag: `v0.1.2`.
- Release: **LouderMe v0.1.2**.
- APK: `LouderMe-v0.1.2-debug.apk`.
- APK size: 28,948,461 bytes.
- APK SHA-256: `5516c990541bf865189d8ae5be8f718d2edb278fca1bbaed277f559ca6c3e39a`.
- Checksum file published alongside the APK.

### Product state
The manual boost range now spans 100–250%.

The displayed dB figure is explicitly **target digital signal gain**, not a measurement of speaker/headphone sound-pressure level (dB SPL).

Target Samsung device evidence from v0.1.1 remains positive: Michel reported audible general/external-app amplification using the current session-0 engine path.

### Next
- evaluate high-gain quality at 225% and 250%;
- implement Mixer / EQ;
- add limiter/compression strategy for high-gain presets;
- continue Play Store production readiness.


## 2026-10-05 — v0.1.3 IG Cleaner visual family + real equalizer

### Request
LouderMe should visually resemble the latest IG Cleaner Pro and should already include the equalizer, updater and surrounding production infrastructure rather than being only a visual reskin.

### Source UI audit
The current IG Cleaner Pro visual system uses:
- near-black workspace background `#060910`;
- canvas/surfaces `#090E17`, `#0D1521`, `#111C2B`, `#162335`;
- cyan `#71D7FF`, blue `#5D9CFF`, gold `#EFBD62`;
- thin translucent borders;
- ~20 px rounded surfaces;
- compact monospace operational labels;
- command-bar / workspace / dashboard-card hierarchy.

### Visual implementation
LouderMe now translates that language into native Jetpack Compose:
- Audio Workspace command bar;
- Boost Center workspace header;
- large live-engine hero;
- quick boost cards;
- fine-tune panel;
- metric dashboard;
- integrated equalizer panel;
- engine diagnostics;
- Audio Lab next-module deck;
- matching About surface.

No WebView or copied HTML is used.

### Equalizer implementation
Added a real Android session-0 Equalizer path.

LouderMe exposes seven stable target bands:
60 / 150 / 400 / 1000 / 2500 / 6000 / 12000 Hz.

Because device Equalizer implementations can expose a different band count:
- each target frequency is mapped using Android's native band lookup;
- targets resolving to the same native band are grouped;
- requested gain is averaged for that native band;
- requests are clamped to the device-reported supported level range;
- native center-frequency mapping is surfaced in Diagnostics.

User-facing target EQ range: -10 to +10 dB.

Presets:
Flat, Bass, Deep Bass, Dialogue, Treble, Speaker, Headphones.

Manual adjustment creates Custom.

EQ settings persist locally and apply immediately while Global Boost is active or on the next service start.

### Updater
The existing Google Play updater remains intact and is now visible directly on Home:
- automatic availability checks;
- current status;
- Check action;
- Install action when available;
- About retains the same controls.

### Version
Bumped to v0.1.3 / versionCode 4.

### Validation boundary
The boost path is already audibly validated on the target Samsung device.

The equalizer is a real connected effect, but must still pass compile/tests and then audible target-device validation before its Samsung behavior is considered proven.

### Current status
Release candidate implementation prepared. Pending CI.


## 2026-10-05 — LouderMe v0.1.3 validated and published

### Validation
- Release-candidate commit: `1451fdbc1fa995b25f419e27cd0f85d5499784bd`.
- Branch CI run `37384205448`: **success**.
- Branch validation executed unit tests, Android compilation, package verification, APK/checksum generation and artifact upload.
- Squash merge to main: `987d4ab3193c67df3c216c13af244ce4f84c48e2`.
- Main CI/release run `37384489316`: **success**.
- Main validation again compiled/tested current HEAD before publication.

### Release evidence
- Tag: `v0.1.3`.
- Release: **LouderMe v0.1.3**.
- APK: `LouderMe-v0.1.3-debug.apk`.
- APK size: 29,112,349 bytes.
- APK SHA-256: `d34028c20423245b26626c6f2383cddbefc690063ba8c76a4b3deb36170fad90`.
- Checksum file published alongside the APK.

### Delivered
- IG Cleaner-inspired native Audio Workspace.
- Home-visible updater status/actions.
- Real session-0 Equalizer integrated with the foreground audio service.
- Seven LouderMe target EQ bands with device-native mapping.
- Flat, Bass, Deep Bass, Dialogue, Treble, Speaker and Headphones presets.
- Custom EQ mode.
- Local EQ persistence.
- EQ diagnostics.
- 100–250% boost preserved.

### Validation boundary
Boost remains audibly validated on the target Samsung device.

The new EQ compiled and is genuinely connected to Android's Equalizer API, but its audible system-wide behavior on the target Samsung device is still pending direct device validation.

### Next
Install v0.1.3 on the target Samsung, enable Global Boost, switch between Flat / Bass / Dialogue / Treble, confirm audible tonal changes, and inspect EQ Diagnostics for ATTACHED/DEGRADED/UNSUPPORTED plus the native band mapping.


## 2026-10-05 — v0.1.4 direct/sideload automatic updater

### Problem
The v0.1.3 updater only used Google Play In-App Updates. The APK currently installed directly from GitHub is not owned by Google Play, so it cannot use that production Play channel.

The private LouderMe source repository also cannot be queried anonymously from a shipped APK without embedding a private credential, which is prohibited.

### Architecture decision
Create two distribution flavors:
- `play` — Google Play updater; no APK-install permission.
- `sideload` — Michel's Lab direct updater.

The direct updater reads a public manifest from the existing public release infrastructure while the application source stays private.

### Direct updater implementation
The sideload channel now:
1. checks the public manifest automatically;
2. compares versionCode;
3. downloads a newer APK;
4. verifies SHA-256;
5. verifies package ID;
6. verifies candidate versionCode;
7. verifies that candidate and installed LouderMe share an accepted signing certificate;
8. requests Android's per-source install permission when necessary;
9. streams the verified APK through PackageInstaller;
10. lets Android present mandatory user confirmation.

### Play policy separation
`REQUEST_INSTALL_PACKAGES` exists only in `src/sideload/AndroidManifest.xml`.

The Play flavor does not request it.

### Signing finding
The v0.1.3 and earlier GitHub APKs were hosted-CI debug builds. A runner debug key is not an acceptable long-term update identity.

v0.1.4 therefore creates a one-time stable sideload signing key in a private CI bootstrap artifact. The key must be transferred into secure CI secrets and never committed.

Because the currently installed v0.1.3 has a different signing identity, migration to stable v0.1.4 requires one uninstall/reinstall. Future stable sideload builds can update in place.

### Public feed
Bootstrap feed created:
`realmichelduarte/michel-s-life-releases/louderme/latest.json`

No LouderMe source code or private token is exposed by this feed.

### Version
v0.1.4 / versionCode 5.

### Status
Implementation prepared on `release/v0.1.4`. Pending CI validation and stable signing bootstrap.


## 2026-10-05 — v0.1.4 release-Lint failure and Fragment fix

### Failure
GitHub Actions run `37388581098` failed during the real dual-flavor release build.

The failure was not hidden or bypassed. Android Lint reported `InvalidFragmentVersionForActivityResult` for the two `registerForActivityResult` calls in `MainActivity` while assembling the release target.

### Root cause
The release configuration did not have a sufficiently modern explicit AndroidX Fragment runtime available for ActivityResult's release-Lint contract.

### Fix
Added the current stable AndroidX Fragment KTX dependency:

`androidx.fragment:fragment-ktx:1.9.1`

No lint baseline, suppression, or fatal-check disabling was introduced.

### Status
A fresh v0.1.4 branch validation is required. The stable sideload signing bootstrap remains blocked until the full build succeeds.


## 2026-10-05 — v0.1.4 direct auto-update architecture

### Problem
The existing updater worked only for Google Play-owned installations. LouderMe is currently being tested through direct GitHub APK installation, so the user expected the APK build itself to discover and install newer versions.

The private LouderMe repository cannot be queried anonymously from a shipped APK without embedding a private GitHub credential, which is prohibited.

Older GitHub releases were also CI debug-signed. Hosted debug signing is not a permanent release identity, so Android cannot guarantee in-place updates across future runners.

### Architecture
LouderMe now has two explicit distribution flavors:

- `play` — Google Play In-App Updates; no `REQUEST_INSTALL_PACKAGES`.
- `sideload` — Michel's Lab Direct updater; includes `REQUEST_INSTALL_PACKAGES`.

The direct channel:
- reads a public update manifest from the Michel's Lab release hub;
- auto-downloads newer versions;
- verifies SHA-256;
- verifies package ID;
- verifies manifest/APK versionCode;
- verifies signing-certificate continuity;
- installs through Android PackageInstaller;
- handles the Android unknown-sources permission flow;
- records PackageInstaller results.

### Public/private boundary
Source remains private.

The public update feed and signed APKs live in `realmichelduarte/michel-s-life-releases` under the LouderMe channel.

No private repository token is shipped in LouderMe.

### Signing migration
v0.1.4 establishes a dedicated stable sideload signing key.

Because v0.1.3 and earlier were debug builds, the installed old build must be uninstalled once before installing the stable v0.1.4 baseline.

After that one-time migration, same-key direct releases can update in place.

### CI safety
- validation builds both Play and sideload flavors;
- CI explicitly asserts Play does not request `REQUEST_INSTALL_PACKAGES`;
- CI explicitly asserts sideload does;
- one-time signing-key bootstrap is gated behind an explicit `[bootstrap-signing]` commit;
- normal main releases require stable key secrets;
- public-feed publication requires a dedicated cross-repo token;
- the signing key is never committed to source.

### Current status
Code and CI architecture prepared. Pending final branch validation, one-time signing bootstrap, secret installation and public v0.1.4 baseline publication.


## 2026-10-06 — Stable sideload signer bootstrap validated

### Validation
- Bootstrap workflow run: `37392415939`.
- Current-HEAD Android validation: **success**.
- Play + sideload flavor builds/tests: **success**.
- Play permission audit: **success** — no `REQUEST_INSTALL_PACKAGES`.
- Sideload permission audit: **success** — `REQUEST_INSTALL_PACKAGES` present.
- Stable sideload signing bootstrap: **success**.
- Signed bootstrap artifact: `LouderMe-v0.1.4-stable-sideload`.
- Private signing handoff artifact: `LouderMe-sideload-signing-material-PRIVATE`.
- Private handoff expires 2026-10-13 and must be transferred to GitHub Actions secrets plus a secure offline backup.

### Stable signing identity
- Certificate DN: `CN=Michel's Lab, OU=Software, O=Michel's Lab, L=Saltillo, ST=Coahuila, C=MX`.
- Certificate SHA-256: `4a5bb9d9456a656821c3c1105854bda17e24273fd0d09e9495edd5b01e783aa3`.
- RSA key size: 4096 bits.
- APK signature scheme verified: v3.
- Signed v0.1.4 sideload APK size: 22,100,564 bytes.
- Signed APK SHA-256: `7eee11c065330d0064378172840cdb5aa067c17463332db8a6c6626e674f9d83`.

### Security boundary
The private key/password material is not committed to Git and must never be copied into app source, documentation, logs, chat, or the public update feed.

### Remaining infrastructure gate
The GitHub connector cannot write Actions Secrets. Before merging v0.1.4 to `main`, the private handoff values must be added to the LouderMe repository as Actions secrets, and a fine-grained cross-repository token must be added for publishing the public Michel's Lab release feed.

### Migration
v0.1.3 and older direct APKs were CI-debug signed. Android cannot update those in-place to the new stable signer.

One-time migration:
1. uninstall the old direct/debug LouderMe;
2. install the stable signed v0.1.4 sideload baseline;
3. from v0.1.5 onward, same-signer direct updates can install in place after Android confirmation.


## 2026-10-06 — v0.1.4 final direct-update channel validated and released

### Final validation

The permanent Michel's Lab Direct update path is now operational.

- Final release-candidate build/sign run: `37424013605` — **success**.
- Squash merge to `main`: `ad1f3284ea8e39552ae0711a48f995ea7976f2c3`.
- Final `main` build/sign/private-release run: `37424364775` — **success**.
- Public binary publisher run: `37423737829` — **success**.
- Play and sideload unit/build validation: passed.
- Play permission audit: passed — no `REQUEST_INSTALL_PACKAGES`.
- Sideload permission audit: passed — install permission present.
- Stable sideload signing: passed.
- Private signing vault refresh: passed.
- Private v0.1.4 release publication: passed.
- Public v0.1.4 binary release publication: passed.
- Public `latest.json` update: passed.

### Authoritative stable signer

The final canonical Michel's Lab Direct signing identity is:

- DN: `CN=Michel's Lab, OU=Software, O=Michel's Lab, L=Saltillo, ST=Coahuila, C=MX`.
- certificate SHA-256: `e0d497f4872c116632f040e51e08b7beb410f0a3df4d2b959d22fbd7bde48479`.
- RSA: 4096-bit.
- APK signature scheme: v3.

**Supersession note:** earlier v0.1.4 development/bootstrap entries that recorded certificate SHA `4a5bb9d9456a656821c3c1105854bda17e24273fd0d09e9495edd5b01e783aa3` and bootstrap APK SHA `7eee11c065330d0064378172840cdb5aa067c17463332db8a6c6626e674f9d83` are provisional historical evidence and are **not** the final release identity. The `e0d497...` certificate above is authoritative.

### Release evidence

Private source-repo release:
- tag: `v0.1.4`;
- APK: `LouderMe-v0.1.4-sideload.apk`;
- size: 22,100,564 bytes;
- APK SHA-256: `b2687abd2242265abe7322426a22ba7069e58aecfe228b2206d79151f89331df`.

Public Michel's Lab Direct release:
- tag: `louderme-v0.1.4`;
- APK: `LouderMe-v0.1.4-sideload.apk`;
- size: 22,100,564 bytes;
- APK SHA-256: `7c4231e718fba60a74df0717a68f0f5ff0b9273b79194de501ffc41b4386958a`.

The two whole-file hashes differ because they were independent builds. Both APKs were verified against the same final canonical signing certificate, which is the property Android requires for update continuity.

### Public feed

`realmichelduarte/michel-s-life-releases/louderme/latest.json` now advertises:

- package: `com.michelslab.louderme`;
- versionName: `0.1.4`;
- versionCode: `5`;
- public APK URL;
- SHA-256 `7c4231e718fba60a74df0717a68f0f5ff0b9273b79194de501ffc41b4386958a`.

The LouderMe APK does not contain a private GitHub token.

### Signing continuity

Normal CI now preserves one stable signing identity.

The workflow prefers valid GitHub Actions signing Secrets but can recover from missing/stale Secrets through a private Actions signing-vault artifact. The vault is refreshed after successful signing and by a scheduled monthly run.

The stable signer is not regenerated during normal releases.

### Migration requirement

v0.1.3 and older direct builds are debug-signed and cannot update in place to the permanent signer.

Exactly one migration reinstall is required:

1. uninstall the old debug-signed LouderMe;
2. install the stable v0.1.4 Michel's Lab Direct APK;
3. from v0.1.5 onward, LouderMe can automatically discover/download/verify newer direct releases and Android can accept them as same-signer updates after the required system confirmation.

### Status

**v0.1.4 is released and the Michel's Lab Direct update channel is operational.**

No additional manual GitHub browsing should be necessary for normal same-signer sideload updates after the one-time v0.1.4 migration.


## 2026-10-06 — v0.1.5 high-gain peak protection candidate

### Goal
Improve quality and overload handling at 225–250% without replacing the Samsung-validated LoudnessEnhancer path.

### Platform finding
Android's LoudnessEnhancer already compresses samples that would otherwise exceed the platform sample range. DynamicsProcessing exposes a dedicated Limiter stage intended to protect the signal from overloading and distortion.

### Implementation
- Kept LoudnessEnhancer as the primary session-0 engine.
- Added `PeakProtectionPolicy` for the DynamicsProcessing fallback.
- Explicit limiter begins at 175% and becomes progressively stronger at 200%, 225% and 250%.
- Limiter configuration failure is non-fatal; the fallback continues and reports the condition in diagnostics.
- Added unit tests for policy thresholds, progression and supported-range clamping.
- Bumped candidate version to v0.1.5 / versionCode 6.

### Validation boundary
Code is prepared on `release/v0.1.5`. CI must pass before merge or release. Real-device listening remains required to judge tonal quality and audible limiting behavior.

### Current status
Release candidate prepared; pending CI.


## 2026-10-06 — Android status-bar collision fix

### Finding
A physical target-device screenshot showed the custom LouderMe Home command bar occupying the Android status-bar region. The LM mark, product title and About action visually collided with the clock, media/notification indicators and system icons. The About screen used the same unsafe custom-top-bar pattern.

### Root cause
The app intentionally renders edge-to-edge on modern Android, but its custom Compose top bars did not apply system safe-drawing insets. Material 3 `Scaffold` does not automatically make arbitrary custom top-bar content respect the status-bar/cutout inset.

### Action completed
- Applied `WindowInsets.safeDrawing` to the foreground content of the Home command bar.
- Limited the inset application to Top + Horizontal sides so the decorative bar background can remain edge-to-edge without adding irrelevant bottom navigation padding.
- Applied the same correction to the About top bar.
- Preserved the existing layout proportions and Michel's Lab visual design.
- Did not use a device-specific fixed dp/pixel workaround.

### Validation
- Source-level review confirms both custom top bars now consume safe-drawing top/horizontal insets before their ordinary visual padding.
- Android compilation/CI is the next automated gate.
- Final visual confirmation remains a physical-device check because the original defect was device-rendered.

### Current status
Implementation is on `main` in commit `ed524ce1fb5ba97499fe53229781a1f5cb2a0fb1`. Pending CI result and on-device screenshot confirmation.

## 2026-10-06 — GitHub Copilot agent delegation

Added repository-level Copilot instructions and custom App Maintainer, QA Regression and Release Manager agents. The contracts preserve Play/sideload separation, stable direct-update signing, SHA/package/version/signing checks, correct gain-vs-dB-SPL semantics, EQ mapping transparency, Android safe-area rules and explicit target-device validation gates.

Purpose: delegate bounded implementation, regression checks and release preparation to repository agents so cross-project ChatGPT work can focus on product decisions and coordination.

No audio behavior, version, signing material or release artifact changed in this infrastructure-only update.

## 2026-10-06 — ChatGPT-ready task intake

Added `.github/ISSUE_TEMPLATE/chatgpt-task.yml` so new implementation/audit tasks can capture the desired outcome, evidence, scope, acceptance criteria, required validation and release permission up front.

Purpose: reduce repeated context reconstruction in future ChatGPT sessions and make repository work resumable from a bounded GitHub Issue without changing product behavior.
\n

## 2026-10-06 — Official LouderMe product identity integration

### Source of truth
Consumed the official LouderMe branding from `realmichelduarte/Michel-Software-Standards`:
- approved concept: **Option 4 — flowing waveform**;
- `shared-assets/product-logos/louderme/official-app-icon.svg`;
- `shared-assets/product-logos/louderme/official-mark.svg`;
- `shared-assets/product-logos/louderme/official-lockup.svg`.

The canonical SVGs are copied into `app/src/main/assets/branding/louderme/` for provenance. Android runtime assets are local platform derivatives; the app does not hotlink the private standards repository.

### Implementation
- Added official launcher and round-launcher identity.
- Added adaptive Android launcher foreground/background assets.
- Added official branded launch/splash treatment.
- Replaced the temporary `LM` command-bar placeholder with the official waveform mark.
- Added the official waveform/wordmark/tagline treatment to the About hero.
- Preserved the existing IG Cleaner-family LouderMe layout and colors outside the requested branding surfaces.
- No audio, updater, permission, signing, distribution or cloud behavior was changed.
- No version bump or release publication was performed as part of this branding-only implementation.

### Validation
Pending pull-request CI for Android resource compilation, both distribution flavors, package IDs and permissions.

### Current status
Official LouderMe identity is implemented on the branding branch and awaiting CI validation before merge.


### Branding validation evidence — 2026-10-06
- PR #9 merged to `main` as `8b1aa2ff4efabbcbdc0b5db063cec0df4ae91898`.
- First PR CI run `37437629602` failed during Android resource linking because a literal color was incorrectly used as a layer-list `drawable` reference in `louderme_launch_background.xml`.
- Corrected the splash background to use an embedded shape/solid drawable.
- Second PR CI run `37437798285`: **success**.
- Unit tests: passed.
- Play debug build: passed.
- Sideload debug/release builds: passed.
- Package-ID and Play/sideload permission separation checks: passed.
- Validation artifacts uploaded successfully.
- No product version bump was made for this branding integration.


## 2026-10-06 — v0.1.6 stable branding release candidate

### Release authorization
Michel explicitly authorized a **stable release**, not a prerelease.

### Scope
v0.1.6 packages the already-merged official LouderMe branding:
- Option 4 — flowing waveform;
- official launcher/round launcher;
- Android adaptive icon;
- branded launch/splash;
- official command-bar mark;
- official About waveform/wordmark/tagline treatment.

### Version
- versionName: `0.1.6`
- versionCode: `7`

### Preserved behavior
No change to:
- 100–250% boost behavior;
- LoudnessEnhancer/DynamicsProcessing engine selection;
- EQ mapping or presets;
- updater verification;
- stable sideload signer;
- Play/sideload permission separation;
- local privacy behavior.

### Validation / release gate
The release branch must pass full Android CI. After merge to `main`, the stable signing job and private release publication must succeed. The signed artifact must then be propagated to the public Michel's Lab Direct release repository and `louderme/latest.json` must advertise versionCode 7 / versionName 0.1.6.

### Current status
Release candidate prepared; pending CI.


## 2026-10-06 — LouderMe v0.1.6 stable release published

### Authorization
Michel explicitly requested a **release**, not a prerelease.

### Validation
- Release PR: #10.
- Release-candidate CI run: `37497219727` — **success**.
- Merge to `main`: `1e8c29a99ce402fe24e2bdeba7dc4180771d0ff8`.
- Main build/sign/release run: `37497675432` — **success**.
- Unit tests: passed.
- Play build: passed.
- Sideload build: passed.
- Package ID verification: passed.
- Play/sideload permission separation: passed.
- Stable Michel's Lab Direct signing: passed.
- Private release publication: passed.
- Public publisher run: `37498269151` — **success**.
- Transfer-staging cleanup run: `37498345236` — correctly **skipped** by the cleanup guard.

### Release evidence
Private source release:
- tag: `v0.1.6`;
- release type: stable, not prerelease;
- APK: `LouderMe-v0.1.6-sideload.apk`;
- APK size: 22,130,370 bytes;
- APK SHA-256: `b0b0165b2b7b967e090083ae0b681d3bf2591eafbc8b9277129fc27cafc3a6e5`.

Public Michel's Lab Direct release:
- tag: `louderme-v0.1.6`;
- release type: stable, not prerelease;
- APK: `LouderMe-v0.1.6-sideload.apk`;
- APK size: 22,130,370 bytes;
- APK SHA-256: `b0b0165b2b7b967e090083ae0b681d3bf2591eafbc8b9277129fc27cafc3a6e5`.

### Public updater feed
`louderme/latest.json` now advertises:
- appId: `com.michelslab.louderme`;
- channel: `sideload`;
- versionName: `0.1.6`;
- versionCode: `7`;
- APK URL: public `louderme-v0.1.6` asset;
- SHA-256: `b0b0165b2b7b967e090083ae0b681d3bf2591eafbc8b9277129fc27cafc3a6e5`.

### Delivered branding
v0.1.6 is the first stable LouderMe release carrying the official Michel's Lab **Option 4 — flowing waveform** identity across launcher, adaptive icon, splash, command bar and About.

### Current status
**LouderMe v0.1.6 is fully released on the stable direct channel and discoverable by the in-app sideload updater.**


## 2026-10-06 — Cross-device startup + native Windows desktop foundation

### User request
- LouderMe Android and LouderMe Desktop must both offer opt-in startup with the device.
- LouderMe Desktop must be a real installable Windows application, not an HTML file.

### Android implementation
- Added an opt-in **Start with phone** preference.
- Added `RECEIVE_BOOT_COMPLETED`.
- Added `BootCompletedReceiver`.
- On Android boot, LouderMe resumes the previously active boost only when:
  - the user enabled start-on-boot;
  - boost was active before shutdown/reboot;
  - notification permission is available where Android requires it.
- The receiver starts the existing foreground audio service instead of attempting to force-open an Activity.
- Startup remains disabled by default.
- Manufacturer/OS background-start restrictions remain an Android platform boundary.

### Windows Desktop foundation
Created `desktop/` as a native Windows product surface:
- .NET 10 WinForms native application;
- NAudio 3.1.0 stable package for Windows Core Audio endpoint access;
- no browser/WebView desktop UI;
- default playback-device detection;
- real Windows master-volume control;
- mute control;
- native **Start LouderMe with Windows** setting via `HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run`;
- Inno Setup installer with optional startup and desktop-shortcut tasks;
- self-contained single-file portable EXE build;
- official LouderMe icon generated from the canonical Option 4 SVG;
- SHA-256 checksums for portable EXE and installer.

### Accuracy boundary
The current Desktop milestone does **not** claim system-wide gain above the normal Windows endpoint maximum. Windows master volume is 0–100. A true >100% system-wide boost needs a separately validated audio-processing path; the UI explicitly says so rather than relabeling endpoint volume as 250%.

### Versioning
- Android remains v0.1.6 / versionCode 7 on this feature branch.
- Desktop starts as v0.1.0.
- No release publication is authorized by this feature implementation.

### Validation
- Desktop Windows CI is required to prove .NET restore/build, self-contained EXE packaging, icon generation, Inno Setup installer creation and checksums.
- Android PR CI is required to prove the boot receiver/UI integration compiles in both Play and sideload flavors.
- Actual reboot/sign-in behavior remains a physical-device / Windows-session validation item.


### Final validation / merge evidence — 2026-10-06
- PR #12 merged to `main` as `8ef1e49ee40fd4ea565de31c4df9fc5bf5c16b27`.
- Android PR CI run `37512825591`: **success**.
  - Play + sideload tests/builds passed.
  - package IDs and permission split passed.
  - Android validation artifacts uploaded.
- Desktop PR CI run `37512825617`: **success**.
  - .NET 10 restore/build passed.
  - official Windows icon generation passed.
  - self-contained portable EXE publication passed.
  - native startup integration checks passed.
  - Inno Setup installer build passed.
  - portable + installer SHA-256 generation passed.
  - Windows artifact upload passed.
- Earlier desktop branch run `37512672065`: **success**, artifact `LouderMe-Desktop-v0.1.0`.
- Merge commit intentionally includes `[skip ci]` so this feature merge does not mutate or republish the already released Android v0.1.6 artifacts.
- No Desktop release has been published yet.


## 2026-10-06 — Windows Desktop real 100–250% system-wide boost

### Goal
Replace the Desktop placeholder boundary with a real Windows processing path for gain above the normal 0–100 endpoint volume range.

### Architecture decision
Windows endpoint master volume remains a separate 0–100 control through Core Audio.

LouderMe **Global Boost** now targets the Windows system-effects/APO path through Equalizer APO 1.4.2:
- 100–250% is converted with `20 * log10(percent / 100)`;
- 100% = 0.00 dB;
- 150% = +3.52 dB;
- 200% = +6.02 dB;
- 250% = +7.96 dB.

This is real post-mix digital gain, not a relabeled Windows volume slider and not an acoustic dB SPL claim.

### Equalizer
Desktop now exposes the same seven stable product-facing bands as Android:
- 60 Hz;
- 150 Hz;
- 400 Hz;
- 1 kHz;
- 2.5 kHz;
- 6 kHz;
- 12 kHz.

Presets: Flat, Bass, Deep Bass, Dialogue, Treble, Speaker, Headphones and Custom.

### Configuration safety
- LouderMe writes only `LouderMe.txt`.
- It adds one `Include: LouderMe.txt` entry to Equalizer APO's main config.
- It creates `config.txt.louderme.bak` before the first main-config modification.
- The managed file explicitly resets `Device: all`, `Stage: post-mix` and `Channel: all` so inherited configuration state does not accidentally scope LouderMe to an unrelated device/channel.
- Existing user Equalizer APO filters are preserved.

### Third-party engine
- Supported engine: Equalizer APO 1.4.2 x64.
- LouderMe does not redistribute the installer.
- The UI opens the official SourceForge download page.
- Official x64 SHA-256 recorded in UI/docs: `7403be7427bbe1936a40dded082829b6e217fc4f5990fee5cba501f0ae055afa`.
- The user selects/attaches the intended playback endpoint in Equalizer APO Configurator.

### Compatibility / audio-quality boundary
- ASIO and WASAPI exclusive-mode streams can bypass Windows APO effects.
- Positive preamp consumes digital headroom; high gain can cause downstream Windows limiting/compression on loud material.
- Repository CI cannot prove endpoint attachment or audible quality.
- Physical Windows validation is still required at 100/150/200/250% and with each important output route.

### Privacy
Processing remains local. No account, telemetry, cloud service, audio upload or new secret was added.

### Version / release
Desktop remains v0.1.0 during this implementation. No Desktop release is published by this change unless separately authorized.


### Final Windows global-boost validation — 2026-10-06
- PR #13: **merged**.
- Merge commit: `443c8cd09af593bd15d9dc7d46d2cd43b8044a18`.
- Desktop PR CI run `37515489882`: **success**.
  - .NET 10 native build passed.
  - real-global-boost source contract passed.
  - 100–250% gain formula contract passed.
  - APO managed configuration contract passed.
  - portable self-contained EXE passed.
  - Inno Setup installer passed.
  - EXE/installer checksums passed.
  - Windows artifact upload passed.
- Android regression CI run `37515490245`: **success**.
  - unit/build validation passed;
  - Play and sideload builds passed;
  - package ID and permission separation passed.
- Additional branch Windows run `37515460340`: **success**.
- Merge used `[skip ci]` intentionally to avoid re-running the already released Android v0.1.6 publication path for a Desktop-only feature.
- Desktop version remains v0.1.0 and is **not yet released**.
- Physical Windows endpoint/APO attachment and audible 100/150/200/250% validation remain required before claiming hardware-level validation.


## 2026-10-06 — LouderMe Desktop v0.1.0 stable release candidate

### Authorization
Michel explicitly authorized publication of the first LouderMe Desktop release.

### Release
- product: LouderMe Desktop;
- version: `0.1.0`;
- channel: stable;
- release type: normal release, not prerelease;
- source tag: `desktop-v0.1.0`;
- public distribution tag: `louderme-desktop-v0.1.0`.

### Planned assets
- `LouderMe-Setup-v0.1.0.exe`;
- `LouderMe-Setup-v0.1.0.exe.sha256`;
- `LouderMe-v0.1.0.exe`;
- `LouderMe-v0.1.0.exe.sha256`.

### Release gate
Publication requires a build from the exact merged `main` commit:
- .NET 10 restore/build;
- real 100–250% global-boost contract;
- Equalizer APO managed-config contract;
- self-contained portable EXE;
- Inno Setup installer;
- SHA-256 files.

### Distribution
Public Windows binaries will be published in `realmichelduarte/michel-s-life-releases` under a Desktop-specific tag/feed, separate from LouderMe Android.

### Known release boundary
- Equalizer APO 1.4.2 x64 remains a local prerequisite for system-wide boost above 100%.
- Physical Windows/APO audible validation is still pending.
- Windows Authenticode publisher signing is not configured for v0.1.0; published SHA-256 files verify file integrity, but SmartScreen may warn.

### Current status
Stable release candidate prepared; pending PR CI, merge-to-main release build, public transfer verification and final publication.


## 2026-10-06 — LouderMe Desktop v0.1.0 stable release published

### Authorization
Michel explicitly authorized publication of the first LouderMe Desktop stable release.

### Source release
- tag: `desktop-v0.1.0`;
- release type: stable, not prerelease;
- target commit: `dbd775e5fc492a12dbfbb2bbcd931a9bd397a958`;
- release workflow run: `37519498262` — **success**;
- Desktop build workflow run: `37519498307` — **success**;
- Android regression workflow run: `37519498193` — **success**.

Assets:
- `LouderMe-Setup-v0.1.0.exe` — 36,163,803 bytes — SHA-256 `958a4e9545e20b7654b10331683958d9c8cd71ae64a1ef7b1492f2c1225a4a0f`;
- `LouderMe-v0.1.0.exe` — 118,431,673 bytes — SHA-256 `0e1832b282c5daa3c45e828ba5dcdab53dea3326b03a62c80a4422efccf499a8`;
- matching checksum files published.

### Public Michel's Lab Windows channel
Public release:
- repository: `realmichelduarte/michel-s-life-releases`;
- tag: `louderme-desktop-v0.1.0`;
- release type: stable, not prerelease;
- publisher workflow run: `37519908247` — **success**.

Public feed:
- `louderme-desktop/latest.json`;
- channel: `stable`;
- platform: `windows-x64`;
- versionName: `0.1.0`;
- installer SHA-256: `958a4e9545e20b7654b10331683958d9c8cd71ae64a1ef7b1492f2c1225a4a0f`;
- portable SHA-256: `0e1832b282c5daa3c45e828ba5dcdab53dea3326b03a62c80a4422efccf499a8`.

Transfer staging was removed after publication.

### Release contents
- native .NET 10 WinForms app;
- official LouderMe identity;
- Windows endpoint device/volume/mute control;
- opt-in Start LouderMe with Windows;
- real APO-backed Global Boost 100–250%;
- 7-band EQ and presets;
- Inno Setup installer;
- self-contained portable EXE;
- SHA-256 integrity files.

### Known release boundary
- Equalizer APO 1.4.2 x64 is required for system-wide gain above 100%;
- physical Windows endpoint/APO audible validation remains pending;
- Windows Authenticode publisher signing is not configured for v0.1.0, so SmartScreen can warn even when hashes match.

### Current status
**LouderMe Desktop v0.1.0 is fully published on the stable public Windows channel.**

## 2026-10-06 — Intelligent Michel's Lab brand-adoption guidance

Repository instructions now explicitly route logo, launcher, splash/startup and About work through the Michel-Software-Standards Product Identity Standard and Brand Adoption Playbook.

The required interpretation is structural integration rather than sticker placement: replace active legacy identity, adapt canonical geometry to the existing product design language, preserve unrelated behavior, validate the build, and keep release publication separate unless explicitly authorized.



## 2026-10-06 — Complete cross-platform LouderMe brand integration

### Audit trigger
Michel requested a direct audit of what still remained to implement in the real LouderMe product, especially branding.

The audit found that initial official-logo adoption was real but the newer Michel's Lab integrated-branding contract was not yet fully satisfied.

### Key findings
Android already had:
- official launcher/adaptive icon;
- official branded splash;
- official LouderMe command-bar mark;
- official LouderMe About hero.

But Android still had:
- a legacy Michel Duarte portrait instead of the current canonical portrait;
- text-only social rows plus arrow;
- no Facebook row from the canonical developer profile;
- Michel's Lab referenced only as text rather than its official parent-brand mark/lockup;
- mixed tagline language;
- mostly generic Boost/EQ visual feedback rather than waveform-derived product language.

Windows Desktop still had:
- official executable icon but a text-only in-app header;
- no branded startup/splash surface;
- a plain MessageBox About;
- no canonical portrait / Michel's Lab parent-brand asset in About;
- no canonical social hierarchy;
- no in-app stable updater despite the public Desktop feed already existing;
- little waveform-derived visual language inside Boost/EQ.

### Canonical asset reconciliation
Vendored the current master assets from `realmichelduarte/Michel-Software-Standards`:
- canonical Michel Duarte portrait blob: `be4d18572bec28d53783cd4db05cb6cd289a7916`;
- Michel's Lab mark blob: `f205c15c3b6bd7fe676ced83fd1ea2ae24c25586`;
- Michel's Lab lockup blob: `7819ef5c7d1a5c338c67c9bbd517e5448724a5cf`.

The Android portrait previously in use was legacy blob `1594e609850dd1632ede85306bc9d7fc719a3bff` and was replaced.

### Android implementation
- Added local canonical developer-profile constants sourced from the master profile.
- About now uses the canonical Michel Duarte portrait.
- Added official Michel's Lab lockup to the author/studio block.
- Social order is now Instagram → Facebook → LinkedIn → GitHub → Email.
- Social entries use native recognizable glyphs plus visible network names.
- Reconciled About tagline to the official `SOUND THAT LIFTS YOU` identity.
- Product version is visible in the product hero.
- Added canonical-waveform visual feedback to Global Boost.
- Added waveform-derived EQ curve visualization.
- Preserved existing audio/update/startup behavior.

### Windows Desktop implementation
- Added exact canonical-waveform geometry as a native GDI+ control.
- Replaced the text-only top identity with LouderMe waveform + product name + official tagline.
- Added waveform-derived live boost visualization.
- Added EQ curve visualization derived from the same audio/waveform language.
- Added a native branded startup splash.
- Added a dedicated native About experience replacing the MessageBox.
- Desktop About now includes:
  - product-first LouderMe identity;
  - build-derived Desktop version;
  - canonical Michel Duarte portrait;
  - official Michel's Lab lockup;
  - About the Author section;
  - Instagram / Facebook / LinkedIn / GitHub / Email rows with native recognizable glyphs + visible names;
  - privacy/legal copy;
  - Equalizer APO third-party notice;
  - explicit Authenticode/SmartScreen state.
- Embedded the canonical portrait and Michel's Lab brand assets inside the Windows executable.
- Aligned Inno Setup publisher/support/update metadata with Michel's Lab.

### Desktop stable updater
Connected the already-established public Windows stable feed:
`louderme-desktop/latest.json`.

Updater behavior:
1. compare running product version with the public stable manifest;
2. expose installation only for a newer version;
3. download the public installer;
4. verify the manifest SHA-256;
5. only then ask Windows to launch the verified installer.

No silent update execution was added.

### Authenticode boundary
This branding/product pass does **not** claim Authenticode signing.
No Windows publisher certificate currently exists in the repository release path.
The UI/About explicitly preserves the accurate state: SHA-256 integrity is supported; SmartScreen can still warn.

### CI hardening
Android CI now checks:
- canonical portrait Git blob;
- canonical Michel's Lab mark/lockup Git blobs;
- Facebook presence;
- parent-brand lockup presence;
- official tagline;
- waveform Boost/EQ components.

Desktop CI now checks:
- canonical author/studio asset blobs;
- dedicated About surface;
- full social hierarchy;
- branded splash;
- waveform UI control;
- stable updater feed and SHA-256 verification contract.

The Desktop release workflow is also protected by the same branding/updater contract.

### Intermediate Desktop CI failures
Several branch pushes failed while the new native Windows surfaces were being assembled. These were not treated as release evidence.
Observed/fixed issues included:
- About color field colliding with `Form.Text`;
- invalid null-coalescing `Process.Start` statement;
- WinForms designer-serialization diagnostics on runtime-only custom-control properties;
- embedded-image lifetime handling.

A final green current-HEAD run is required before merge.

### Release discipline
- Android remains v0.1.6 / versionCode 7.
- Desktop remains v0.1.0 in source.
- No new release/version bump is authorized by this branding implementation.
- A future release must bump to a new product version and cannot overwrite the already-published Desktop v0.1.0 release.


### Final integrated-branding validation / merge — 2026-10-06
- PR #17 **merged**.
- Merge commit: `ab0b127c3b27ba640724e0abb5125db7195a1d49`.
- Final Desktop PR CI run `37540074990`: **success**.
  - native .NET build passed;
  - canonical asset/About/splash/updater contract passed;
  - portable EXE passed;
  - installer passed;
  - SHA-256 generation passed;
  - artifact upload passed.
- Final Android PR CI run `37540075001`: **success**.
  - canonical branding contract passed;
  - Play + Direct unit/build validation passed;
  - package IDs and permission split passed;
  - validation artifacts uploaded.
- Android intermediate AAPT2 failure was traced to compiling the canonical Michel's Lab PNG from `res/drawable`.
  - Resolution: preserve the exact canonical PNG bytes under `app/src/main/assets/branding/michels-lab/` and decode them natively from Compose.
  - This keeps the master asset unchanged while avoiding AAPT2 raster compilation.
- Desktop release workflow trigger was hardened so editing the release workflow cannot republish an already-released version; stable publication requires an explicit `desktop/releases/vX.Y.Z.md` release note or manual dispatch.
- Merge used `[skip ci]` intentionally because this product/branding change is **not** a release and must not republish Android v0.1.6 or Desktop v0.1.0.

### Current product state after merge
- Android source: integrated LouderMe + Michel's Lab branding complete under the current contract.
- Desktop source: integrated branding, native About/splash, waveform-derived UI and verified stable-feed updater implemented.
- Existing public binaries remain unchanged:
  - Android stable: v0.1.6;
  - Desktop stable: v0.1.0.
- A new Desktop/Android release requires separate explicit authorization and a new version; the already-published Desktop v0.1.0 must not be overwritten.
- Windows Authenticode remains unimplemented because no publisher certificate has been configured.


## 2026-10-06 — Agent contracts reconciled with dual-platform product state

After LouderMe branding/Desktop work landed, the repository-local agent prompts still described LouderMe primarily as Android-only.

Updated the local contract surfaces to current product truth:
- `AGENTS.md` now treats LouderMe as Android + native Windows Desktop;
- App Maintainer covers Compose/Gradle and .NET/APO/Inno Setup/updater work;
- QA Regression covers Windows endpoint/APO/config/installer/feed/SmartScreen boundaries in addition to Android;
- Release Manager covers Android Play/Direct plus Desktop source/public tags, checksums, public feed and Authenticode truthfulness;
- Copilot instructions now preserve both Android and Windows engine/update boundaries;
- release wording is stable-by-default when Michel explicitly says "release" and does not request prerelease/beta/RC.

The canonical Michel's Lab managed contract block was preserved unchanged.

No product code, version metadata, release artifact or public feed was changed by this agent-contract synchronization.


## 2026-10-06 — Android v0.1.7 + Desktop v0.1.1 stable release candidate

### Authorization
Michel explicitly authorized publication of the next LouderMe release after the integrated branding implementation.

### Versions
- Android: `0.1.7` / versionCode `8`.
- Windows Desktop: `0.1.1`.
- Release type: **stable**, not prerelease.

### Included Android changes
- integrated About/product branding;
- current canonical Michel Duarte portrait;
- official Michel's Lab parent-brand lockup;
- canonical social rows including Facebook;
- waveform-derived Boost/EQ visual language;
- opt-in Start with phone;
- existing audio engine, EQ, Play/Direct updater and stable signing preserved.

### Included Desktop changes
- native LouderMe waveform header and branded splash;
- dedicated About surface with canonical author/studio/social hierarchy;
- waveform-derived Boost/EQ visuals;
- stable-feed in-app updater with installer SHA-256 verification;
- existing APO-backed Global Boost, EQ, startup and installer behavior preserved.

### Release gates
Candidate must pass PR validation before merge:
- Android current-commit unit/build validation for Play + Direct;
- Android branding identity contract;
- package ID and permission split;
- Desktop native .NET build;
- Desktop branding/About/splash/updater contract;
- APO boost contract;
- portable EXE + Inno Setup installer + checksums.

### Publication plan
After green PR merge to `main`:
- Android workflow publishes private source tag `v0.1.7` and stable-signed APK.
- Desktop workflow publishes private source tag `desktop-v0.1.1`.
- validated artifacts are transferred to the public Michel's Lab release repo;
- public tags become `louderme-v0.1.7` and `louderme-desktop-v0.1.1`;
- public feeds `louderme/latest.json` and `louderme-desktop/latest.json` are advanced only after checksum verification.

### Known boundaries
- Android audible high-gain/EQ and Play production delivery remain device/store validation items.
- Windows APO endpoint/audible validation remains a physical-machine item.
- Windows Authenticode publisher signing remains unconfigured.


## 2026-10-06 — Android v0.1.7 + Desktop v0.1.1 stable releases published

### Authorization
Michel explicitly authorized publication. Per repository release policy, both releases are **stable normal releases**, not prereleases.

### Release source
- PR #18 merged to `main`.
- Release target commit: `da196b542a3f2e0cd196120006c2d40c40ff6ae5`.
- Android version: `0.1.7` / versionCode `8`.
- Desktop version: `0.1.1`.

### Candidate validation
- Android PR CI run `37544585036`: **success**.
  - branding identity contract passed;
  - Play + Direct unit/build validation passed;
  - package ID and permission separation passed;
  - validation artifacts uploaded.
- Desktop PR CI run `37544585024`: **success**.
  - native .NET build passed;
  - real-global-boost contract passed;
  - portable EXE passed;
  - Inno Setup installer passed;
  - checksums passed.

### Android source release
- Main Android release run `37544958547`: **success**.
- Build and validate: success.
- Stable Michel's Lab Direct signing: success.
- Private source release publication: success.
- Tag: `v0.1.7`.
- Release type: stable / `prerelease=false`.
- APK: `LouderMe-v0.1.7-sideload.apk`.
- APK size: 22,118,266 bytes.
- APK SHA-256: `ec61f53a8e80fa5f9b5cbda944ef4fa27b99a299508425981e24f6ef659d9df9`.

### Android public Direct channel
- Public publisher run `37545535455`: **success**.
- Public tag: `louderme-v0.1.7`.
- Release type: stable / not prerelease.
- Public APK SHA-256: `ec61f53a8e80fa5f9b5cbda944ef4fa27b99a299508425981e24f6ef659d9df9`.
- `louderme/latest.json` now advertises:
  - versionName `0.1.7`;
  - versionCode `8`;
  - the v0.1.7 public APK URL;
  - the matching SHA-256.
- Transfer staging cleanup run `37545641762`: **skipped as intended** by the cleanup guard.

### Desktop source release
- Desktop release workflow run `37544958566`: **success**.
- Independent Windows build run `37544958503`: **success**.
- Tag: `desktop-v0.1.1`.
- Release type: stable / `prerelease=false`.
- Installer: `LouderMe-Setup-v0.1.1.exe`.
  - size: 36,206,793 bytes;
  - SHA-256: `6175aef2f06c8563ccd0273acc9204f376d46112c2ec5008b6012e56d18dcb38`.
- Portable: `LouderMe-v0.1.1.exe`.
  - size: 118,505,401 bytes;
  - SHA-256: `733c1a2b270cc0e3737763eb0a71715edbdc90baca3736f6e27a1fe02196ed53`.

### Desktop public channel
- Public publisher run `37545285435`: **success**.
- Public tag: `louderme-desktop-v0.1.1`.
- Release type: stable / not prerelease.
- Public hashes match the private source release:
  - installer: `6175aef2f06c8563ccd0273acc9204f376d46112c2ec5008b6012e56d18dcb38`;
  - portable: `733c1a2b270cc0e3737763eb0a71715edbdc90baca3736f6e27a1fe02196ed53`.
- `louderme-desktop/latest.json` now advertises stable `0.1.1` with installer + portable URLs and matching SHA-256 values.
- Transfer staging cleanup run `37545431086`: **skipped as intended** by the cleanup guard.

### Delivered product changes
Android v0.1.7:
- complete integrated LouderMe / Michel's Lab branding;
- current canonical Michel Duarte portrait;
- official Michel's Lab lockup;
- complete canonical social hierarchy including Facebook;
- waveform-derived Boost/EQ visuals;
- opt-in Start with phone;
- existing 100–250% boost, EQ, Play/Direct split and updater preserved.

Desktop v0.1.1:
- native LouderMe waveform header and branded splash;
- dedicated About hierarchy;
- canonical author/studio/social identity;
- waveform-derived Boost/EQ visuals;
- stable-channel in-app updater with SHA-256 installer verification;
- existing APO boost, EQ, Start with Windows and installer behavior preserved.

### Known release boundaries
- Android audible high-gain/EQ quality and Google Play production delivery remain device/store validation items.
- Windows APO endpoint attachment/audible behavior remains a physical-machine validation item.
- Windows Authenticode publisher signing is still not configured, so SmartScreen can warn.

### Current status
**Android v0.1.7 and LouderMe Desktop v0.1.1 are fully published on their stable public Michel's Lab channels.**


## 2026-10-06 — LIMÓN handoff after v0.1.7 / Desktop v0.1.1 field feedback

### Production regression — Android About
User reported that the public Android **v0.1.7 / versionCode 8** app closes/crashes when opening About.

Evidence/state:
- issue created: **#19 — Android v0.1.7 crashes when opening About**;
- repository CI for v0.1.7 had passed, so the failure is a runtime/device regression not caught by the current build/static checks;
- root cause is **not yet confirmed**;
- likely investigation surface is the new About/branding runtime path: `LouderMeApp.kt`, `BrandComponents.kt`, canonical Michel's Lab raster asset loading and target-device rendering;
- next session must reproduce on the target Samsung and capture the actual stack trace/logcat before declaring a fix;
- do not overwrite v0.1.7; any production correction requires a new stable Android version.

### Desktop installer experience feedback
User expected LouderMe Desktop to install like FoamLens / Michel's Life and reported that the current public v0.1.1 flow does not communicate that clearly enough.

Audit finding:
- FoamLens and Michel's Life also use GitHub-built Windows releases with Inno Setup installers;
- Michel's Life additionally demonstrates optional Authenticode signing through `WINDOWS_CERT_BASE64` / `WINDOWS_CERT_PASSWORD` and `signtool`;
- LouderMe v0.1.1 does have an Inno Setup installer, but the public release also exposes a generically named portable EXE, making the normal install path ambiguous;
- LouderMe is currently unsigned with Authenticode, so Windows can show **Unknown publisher** before the installer wizard. This cannot be honestly removed without a real publisher certificate.

### Desktop hotfix branch
Branch: `fix/desktop-installer-experience`
Current branch head at handoff: `84b8d5ec740938112796fec25ddca3a639f39493`

Changes already staged on that branch:
- Desktop source version bumped from 0.1.1 to **0.1.2**;
- `desktop/installer/LouderMe.iss` reworked toward the Michel's Lab / FoamLens / Michel's Life install pattern;
- bilingual English/Spanish installer messages added;
- installer-side Start with Windows option retained;
- branded installer wizard-image references added;
- `desktop/installer/prepare-branding.ps1` added to generate ICO + installer wizard BMP assets from canonical LouderMe branding;
- normal Desktop CI updated to generate installer branding, rename the portable artifact toward **LouderMe-Portable-vX.Y.Z.exe**, validate installer contract and smoke-test an actual install/uninstall;
- release workflow partially updated to use the branded installer assets and explicit portable naming.

### Desktop hotfix validation status
**Not validated yet.**
No PR has been opened and no CI result exists for the v0.1.2 installer branch at this handoff.

Before merge/release:
1. finish/review both Desktop workflows for consistent `LouderMe-Portable-vX.Y.Z.exe` naming;
2. ensure public publisher/feed logic also understands the new portable filename;
3. add/update v0.1.2 release notes/changelog;
4. run Windows PR CI;
5. confirm branded installer builds;
6. confirm CI installs `LouderMe.exe` into an isolated directory and uninstalls cleanly;
7. publish only after explicit stable release authorization.

### Shared standards finding
The Michel's Lab master repository already documents:
- Windows installer + portable + SHA-256;
- current-commit validation;
- installer smoke installation/uninstallation;
- public binary release repositories;
- automatic updater expectations.

However, it does **not yet state strongly enough** that the normal Windows production path should be built/published from GitHub Actions, that the installer is the recommended user-facing artifact, and that a portable build should be clearly secondary/named as portable.

A master-standard update was investigated but **not yet committed** at this LIMÓN stop.

### Stop state
Public versions remain:
- Android **v0.1.7** — contains the About crash regression;
- Desktop **v0.1.1** — stable/public, but installer UX/naming needs the v0.1.2 hotfix.

No hotfix release was published in this session after the field reports.


## 2026-10-06 — Desktop v0.1.2 installer hotfix validated in PR #20

### Scope
Continuation of the LIMÓN handoff for the Windows installer experience. No stable release was published by this work.

### Implemented
- Desktop candidate remains **v0.1.2** on `fix/desktop-installer-experience`.
- The normal Windows artifact is the branded Inno Setup installer: `LouderMe-Setup-vX.Y.Z.exe`.
- The standalone secondary artifact is explicitly named `LouderMe-Portable-vX.Y.Z.exe`.
- Installer wizard branding is generated from canonical LouderMe assets.
- English/Spanish installer messages and the optional **Start LouderMe with Windows** task are preserved.
- Normal Windows CI now performs a real silent install, verifies `LouderMe.exe` and `unins000.exe`, and uninstalls the test installation.
- The public Michel's Lab Desktop publisher was aligned to the explicit Portable filename while retaining a legacy-transfer fallback for older artifacts.
- The current public stable feed remains Desktop v0.1.1 until an explicitly authorized v0.1.2 publication.

### Verified evidence
PR: **#20 — Desktop v0.1.2 — installer-first Windows experience**

Head validated: `c687e45d8309e9b631387acdd6da91c222c5ceab`

- Windows PR CI run **37550569236**: **success**.
- Windows same-head push run **37550491583**: **success**; step **Smoke-test real Windows installation** passed.
- Android PR CI run **37550569270**: **success**, confirming the Desktop hotfix did not regress the Android Play/Direct build gates.

### Remaining release boundary
- PR #20 is intentionally left open/unmerged because merging `desktop/releases/v0.1.2.md` to `main` triggers the stable Desktop release workflow.
- Windows Authenticode remains unconfigured; SmartScreen/Unknown publisher can still appear.
- Physical Windows APO endpoint/audible behavior remains a real-machine validation item.

### Separate Android regression
Issue **#19** remains open for the Android v0.1.7 About crash. Source inspection confirms the canonical Michel's Lab lockup and Michel Duarte portrait resources are present; no runtime root cause has been proven without target-device stack-trace/logcat evidence. Do not claim this Android regression fixed yet.


## 2026-10-06 — Stable releases published: Desktop v0.1.2 + Android v0.1.8

### Release decision
Michel explicitly authorized publication after the canonical About portrait correction. The validated PR #20 was merged to `main` at commit `654635407ef3f63a5a00ed04db7e0fa1e92f3a5e`.

### Desktop v0.1.2
- Source release tag: `desktop-v0.1.2` — stable, not prerelease.
- Public release tag: `louderme-desktop-v0.1.2` — stable, not prerelease.
- Recommended installer: `LouderMe-Setup-v0.1.2.exe`.
- Secondary portable build: `LouderMe-Portable-v0.1.2.exe`.
- Both binaries publish matching SHA-256 files.
- Public `louderme-desktop/latest.json` now points to v0.1.2.
- Installer SHA-256: `a042c5471a4b733f8503e1a809b57025cca33f4ebc1e9f16fccac29e1db12d36`.
- Portable SHA-256: `ff4c465f2f48dfd2688ab67fbcd468ee04254ae457f3590f1e9d14b19ec07482`.
- Source release workflow `37555024781`: success, including real install/uninstall smoke test.
- Public publisher workflow `37555336629`: success.

### Android v0.1.8
- versionName: `0.1.8`; versionCode: `9`.
- v0.1.7 was not overwritten.
- Source release tag: `v0.1.8` — stable, not prerelease.
- Public release tag: `louderme-v0.1.8` — stable, not prerelease.
- Public APK: `LouderMe-v0.1.8-sideload.apk` with SHA-256 companion.
- Public `louderme/latest.json` now points to v0.1.8 / code 9.
- APK SHA-256: `6edd30284a6104c03cd3bd2c017f83ab318f01b8c8456bb7c804512d7936cb5f`.
- Source Android workflow `37555024818`: success.
- Public publisher workflow `37555426309`: success.

### Canonical About portrait correction
- Replaced rejected interim portrait blob `be4d18572bec28d53783cd4db05cb6cd289a7916` with canonical blob `18fe1a68722850c3d8f918dc0799f46ffeb6dbaf` in Android and Desktop.
- Canonical JPEG remains byte-for-byte unchanged; only render size was reduced (Android 78×104 dp; Desktop 96×128 px).
- CI now rejects portrait drift on both platforms.

### Android issue #19
The corrupt/rejected portrait was a confirmed About defect and a plausible contributor to the Android crash. Issue #19 remains open until v0.1.8 is opened on the target Samsung and About is confirmed not to crash. Do not claim the runtime crash conclusively fixed until that device validation occurs.

### Distribution state
Both public stable feeds and release assets were verified after publication. Temporary transfer-staging files were removed from the public binary repository after successful publishing.


## 2026-10-06 — Android v0.1.9 system Back hotfix + Desktop v0.1.3 FoamLens installer parity

### Android v0.1.9 / versionCode 10
- User validated on the target Samsung that v0.1.8 About opens normally and the in-app Back control returns to the main screen.
- A separate navigation defect remained: Android system/gesture Back from About exited the app.
- Added Compose `BackHandler(enabled = showAbout)` so system Back from About now performs `showAbout = false`.
- System Back from the LouderMe main screen remains unchanged and exits normally.
- Android CI now explicitly guards the About BackHandler contract.
- PR #21 merged at `e475940758a4b39a1957f2f4ba7f629ce349deed`.
- Source release tag `v0.1.9`: stable, not prerelease.
- Public release tag `louderme-v0.1.9`: stable, not prerelease.
- Public feed `louderme/latest.json` points to v0.1.9 / versionCode 10.
- Public APK SHA-256: `1c368d5c4c76d3622f1da132e335243cfa70e6ab8d4583c3b1f457ae8b328e64`.
- Source workflow `37556701800`: success.
- Public publisher workflow `37557109373`: success.
- Original issue #19 (v0.1.7 About closes/crashes on open) was closed after target-device confirmation that About now opens normally. The asset defect was confirmed, but the exact sole runtime cause was not asserted.

### Desktop v0.1.3
- User screenshot showed v0.1.2 Setup did not visually match the FoamLens installer family because LouderMe added custom `WizardImageFile` and `WizardSmallImageFile` branding.
- Compared directly with FoamLens `desktop/installer/FoamLens.iss`, which uses the clean modern Inno Setup wizard without custom wizard-banner images.
- Removed LouderMe's custom side/header wizard imagery while preserving:
  - `WizardStyle=modern`;
  - LouderMe icon, product name/version and Michel's Lab publisher identity;
  - English/Spanish installer text;
  - optional desktop shortcut;
  - optional Start LouderMe with Windows.
- Simplified installer branding generation to the official Windows ICO only.
- Windows CI now fails if `WizardImageFile` or `WizardSmallImageFile` is reintroduced.
- PR #22 was rebased cleanly after the Android v0.1.9 merge, then merged at `67a6477798777a1d56dd039ee469db0b7b1cc32c`.
- Source release tag `desktop-v0.1.3`: stable, not prerelease.
- Public release tag `louderme-desktop-v0.1.3`: stable, not prerelease.
- Recommended installer: `LouderMe-Setup-v0.1.3.exe`.
- Secondary portable: `LouderMe-Portable-v0.1.3.exe`.
- Public `louderme-desktop/latest.json` points to v0.1.3.
- Installer SHA-256: `00f1a2a0ed289d47a4c36cfc09412ef6e721fd7c197c9201e60a635616acac39`.
- Portable SHA-256: `b5cec6f3ba79687242becff4d7b81683f79e6e413c931dbc4612ccb25765167c`.
- Source release workflow `37557224444`: success, including real install/uninstall smoke test.
- Public publisher workflow `37557459967`: success.

### Distribution state
- Android v0.1.9 and Desktop v0.1.3 are both available in the public binary repository.
- Both public update feeds point to the new stable versions.
- Temporary transfer-staging files were removed after publication.


## 2026-10-06 — Desktop v0.1.3 installed-startup regression reproduced and fixed in v0.1.4 candidate

### Field report
- User installed public Desktop v0.1.3 successfully, but the application did not open afterward.

### CI gap discovered
- The prior Windows installer smoke test verified installation and uninstallation only.
- It did **not** launch the installed `LouderMe.exe`.
- This differed from FoamLens, whose Windows CI validates the packaged/installed executable at runtime.

### Reproduction
Branch: `fix/desktop-installed-startup`

Initial diagnostic CI run: **37558473562**
- installer build: success;
- install: success;
- installed EXE launch: **failure**;
- process exit code: `-532462766` / `0xE0434352` (.NET unhandled exception).

A temporary startup diagnostic layer was then added so the installed smoke test could print the real exception.

Diagnostic CI run: **37558716952**

Confirmed stack trace:
```
System.ArgumentException: Control does not support transparent background colors.
   at System.Windows.Forms.Control.set_BackColor(Color value)
   at LouderMeDesktop.WaveformMarkControl..ctor()
   at LouderMeDesktop.SplashForm..ctor()
   at LouderMeDesktop.Program.Main(String[] args)
```

### Root cause
Custom WinForms controls were assigning `BackColor = Color.Transparent` without first enabling `ControlStyles.SupportsTransparentBackColor`.

The unsafe pattern existed in four controls:
- `WaveformMarkControl`;
- `AudioPulseControl`;
- `EqCurveControl`;
- `SocialGlyphControl`.

### Fix
- All four controls now enable `SupportsTransparentBackColor` before assigning transparent backgrounds.
- Startup exceptions are logged to:
  `%LOCALAPPDATA%\Michel's Lab\LouderMe\startup-crash.log`
- Production startup failures show the diagnostic path instead of silently terminating.
- Windows build CI now performs: install → launch installed EXE → require it to stay alive → terminate → uninstall.
- Stable release CI now carries the same installed-runtime launch gate.
- CI statically guards that all four transparent custom controls keep the required WinForms style.

### v0.1.4 candidate validation
PR: **#24 — Desktop v0.1.4 — fix installed startup crash**

Validated head: `14d2482e898a1cd66014eb1659c3ff9334b4fa54`

- Windows PR CI run **37559243120**: **success**, including installed executable startup.
- Android PR CI run **37559243046**: **success**.
- Same-head Android push CI run **37559235544**: **success**.
- PR #24 state: mergeable / clean.

### Release boundary
Desktop v0.1.4 is prepared and validated but **not yet published** in this entry. Merge/publication still requires explicit stable release authorization.


## 2026-10-06 — Desktop v0.1.4 published + unified Android/Windows public release

### Desktop v0.1.4 publication
- PR #24 merged at `1ab6e9f786c28be2657dc89af27aef9396123eea`.
- Source release workflow `37560800602`: **success**.
- Installed-runtime gate passed again in release CI: install → launch installed LouderMe → remain alive → terminate → uninstall.
- Source release tag `desktop-v0.1.4`: stable, not prerelease.
- Source assets:
  - `LouderMe-Setup-v0.1.4.exe`
  - `LouderMe-Portable-v0.1.4.exe`
  - matching SHA-256 files.

### Unified public release migration
The user requested that Android and Windows downloads appear together on one public release page, matching the distribution style used by other Michel's Lab apps.

Public release workflows were changed so either platform publisher:
- reads the current stable metadata for the other platform;
- downloads and checksum-verifies the unchanged platform's current binaries;
- publishes both platforms into one unified GitHub release;
- points both platform-specific update feeds to that same unified release;
- serializes Android/Windows publication through one shared concurrency group.

Current unified public release:
- tag: `louderme-android-v0.1.9-desktop-v0.1.4`
- title: `LouderMe — Android v0.1.9 + Windows v0.1.4`
- stable / not prerelease / GitHub Latest release.

Assets in the same release:
- `LouderMe-v0.1.9-sideload.apk`
- `LouderMe-v0.1.9-sideload.apk.sha256`
- `LouderMe-Setup-v0.1.4.exe`
- `LouderMe-Setup-v0.1.4.exe.sha256`
- `LouderMe-Portable-v0.1.4.exe`
- `LouderMe-Portable-v0.1.4.exe.sha256`

Verified public feeds:
- Android `louderme/latest.json`: v0.1.9 / versionCode 10, APK URL points to the unified release.
- Desktop `louderme-desktop/latest.json`: v0.1.4, installer/portable URLs point to the same unified release.
- Android APK SHA-256: `1c368d5c4c76d3622f1da132e335243cfa70e6ab8d4583c3b1f457ae8b328e64`.
- Windows Setup SHA-256: `29d4813b9ca7cc8dd83ae13e1d86140ce1a5cbd957ec7e1ae49aceb633c52e01`.
- Windows Portable SHA-256: `1a39efca925444960dc08d847e8209a1fb4bd861d6573f747e7761841585d646`.

Publisher validation:
- Windows-driven unified publisher `37561008337`: **success**.
- Android-driven unified publisher `37561124781`: **success**.
- Both directions were tested to prove that future updates from either platform keep one complete release bundle.
- Temporary transfer staging files were removed after validation.

### Standards
The reusable rule was added to Michel-Software-Standards `standards/REPOSITORY_DISTRIBUTION_STANDARD.md`: multi-platform products should expose one unified customer-facing public release containing all current stable platform binaries while preserving real platform versions and separate updater feeds when needed.

Historical platform-specific releases were intentionally retained for compatibility.


## 2026-10-07 — Repository transferred to Michel's Lab organization

**Change:** repository ownership moved from `realmichelduarte/LouderMe` to `michels-lab/LouderMe`.

**Active references updated:** `.michelslab` governance and agent/Copilot authority now use `michels-lab`; Android Direct and Windows Desktop update manifests now resolve from `michels-lab/michel-s-life-releases` instead of the old-owner redirect.

**Preserved intentionally:** Michel Duarte personal developer/social identity remains under `realmichelduarte`. No release is authorized by this migration change.

**Validation:** Android and Windows branch CI are required before merge.

## 2026-10-08 — Device-volume/identity continuation (partial)

- Closed superseded PR #11 and resolved Desktop startup issue #23 after published v0.1.4 evidence.
- Corrected README direct-update manifest ownership to michels-lab.
- Added Michel's Lab 'Tools with identity' subtitle in Windows About; LouderMe tagline remains 'SOUND THAT LIFTS YOU'.
- Added Windows polling of active endpoint master volume and mute; this is source-level work, not yet runtime-validated. Device volume remains 0–100%, independent from Global Boost 100–250%.
- Android About + media-volume implementation remain pending; attempted Android source updates were blocked, so no Android result is claimed.
- Windows build, installed startup test, real device test and current-SHA CI are pending. No release has been authorized or published.

## 2026-10-08 — Android device volume and About implementation

- After repository visibility changed to public, successfully added 'Tools with identity' under the Michel's Lab lockup in Android About.
- Android MainActivity now reads and sets AudioManager.STREAM_MUSIC (true media stream), normalizes display to 0–100%, and resyncs once per second while the Activity is started. Foreground callbacks are removed on stop.
- Android Compose now has a separate Device Volume slider panel above Global Boost; its changes request Android media stream volume independently from gain.
- Pull request #31 opened with both platform implementations and documentation.
- Android and Windows current-head CI/build status and real-device tests were not confirmed at time of this entry. Do not claim the volume feature functionally validated or close #26 until validation and merge.

## 2026-10-08 — Remove unconditional human-review publication blocker

- User explicitly requested that visual inspection take place after publication rather than requiring manual human approval to start the release.
- Removed the unconditional `throw` step from the Windows Desktop release workflow.
- Existing build, checksum, real installer installation/launch and uninstall smoke checks are retained unchanged.
- This change does **not** establish rendered UI PASS or human visual acceptance. Post-release visual review remains outstanding and any defect found requires a follow-up fix.
- No release was published in this change.

## 2026-10-08 — Stable release preparation: Android v0.1.10 / Windows v0.1.5

- User explicitly authorized release. Version changes: Android versionName 0.1.10 / versionCode 11; Desktop 0.1.5.
- Includes real-device volume controls (Android media stream and Windows playback endpoint) distinct from 100–250% Global Boost, plus Michel's Lab studio About slogan.
- Source repository visibility is public. Removed Android workflow fallback that retrieved production signing keys/passwords from GitHub Actions artifacts, and removed private signing-vault artifact publication. Stable sideload signing now requires valid GitHub Actions Secrets; fail closed if absent. Existing public artifacts and old credentials should be reviewed for exposure; do not assume a key is safe merely because the new workflow is hardened.
- Release notes prepared for both platforms. Same-SHA CI and published artifacts must be rechecked before claiming the release completed. Physical device behavior remains pending.

## 2026-10-08 — Windows compact-window regression and persistent About fix

- User screenshot from Windows v0.1.5 at a small working-area height showed the main window clipped below the Boost card, no working mouse-wheel scroll and About unreachable because it was in the footer.
- Reworked MainForm with monitor-clamped initial bounds, a fixed shell header with always-visible About at top-right and a separate vertically scrollable content Panel; mouse wheel is forwarded to that viewport even if a nested control has focus. Removed footer-only About entry.
- Made AboutForm initial size fit the monitor and responsive card, artwork and social-entry widths.
- Replaced the oversized APO missing-dependency text with a shorter actionable message and explicit distinction between independent Windows device volume and third-party Equalizer APO-dependent Boost/EQ. Equalizer APO remains a user-installed prerequisite; do not claim the boost works without it.
- Added static CI safeguards for top About and scrolling in both Desktop build and release workflows, and added local agent requirements.
- Validation: pending same-SHA CI Windows build, installation/launch smoke, and user's real-window follow-up. No new Windows release published by these source changes.

## 2026-10-08 — Stop existing Android releases being silently replaced

- Desktop-only commits to main still trigger the Android CI & Direct Release workflow. Existing source workflow previously re-signed and uploaded the published APK with `--clobber` even when `versionName` was unchanged, risking mismatch with stable updater SHA-256.
- Added `release_guard` to check whether the stable Android tag already exists. If so, signing and publication jobs skip while build validation continues. The publisher also refuses to overwrite an existing tag as a second safeguard.
- Future Android releases require a unique version and validated continuity of the original signing identity. No new APK version or release authorized by this guard.

## 2026-10-08 — Restore canonical Android APK after stale workflow clobber

- A pre-guard Android main run replaced source-release v0.1.10 APK with a new same-version build (source release SHA-256 diverged from the already-published and validated unified release).
- The unified public asset retained canonical SHA-256 `de092ebbc9516395a588f22092075ac7293d291a0f49d3655773b5c6bba1be38`.
- Added a one-time CI workflow to fetch the canonical public APK/checksum, verify pinned SHA-256, restore identical files to the LouderMe source GitHub Release, then recheck source asset digest. It does not build or sign a new APK and does not modify the unified release.
- Previous Android release guard PR #43 prevents future same-version overwrites; public feeds remain unchanged.

## 2026-10-08 — Michel's Lab own native Audio Engine milestone 1

- Product direction confirmed by owner: native gain/EQ DSP must be a LouderME competitive capability, not depend on user installing Equalizer APO.
- Started portable C++17 native audio DSP in `native/audio-engine`: real normalized float PCM processing, 100–250% smooth gain, seven peaking filters and bounded soft limiter. Added synthetic PCM tests and Windows/Linux CMake CI.
- Architecture decision recorded at `docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md`: Windows custom APO vs signed virtual endpoint (with deployment limits); Android session/capture restrictions; no implication that a regular app can modify every other application's audio.
- **Current shipped Desktop v0.1.5 / source current Desktop v0.1.5 still uses user-installed Equalizer APO for actual system-wide output processing.** This standalone DSP does not alter system audio and is not a release-ready replacement.
- Next: verify CI, measure DSP performance and signal fidelity, implement and test Windows OS audio routing/integration, hook control plane, certify/sign necessary components, then switch user-facing engine status only after actual hardware verification.
- No release or installer-driver change performed in this milestone.

## 2026-10-08 — Windows audio bridge prototype / own DSP C ABI (M2 partial)

- Developed a versioned native C ABI (`native/audio-engine/include/louderme/AudioEngineC.h` and `AudioEngineC.cpp`) over Michel's Lab-owned C++ PCM DSP; functions for create/destroy, boost, EQ and in-place processing. Includes ABI test on Windows/Linux.
- Added an isolated managed .NET 10 Windows WASAPI host prototype (`native/windows-bridge`) using NAudio: captures shared-mode loopback **only from an explicitly selected LouderME Virtual render endpoint**, processes PCM in the native DSP library, then sends samples to an explicitly selected independent physical output. It never changes Windows default audio device, creates a driver or performs unannounced capture.
- Guarded against source=destination and capturing an ordinary physical source; only uses float32 PCM when virtual and real endpoints' mix sample rate/channel format match; errors instead of silently resampling. Drops overflow packets and tracks processed/dropped counts. No recording or network.
- CI extended to build C native ABI shared library/test on Windows and Linux plus .NET bridge build and native DLL interop check on Windows; real virtual audio driver and physical-device routing tests remain **NOT IMPLEMENTED/NOT VERIFIED**.
- Production Windows still uses Equalizer APO until the own signed virtual endpoint, OS routing, robust audio bridge, driver packaging and measurements exist. This prototype does not replace the system-wide engine, and no release was made.

## 2026-10-08 — M2 real Windows virtual endpoint source and WDK lab prototype

- User authorized continuation of native system audio integration. Investigated official Microsoft SysVAD sample (MS-PL, upstream revision 2dc3fd3a0cc84a2933f2194e7ec0871584979071).
- Added `native/virtual-driver/prepare_sysvad.py`: reproducible, version-pinned source derivation creating **one render-only speaker endpoint, zero microphone endpoints**, isolated `Root\LouderMe_VirtualRender_Lab` hardware ID, Michel's Lab speaker/device/service labeling, loopback-support configuration and preserved MS-PL license. No driver installation or shipping.
- Added source guard tests, GitHub Actions source integration and experimental WDK x64 build workflow, plus explicit lab bring-up/readiness checklist.
- **No signed virtual driver, INF-validated installed endpoint, non-silent WASAPI loopback, end-to-end audible DSP or physical-device evidence claimed.** Current released app remains on legacy Equalizer APO.
- Next: resolve any pinned source derivation/WDK CI build failures; test signed lab deployment on isolated Windows hardware and prove real PCM capture/output once. Integrate actual endpoint only after evidence, then add robust routing/install/uninstall and user opt-in.

## 2026-10-08 — Driver CI compile/test boundary

- Real pinned SysVAD render-only source derivation passed Ubuntu CI; disabled vendor sample audio file recording and internal synthetic tones; C++/Windows bridge CI passed.
- Windows WDK x64 miniport project compiled and linked `TabletAudioSample.sys` in run 37831513502, but post-link `ApiValidator.exe` failed with MSB3721. Hosted runner also lacks `StampInf.exe` for INF stamping. Neither validation is waived for distributing a kernel driver.
- Separated **compile-only lab** acceptance of a linked SYS from a SPECIFIC recorded post-link `ApiValidator` MSB3721 error. This **does not bypass** the required Universal API/INF validation for packaging; it is NOT a production package and any automatic WDK test signature cannot be shipped. Next evidence: green compile-only test, then full API validation/INF verification and approved signing in a dedicated Windows driver lab, installed virtual render PCM loopback test, physical output DSP route.
- No driver installed, no default output changed and no public release authorized.

## 2026-10-09 — WDK CI lab compilation gate repaired, independent API analysis and lab package checks

- Confirmed PR #50 kernel lab CI run 38002614365 **success**: pinned SysVAD source derivation + C++ WaveRT/driver compilation; the `TabletAudioSample.sys` exists and a *specific* post-link Universal API validation failure is recorded independently. Fixed GitHub PowerShell's implicit native-process exit-code propagation; do not confuse successful kernel linking with Windows driver certification.
- Added explicit standalone `ApiValidator` diagnostic against x64 WDK XML and required executable dependencies to identify actual API or toolchain faults without silently certifying the driver. Follow-up CI will determine whether this diagnostic passes; failure is still a driver-release blocker.
- Added `native/virtual-driver/validate_lab_package.ps1`, a **fail-closed** full-WDK lab validation helper using Microsoft StampInf, InfVerif /w and Inf2Cat for an unsigned test package. It requires a properly provisioned, matching SDK/WDK lab and has **not** yet been executed; signed distribution and device installation remain prohibited.
- Stability boundaries: no modifications to the existing released Windows or Android binaries, no driver installed or default playback device changed, no audible virtual-to-physical proof. Issue #48 remains open.

## 2026-10-09 — Correct Windows Desktop driver target (SysVAD M2)

- Identified root product mismatch: Microsoft's reference SysVAD `TabletAudioSample.vcxproj` targeted the **Universal** driver model, whereas LouderME is a Windows desktop application. Official Microsoft `Windows Driver Types` guidance supports an explicit **Desktop** target with different qualification conditions.
- Added a strict source derivation transformation for the four project configurations to `<DriverTargetPlatform>Desktop</DriverTargetPlatform>`, captured in the machine-readable manifest and regression-tested in CI.
- Changed the full-WDK lab INF validation helper to run `InfVerif /h` (Desktop/WHQL eligibility rules) instead of treating Universal-driver API checks as automatically required for the desktop-only product. This does **not** waive platform-specific driver signing, package compliance, runtime tests or privileges.
- **Awaiting CI** to confirm whether the desktop-target kernel build runs without the former post-link Universal `ApiValidator` error; WDK full INF/CAT toolchain and actual installed loopback/acoustic tests remain unverified, and no driver/release has shipped.

## 2026-10-11 — Cross-app rendered UI gate candidate

The master audit identified missing automated visual evidence checks in LouderMe. This branch adds the canonical validator, real Android installed-emulator Home/About screenshots, real running WinForms Home/About screenshots, artifact/source hashing, and fail-closed Android/Windows release workflow checks. Android captured APK is a debug build, not production-signed or a physical-device pass. Windows captures come from an installed executable rendered by WinForms, not physical-user acceptance. CI and merge status remain to be verified; no version bump or release. The separate pending v0.2.0 device-volume PR remains untouched.

## 2026-10-11 — M2 virtual render lab KMDF INF qualification follow-up

- Run [38126085761](https://github.com/michels-lab/LouderMe/actions/runs/38126085761) against PR #51 commit `e258f1db7b828205263df30ca9aec6e4e25e9c1b`: source/guard derivation, linked x64 kernel SYS and full Windows WDK provisioning passed. Required `InfVerif /h` failed with **ERROR(1081): KmdfLibraryVersion invalid value "$KMDFVERSION$"** (line 123); `Inf2Cat` did not execute. The optional standalone Universal API diagnostic also failed on missing dependencies and does not qualify or invalidate the separate Desktop target.
- Root cause: the lab packaging helper called `StampInf` without its `-k` KMDF version argument. Microsoft documents `-k` as the expansion mechanism for this exact variable; the pinned INF targets Windows 11 build 22621 or later, compatible with KMDF 1.33.
- On PR #51 branch added `StampInf -k 1.33`, explicit checks for the unresolved marker and the expected stamped value, preserving strict `InfVerif` and `Inf2Cat` failure gates. Follow-up commits `1b37b9e8ee01ac2fe9bddadc67faf08706318ba1` and `d6fedab772b4c9c322a73add63b1e5ae9fee54c0`. This source change alone is **NOT** a validation pass.
- Still pending: new exact-HEAD Windows package CI result, actual INF/CAT signability, Microsoft-trusted consumer driver signing, isolated Windows VM installation/uninstallation and non-silent virtual endpoint PCM, native DSP audible routing, crash/rollback, format/latency/peripheral tests. Production Windows remains Equalizer APO-backed. No release, signed lab driver publication, physical driver installation, default audio device modification or integration into `main` authorized by this step.

## 2026-10-11 — WDK INF/CAT automated qualification: PASS

- Run [38126776635](https://github.com/michels-lab/LouderMe/actions/runs/38126776635) passed source derivation, kernel compile, actual StampInf, InfVerif /h and Inf2Cat package validation at commit `d6fedab772b4c9c322a73add63b1e5ae9fee54c0`; Android CI run [38126776661](https://github.com/michels-lab/LouderMe/actions/runs/38126776661) passed on the same commit.
- This is an **unsigned lab-package** qualification, not a Microsoft-signed production driver. A Windows lab VM with driver installation/uninstallation, actual non-silent virtual PCM loopback, audible physical endpoint DSP, reboot/hotplug and rollback testing remains mandatory before enabling or distributing native global audio. Existing shipped Windows app still depends on Equalizer APO.
- PR #51 branch merged the current `main` history in its resolution of the PROJECT_LOG overlap, keeping newer Android onboarding and cross-app rendered UI gates. Revalidate the merge commit. No stable release authorized by this change.

## 2026-10-11 — Windows M2 experimental PCM format and sample-rate bridge

- **Scope:** prior bridged virtual→physical WASAPI audio only when both endpoint mix formats were identical float32, with matching rate and channel count. This blocked ordinary PCM16 paths and physical devices with a different mix rate.
- **Code:** `native/windows-bridge/PcmFormatAdapter.cs` now decodes PCM16/IEEE-float32 input, feeds a private float32 copy to the Michel's Lab native DSP, performs stateful linear interpolation with carry across WASAPI callback boundaries, and encodes PCM16/float32 output at the physical mix rate. Channel count must remain equal and 1–8; rates 8–192 kHz, ratios 1:4–4:1. Callback failures are latched and handled by the console control loop, not thrown through NAudio's callback; overflow remains counted and dropped.
- **CI coverage added:** `--check-formats` runs device-free numeric PCM16 conversion, saturation, 44.1/48/96 kHz streaming/rate transitions and mismatched-channel fail-closed checks. `--check-pipeline` additionally exercises a synthetic 44.1 kHz stereo PCM16 signal → actual native C++ 150% boost → streaming 48 kHz float32 output, checking RMS and frame count. `native-audio-engine-ci.yml` runs these after C++ engine ABI verification on Windows. Exact-HEAD CI result is **PENDING** at edit time; do not treat source implementation as proven until green.
- **Limitations:** linear interpolation is not band-limited or production anti-aliasing; dynamic clock drift, underruns/clicks, Bluetooth/HDMI/hotplug, channel-layout mapping, soft UI live controls, device switch/restore and actual human-audible routed PCM remain unverified. The WDK lab INF/CAT pass is not driver installation/signing proof. Do not switch default Windows playback automatically or remove existing Equalizer APO-based stable fallback. **No release or merge from this log entry.**

## 2026-10-11 — Android rendered UI CI failure during Windows M2 PR validation

- **Actual failure:** exact-head Android CI [run 38129851874](https://github.com/michels-lab/LouderMe/actions/runs/38129851874) built all APK flavors successfully, but the installed emulator screenshot gate failed with `RuntimeError: Installed LouderMe Home has no labeled About action`. No Android runtime feature code changed by the Windows PCM adapter.
- **Root-cause investigation:** the original capture helper did only a fixed 3-second pause after cold Android activity start and demanded a uiautomator node's `text == "About"`, ignoring real `content-desc` accessibility labels. This can mistake startup delays or Compose semantics for absent UI. The source UI `CommandBar` still renders a visible `OutlinedButton` with `Text("About")`; CI must verify **runtime** evidence rather than assume.
- **Follow-up code:** changed native capture to poll bounded actual uiautomator hierarchies (up to 24 seconds) checking visible `text` or `content-desc`, failing closed with observed native labels and a real diagnostic screenshot rather than fabricating success. Added `python -m py_compile` for capture/validator scripts before emulator. Retest current PR exact HEAD, and if the action is genuinely hidden or inaccessible, fix Android UI rather than weaken the gate. Validation pending after change.

## 2026-10-11 — Android emulator uiautomator malformed XML during CI

- **Failed exact-head run:** [38130274928](https://github.com/michels-lab/LouderMe/actions/runs/38130274928) passed native Windows DSP CI and Android APK building, then visual QA failed with `xml.etree.ElementTree.ParseError: syntax error: line 1, column 0` while reading `uiautomator` hierarchy. Android emulator cold launch can produce an empty/incomplete XML dump; the previous bounded waiter only caught `RuntimeError` and incorrectly aborted on `ET.ParseError`. This is **NOT** evidence that About is correct or incorrect.
- **Action:** classify empty/non-XML/truncated native hierarchy as a bounded retriable `RuntimeError` with a short diagnostic prefix. Retain strict 24-second About/Back assertion and real emulator screenshots; no fake UI pass, no skipped gates. Exact-current-head Android visual test remains pending.

## 2026-10-11 — Explicitly authorized coordinated LouderME v0.1.11 release preparation

- User authorized a release after M2 source-only PR #54 merged to main. Create coordinated version **0.1.11** for both Android (`versionCode=12`) and Windows (assembly/file/product version), with exact versioned release notes. This is a maintenance/source-integration release, **not** a claim that experimental native global processing is production-ready.
- Preserve the released Windows Equalizer APO backend and exclude the unsigned lab virtual driver and user-mode native bridge from installer payloads. Android session-zero compatibility effects and Play/Direct permissions unchanged.
- Required gates: release-branch same-SHA Android Play+Direct builds, installed emulator rendered Home/About, Windows WinForms installed-launch/About/scroll/uninstall test, published SHA-256, Android signed APK matching previously installed certificate. Source repository Android and Windows releases then unified public binaries and matching verified stable feeds.
- **State at preparation time: NOT RELEASED.** GitHub issue #40 records that permanent Android signing Secrets previously failed validation. CI must either find the correct stable signer already configured or fail closed; never use a generated signing key, expose historical private vault material, fake release success or publish an Android APK that breaks updates. No physical native driver installation or audio loopback proof.

## 2026-10-11 — Android v0.1.11 owner-authorized permanent signer migration

- **Owner decision:** only the owner currently uses LouderME Android; owner explicitly authorized adopting the newly supplied Android signing key as the permanent identity from v0.1.11 onward, accepting uninstall/reinstall of existing v0.1.10-or-older APKs. In-place signature-incompatible updates are impossible, and local data may be removed.
- **Evidence:** private ZIP contains an internally consistent JKS/private key and Base64; local `keytool` successfully opened the intended alias. Public certificate SHA-256: `4a5bb9d9456a656821c3c1105854bda17e24273fd0d09e9495edd5b01e783aa3`. Existing Android v0.1.10 release used `e0d497f4872c116632f040e51e08b7beb410f0a3df4d2b959d22fbd7bde48479`. Certificates **differ by design**. No secret values/keystore files are to be committed, quoted or uploaded as CI artifacts.
- **Workflow change:** delete obsolete private Actions signing-vault recovery and old v0.1.9 certificate continuity requirement. Require existing four GitHub Actions repository secrets; decode JKS privately; check alias/password and pin the newly approved public certificate before signing, then independently verify the signed APK's certificate and checksum before release. No signing secrets displayed. Remove transient JKS file from runner.
- **GitHub configuration blocker:** repository-secret values are not readable or writable by the connected GitHub tools. User must replace the four existing repository secrets using `keystore.base64.txt` and the three matching assignments in `github-secret-names.txt` directly in GitHub Settings (check exact `LOUDERME_SIDELOAD_KEY_ALIAS` spelling; screenshots may show a typo). Do not upload the private ZIP itself.
- **State:** Android v0.1.11 remains unpublished until the owner has configured new Secrets and a main-branch CI run signs/publishes the actual APK. Desktop v0.1.11 is already available. Public unified release currently contains signed Android v0.1.10 and Desktop v0.1.11, and must stay honest until Android v0.1.11 is published.

## 2026-10-11 — M2 LAB virtual loopback 440 Hz stimulus-identity evidence

- **Observed gap:** the previous `--probe-virtual` passed if any WASAPI loopback PCM exceeded a non-silent RMS/peak threshold. That could misclassify unrelated media, DC offset or other audio as proof that the rendered virtual device returned **the specific tone sent to it**.
- **Change:** add `native/windows-bridge/LoopbackToneVerifier.cs` streaming, phase-agnostic matched 440 Hz analysis using per-frame sine/cosine projections, RMS, peak and coherence over every callback, preserving sample offset across packet boundaries. The existing lab virtual-only device-name guard and explicit opt-in remain mandatory. A failed signal identity, nonfinite PCM or callback exception fails closed. No new hardware permissions, network, recordings to disk or default output changes.
- **New CI:** `--check-loopback` exercises positive 440 Hz across fragmented streaming float32 44.1/48/96k stereo, and rejects 880 Hz, DC, silence, short and malformed/NaN buffers. Wired into Windows `native-audio-engine-ci.yml`. **Test result pending** until current-HEAD Windows CI passes. The driver must still be installed and exercised in a dedicated signed/test-signed Windows lab before any claim about real virtual PCM.
- **Truth boundary:** phase-coherent 440 Hz from a test stimulus verifies only LAB virtual-device loopback in an isolated environment. It does not prove OS app-origin audio interception, physical render DSP gain, double-playback avoidance, signing/certification, hotplug, clock drift/latency, crash recovery or actual user-device functionality. Stable Windows v0.1.11 remains Equalizer APO-backed and unchanged; **no release from this milestone**.
 
## 2026-10-11 — M2 physical-render WASAPI loopback instrumentation (test-only)

- **Starting point:** PR #58 merged to `main` at `d0a63d815c4639ce5b2bc713fee0aaff45657736` after Linux/Windows DSP CI, Android emulator UI and WDK SYS + official INF/CAT checks passed. None of these jobs installed a virtual driver or used a physical speaker.
- **Implementation in this branch:** `--probe-route` extends the guarded native C++ DSP Windows bridge. It only runs with explicitly selected LouderME virtual source and a distinct active physical render endpoint, `--confirm-experimental`, and safe LAB boost 100–150%. It generates a bounded, quiet 440 Hz 2-second signal on the virtual endpoint, monitors 4 seconds of the *physical* WASAPI loopback, and uses the existing phase-independent 440 Hz coherence verifier on the physical PCM. Empty/corrupt/unrelated/missing physical signal or insufficient virtual capture returns nonzero. No default output change, driver installation, disk recording or network.
- **Test added:** `PhysicalRouteTone.RunSelfTests` / `--check-route-tone` checks PCM16 and IEEE float32 mono/stereo at 44.1/48/96 kHz; numerical output is checked for 440 Hz identity across irregular callbacks in Windows CI. **No real hardware/VM evidence exists yet**. Do not confuse device-free numeric PASS with an installed physical route.
- **Blocked external acceptance:** requires a disposable Windows lab VM with audio endpoint, permitted test signing and installed SysVAD-derived virtual driver. Device installation, non-silent virtual loopback, routed physical output, 100 vs 150 amplification proof, timestamp/latency, test signing + rollback and actual app-origin streams must still be verified in that environment. A GitHub-hosted build worker does not provide physical speaker evidence. Stable releases remain v0.1.11 (legacy APO on Windows); **no release requested**.
 
## 2026-10-11 — Explicitly gated disposable Windows VM driver/route test runner

- **Added:** `native/virtual-driver/run_disposable_lab.ps1` safely automates a *future* live test on a disposable Windows VM: admin and virtual-machine preflight; manually provided (and VM-trusted) signed INF/CAT/SYS; exact LAB hardware ID; WDK devcon root-device installation; healthy device enumeration; physical endpoint selection; `--probe-virtual` and `--probe-route --boost 150`; console-only metrics; PnP device removal in `finally` and explicit snapshot recovery warning.
- **Safety:** mandatory exact `-LabConsent` value, signed CAT `Get-AuthenticodeSignature`, refuses ordinary physical PCs or preexisting LAB devices, never disables security boot/test-sign policies, changes Windows defaults or installs unverified unsigned drivers. A real disposable snapshot is **operator-prepared**, not detectably attested by the script. A real physical audio device is still required.
- **CI scope:** Windows CI parses PowerShell syntax only and executes the device-free PCM stimulus tests. CI **does not** install kernel drivers or prove audio hearing/routing. Documented exact commands for lab operator.
- **Status:** script implementation and CI validation pending at edit time; no VM available to run it here. User-facing hardware proof **blocked**, not completed, and stable Windows v0.1.11 unchanged.
 
## 2026-10-11 — Manual-only isolated Windows audio VM CI entrypoint

- **New separate opt-in workflow:** `.github/workflows/native-physical-lab-manual.yml` accepts explicit disposable-lab consent, local signed package, devcon/bridge paths and the real physical render endpoint ID. Runs only when an explicitly labelled `[self-hosted, Windows, X64, louderme-isolated-audio-lab]` snapshot VM exists, never on GitHub's hosted runner, and never on push/PR. Uploads only console/metadata evidence for seven days, not PCM/raw audio.
- **Safety/availability truth:** no such machine/runner is currently attached or demonstrated; this workflow is a future controlled execution route, **not** a performed lab test. No output-device defaults are changed by our code, but Windows may choose new defaults on driver installation; VM snapshot rollback remains mandatory.
- **Current validation boundary:** documentation and workflow creation do not fulfill kernel driver test signing, reboot/installation, virtual loopback, physical audible or acoustic evidence; issue #48 remains open. Stable Windows+Android releases v0.1.11 unchanged.

## 2026-10-11 — Experimental native bridge: short-packet resampling and mono/stereo compatibility

- **Observed:** the streaming linear adapter previously threw `Resampler crossed an unreceived input frame` for a fractional sample that depended on the *next* WASAPI callback, and refused even deterministic mono→stereo/stereo→mono routing. Audio callbacks can be irregular; aborting on an ordinary block boundary is an avoidable instability.
- **Implementation:** `PcmFormatAdapter.Encode` defers only the incomplete fractional sample to the next callback using the existing previous-frame state; interpolated output remains sample-aligned and preserves accumulated fractional timing. Explicit mono→stereo duplicate-channel mapping and stereo→mono equal-weight averaging added; matched 1–8 channel paths remain unchanged, unsupported 5.1→stereo still fails closed. No change to the native C++ DSP ABI.
- **Regression:** `--check-formats` now includes irregular 1/2/3/7-frame and longer packets across 44.1→48, 48→44.1, 48→96 kHz; checks total output frame count, finite amplitude, inter-channel agreement and discontinuity bounds, plus exact mono/stereo conversion and unsupported multichannel rejection. The existing Windows `native-audio-engine-ci.yml` already runs this command. At edit time, current-HEAD CI must still pass; **no real sound hardware testing is implied**.
- **Limitations:** linear interpolation is not band-limited, and this does not solve sample-clock drift, high-order layouts, underruns, Bluetooth/hotplug or production microphone/acoustic sound validation. Stable LouderME Windows/Android v0.1.11 remains untouched. No release.


## 2026-10-11 — M2 Windows DSP bridge: streaming anti-alias downsampling (no VM)

- **Motivation:** the experimental WASAPI virtual-to-physical adapter resampled only with linear interpolation. When a higher-rate stream is downsampled (e.g. 96 → 48 kHz or 48 → 44.1 kHz), source content above the destination Nyquist frequency aliases into false lower-frequency tones. This is an avoidable audio-quality defect independent of virtual-driver installation.
- **Implementation:** introduce `StreamingDownsampleLowPass.cs` with a per-channel stateful, normalized Hamming-windowed sinc FIR, 47/63/127 fixed taps based on the rate ratio and cutoff at 90% of destination Nyquist, running before existing interleaved PCM resampling for downsampling only. Its memory/coefficients are allocated once at adapter construction; filtering operates in place on the callback-owned float32 copy, retaining history across arbitrarily fragmented callbacks. Matching rates and upsampling remain unchanged.
- **Device-free tests:** `PcmFormatAdapter.RunSelfTests` adds passband-versus-above-Nyquist RMS checks for 1 kHz versus 30 kHz (96 → 48 kHz) and 23.5 kHz (48 → 44.1 kHz), plus stereo channel isolation. Existing short-callback, 44.1/48/96 kHz, saturating PCM16, native C++ DSP and mono/stereo checks remain mandatory.
- **Verification:** Windows/Linux `native-audio-engine-ci.yml` is required at final PR SHA. CI PASS proves synthetic filter behavior only; it does **not** prove hardware latency, calibrated acoustic gain, production signed SysVAD installation or third-party application streaming. Driver issue #48 remains open and Windows v0.1.11 still uses legacy Equalizer APO.
- **Releases:** none requested; do not change installer/updater or Android v0.1.11.

## 2026-10-11 — M2 Windows: bounded clock-drift feedback, processing metering and memory optimization

- **Observed:** independent virtual and physical audio clocks may accumulate source/render queue drift; the bridge previously reported no per-callback processing costs, and logging every 250 ms added unnecessary overhead. `PcmFormatAdapter.Encode` allocated an oversized array then copied/resized it on each packet even on equal-rate no-correction output.
- **Change:** `AdaptiveBufferClock` estimates slow ±250 ppm resampling-frame-step correction from smoothed PCM queue occupancy, target approximately 50 ms after two seconds of warmup; synchronized atomic read/write preserves streaming sample phase across callbacks. `AudioProcessingTelemetry` records wall-clock work spent inside PCM processing callbacks, nominal audio duration, worst callback and number of callbacks taking longer than their audio duration. Metrics are reported once per second alongside queue occupancy and correction. No microphone, network logging, external device change or audio recording.
- **Efficiency:** matching sample-rate/no-correction output path allocates exactly the PCM output size and skips the second array copy/resizing. This removes a redundant allocation/copy in that case; it is not a proven user-visible CPU or latency reduction on a physical device.
- **Device-free tests:** `--check-timing` validates ±250 ppm bounds, rejects NaN buffer observations, tests synthetic independent sink clocks at ±160 ppm over 1,000 simulated seconds and validates timing counters. `--check-formats` tests exact same-rate PCM and ±250 ppm continuity, plus existing fragmented PCM/antialias tests. Both run in Windows .NET native bridge CI.
- **Evidence boundary:** queued PCM milliseconds and callback work-to-audio ratios are NOT measured acoustic latency or Windows total-process CPU%. No real signed driver or physical hardware is available. A true low-latency measurement, clock drift above 250 ppm, prebuffering/underruns, device changes and production driver signing remain open. Stable Windows/Android v0.1.11 unchanged, **no release**.

## 2026-10-11 — Windows experimental bridge: bounded audio overflow and hotplug recovery

- **Starting gap:** a full 250 ms `BufferedWaveProvider` made the capture callback discard the current packet with no burst policy and no monitor of zero-filled render reads. Device invalidation/physical playback interruption aborted the session without an optional bounded restart; reconnection to the wrong default physical output could create feedback or unexpected sound.
- **New `AudioQueueRecovery.cs`:** tracks consecutive overflows; drop-first-two policy, after a third contiguous overflow clear stale PCM and accept the latest signal. At most **two** flushes within a 30-second monotonic window; further bursts throw a recoverable route-interruption exception and stop the session or enter explicitly opted-in bounded restart. Tracks discarded source and flushed output frames separately. The `MonitoredRenderBuffer` wraps both NAudio3 byte-array and `Span<byte>` `IWaveProvider` read methods; it counts insufficient queued PCM before zero-filling, not actual acoustic underrun.
- **New interruption handling:** continuous bridge loop checks original source and output `MMDevice.State`, treats unexpected capture/render interruption as restart-eligible, and never switches to newly selected default devices. Explicit `--auto-reconnect --confirm-experimental` performs **two maximum retries** after a whole-session teardown; re-enumeration selects only the exact original endpoint IDs. Probes `--probe-route` and `--probe-virtual` never retry. Device selection/name mismatch, invalid PCM or native DSP errors fail closed.
- **Diagnostics:** once-per-second summary includes queue starvation reads, overflow packets, flush resets and separately tracked stale output frames. Source/output count and processing work metrics preserved. Queue-flush discontinuity, source silence, real hotplug, suspend/resume, fault handling in real drivers and audible latency are still untested without an isolated Windows hardware/audio endpoint.
- **Numeric CI:** `--check-recovery` enforces exact drop/flush/abort sequencing and 30-second reset, plus NAudio read instrumentation with/without queued PCM; existing C++ Linux/Windows and managed bridge timing, DSP, sample-rate and device-free tests remain. Final PR SHA checks and Android installed emulator regressions must pass before merge.
- **Release:** no driver installer, no VM, no new production version. Android/Windows stable v0.1.11 remains APO-backed.

## 2026-10-11 — Installer welcome, full EULA acceptance and user shortcuts
- Inno Setup desktop installer now shows Welcome and requires interactive acceptance of root `LICENSE` (full LouderMe proprietary terms), instead of relying on the desktop two-line license stub.
- Existing optional unchecked desktop shortcut and separate startup preference preserved. Added an unchecked user-requested postinstall bilingual taskbar-pinning guide via Notepad; no unsupported silent automatic taskbar pins.
- Exact-head desktop Windows installer CI and interactive wizard evidence pending; release/version unchanged. Shared contract authority: `michels-lab/Michel-Software-Standards/standards/WINDOWS_INSTALLER_EXPERIENCE_STANDARD.md`.


## 2026-10-11 — Native DSP EQ bypass de-click regression candidate

- **Found:** EQ enable/disable in the portable C++ audio engine previously switched between fully wet/dry signal in one PCM frame. With a boosted 1 kHz band this can create a sudden amplitude discontinuity even if the separate Boost gain is smoothed.
- **Candidate change:** AudioEngine now mixes dry and filtered PCM using a 5 ms exponential crossfade (existing gain smoothing coefficient), with no allocation or locks in process(). Filters continue updating through fade-out; a fully bypassed path skips biquads and snaps to exact dry output once the residual mix is <1e-7. Stereo/channel processing remains separate.
- **Regression:** New deterministic C++ test exercises wet baseline at a tone crest, first frame after EQ bypass, fully settled dry level, first frame of re-enable and silent right-channel isolation. Existing DSP gain/limiter/EQ/frequency tests remain mandatory in Linux and Windows CTest jobs.
- **Validation status:** PR candidate; current-head GitHub Actions CTest must pass before integration. This is synthetic DSP evidence, NOT real virtual-driver audio routing, physical click measurement, true-peak limiter validation or dynamic seven-band gain-change smoothing. Those remain open in #48.
- **Release:** no installer/APK/update channel changes and no release authorization; stable LouderME v0.1.11 stays unchanged.

## 2026-10-11 — Prevent cross-app Windows installer/update channel leaks

- **Finding:** Desktop Inno Setup still pointed AppSupportURL/AppUpdatesURL to the personal Michel's Life release repository even though LouderMe now publishes to its own `michels-lab/LouderME-Releases`. The updater also silently fell back to a shared legacy `michel-s-life-releases` feed on a canonical-feed error and did not validate `manifest.product` or publisher URLs before installer download.
- **Fix candidate:** Inno Setup publisher/support/update URLs now all belong to Michel's Lab and LouderME-Releases; new Windows builds use only the dedicated LouderMe feed and never silently switch to another app's feed. Manifest validation explicitly gates schema 1, product `LouderMe Desktop`, stable Windows-x64 channel, strictly HTTPS GitHub release asset/tag URLs rooted under `/michels-lab/LouderME-Releases/`, well-formed SHA-256 fields and parseable version. Downloads and opening release pages repeat the trust check (fail closed), without altering already-installed legacy binary behavior.
- **Regression:** Add headless `--check-update-contract` self-test for valid feed and bad product, platform, beta channel, HTTP, wrong host, Michel's Life repository, checksum and version. Add dedicated PowerShell source/installer guard invoked in normal Windows desktop build CI AND future release CI.
- **Validation status:** candidate branch; installed Windows packaging/build/test CI must pass at exact PR head before merge. No release notes version bump or auto-publication requested. Existing live LouderME-Releases desktop manifest was independently checked to declare `product: LouderMe Desktop`, `platform: windows-x64`, `channel: stable`, and v0.1.11 asset URLs in the dedicated repository.


### Android follow-up — dedicated sideload release identity

- **Audit:** Android `DirectUpdateConfig` also retained a fallback to `michels-lab/michel-s-life-releases`. Its JSON parser previously accepted manifest records without checking schema, app ID or channel before a download, although APK package/certificate/sha checks occurred afterward.
- **Fix:** New builds fetch only `michels-lab/LouderME-Releases/main/louderme/latest.json`. `DirectUpdateManifest.fromJson` requires schema=1, appId=`com.michelslab.louderme`, channel=`sideload`, HTTPS GitHub asset URL rooted in this app's dedicated release repo, a positive versionCode, semantic versionName and 64-character hex checksum. Cached manifests are revalidated before downloads/install attempts. Existing Android certificate continuity verification remains intact.
- **Regression:** `DirectUpdateManifestTest` checks the official release URL and rejects Michel's Life repo, wrong owner/host/protocol, URL query, opaque URI, bad digest and malformed versions. CI must run Play + sideload unit tests and installed emulator visual smoke on exact PR SHA; no user hardware evidence or new release claimed.

## 2026-10-11 — Native C++ live EQ slider de-click candidate

- **Finding:** Although EQ on/off now crossfades (PR #65), changing any of the seven EQ band gains still reconfigured the active biquads and cleared their state instantly. A change from +10 dB to -10 dB at 1 kHz could create a hard transition during music playback.
- **Candidate fix:** preallocate a second filter bank at construction, copy old filter coefficients/history into it when an active EQ value changes, reconfigure the primary bank and crossfade the two wet outputs over the same 5 ms exponential envelope. Retain the prior dry/wet on/off ramp; no allocations, mutexes or OS devices in process(). Skip dual processing after ramp reaches unity. Leave unchanged settings alone.
- **Regression:** new deterministic 1 kHz peak-transition test verifies that the first sample remains near the previous +10 dB response, eventual -10 dB settling and no stereo right-channel bleed. Windows/Linux native DSP and managed bridge tests plus Android regressions must remain green at exact PR SHA.
- **Limitations:** only synthetic PCM; very rapid consecutive band changes while a previous 5 ms transition is unfinished can rebase its old bank and are not yet a measured click-free physical guarantee. No Windows system-wide driver/audio-routing claim, no release/installer change.


## 2026-10-12 — Rapid EQ off/on toggle state regression

- **Finding:** EQ bypass already crossfades over 5 ms, but the off→on path reset biquad history even when no audio frames elapsed between the two UI events. Resetting the wet bank while current EQ mix remains nonzero can introduce discontinuities.
- **Change:** Only reset the dormant filter bank when re-enabling from fully settled dry bypass (`currentEqMix_ == 0.0`). A rapid reactivation retains running filter history and reverses the existing wet/dry envelope. No changes to audio callback allocations or locks.
- **Regression:** A deterministic test warms two equalized DSP engines, instantly off/on toggles one without intervening frames and requires sample-by-sample output equality with the untouched reference. Linux and Windows CTest, managed bridge and Android CI remain required before merge.
- **Scope:** Synthetic evidence only; Windows native global endpoint routing, physical click tests and signed driver still pending under #48. No stable release authorized.

## 2026-10-12 — Synchronize shared agent contract 2026-10-12.1

Updated only the managed blocks in AGENTS.md and .github/copilot-instructions.md from the master canonical source; all local constraints remain unchanged. Body SHA256: 67279f7a0ea27a6212d58d81fe985537e830a974f4a9d73e2759f06177a2af6e. This brings shared installer and independent CI work policy to the current version. No product source, version or release changes. Master coordination reconciles expired reservations separately; ongoing native audio development and hardware validation remain independent. Exact-head Android CI is required before integration; desktop workflow excludes documentation-only changes.

## 2026-10-12 — v0.1.12 conditional maintenance release candidate

- **User approval:** explicit authorization to finish applicable repository work and release when safely validated; this is NOT authorization to ship test-signed kernel drivers or claim experimental global audio works.
- **Release scope:** Android Play + Direct v0.1.12, versionCode 13; Windows Desktop v0.1.12. Includes product-specific updater isolation and security validation from PR #66, current Android UI/volume/boost surfaces, and Windows installer metadata. Native C++ DSP changes from PRs #65, #67, #68 remain separate experimental source architecture, not shipped as Windows system-wide audio driver.
- **New final-artifact gate:** the source Android debug emulator capture remains, plus a new main-only release verification after APK signing. CI downloads the actual stable signed APK artifact, confirms its SHA-256 sidecar, installs that exact package on an emulator, captures Home/About at two viewports, verifies screenshots/manifest and source SHA, then verifies every shot's artifact digest against the signed APK. The Android source publisher is blocked until this job succeeds.
- **Windows requirements:** version and notes together, existing Windows build/test/real install/launch/uninstall/visual check and publisher-isolation gate; do not publish unverified installer. No claim of Authenticode signature or an actual native virtual driver.
- **Signer continuity:** Android Direct certificate SHA-256 pinned to owner-approved v0.1.11+ value (public metadata only). Never put keystore/passwords in repository. Android v0.1.10 or older must reinstall due historic signer change; v0.1.11 should update to 0.1.12 in place after this release passes gates.
- **Unresolved issues:** #48 real Windows physical native routing and signed driver; #46 own DSP integration and Android permissible sessions; #40 legacy signing-vault review; #33 review complete only after final signed Android and shipping Windows artifact evidence is proved. Hardware evidence is not implied by emulator/synthetic CI.
- **Release status:** candidate on release branch, not yet public until exact-head CI succeeds, both source releases have matching versioned assets, and dedicated LouderME-Releases unified publisher verifies both packages and updates both stable manifests. Record the final publication results separately once verified.

## 2026-10-12 — Unified LouderME v0.1.12 public release verified

- **Source commit:** `ed0bd6da54c022ac05eba0b3760361f4bce056ff`; source tags `v0.1.12` (Android) and `desktop-v0.1.12` (Windows) both resolve to this commit. Source GitHub Actions runs `38217270239` (Android) and `38217270238` / `38217270242` (Windows) passed. The Android release pipeline installed the **signed APK itself** in emulator at two viewports and passed the Home/About integrity gate.
- **Public publisher:** `michels-lab/LouderME-Releases` workflow run [38231448218](https://github.com/michels-lab/LouderME-Releases/actions/runs/38231448218) passed, publishing [unified Android v0.1.12 + Windows v0.1.12](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.12-desktop-v0.1.12) with all six APK/EXE/SHA-256 assets.
- **Feeds:** `louderme/latest.json` now advertises Direct Android versionName `0.1.12`, versionCode `13`, APK SHA-256 `0947e7f6b21f4c5beb10ebebe914d3420586504aa0bac7de42d1a565625a68a7`. `louderme-desktop/latest.json` now advertises Windows `0.1.12`, Setup SHA-256 `9bc5def136fc35d01317e9892d599f6aefe5701758fafbf20941c0b459707501` and Portable SHA-256 `b18953af1fbd5d023a828c37eb8b691b1ee88297e91fa9ab6e684de670dcd324`. Public release asset digests matched source asset digests.
- **Signing:** the source release gate verifies the owner-approved permanent Android Direct signer from v0.1.11; in-place Direct update v0.1.11→v0.1.12 is expected, while v0.1.10 or older requires uninstall/reinstall due to different signer. Physical installed update path is not yet observed.
- **Outstanding:** real physical Android boost/EQ tests; Realtek/Bluetooth/HDMI Windows APO behavior; hardware driver/latency/CPU tests for experimental native DSP route; Windows Authenticode; user post-release visual review. Do not claim native global routing is shipped. No Play Store publication implied.

## 2026-10-12 — User reports Windows v0.1.12 UI responds but audio does not change (P0)

- **Observed by owner:** Windows LouderMe launches and GUI controls respond, but Boost/EQ audibly do nothing. Treat v0.1.12 as NOT physically verified for sound processing; the successful packaging, visual and installer CI tests did not certify audio effect. User supplied a screenshot; do not infer the exact device routing or Equalizer APO attachment from the screenshot alone.
- **Code-level diagnosis:** Desktop Boost/EQ only write a managed `LouderMe.txt` Equalizer APO include; the app returns early if APO is absent, Program Files permissions may block writing, and the original `GetStatus` marked 'linked' from a substring in `config.txt`, not an attached processing endpoint. The 100–250% number and animated waveform are *target settings*, not evidence of altered sound. Windows endpoint volume remains a separate 0–100% OS control.
- **Fix candidate:** detect active (not commented) Include and exact saved settings on disk, distinguish NOT ACTIVE / NOT APPLIED / CONFIG WRITTEN BUT SOUND NOT VERIFIED, add explicit one-time consented UAC bootstrap for the managed APO include and scoped Windows-user write permission on `LouderMe.txt` only, preserve independent user `config.txt` and first-use backup, keep configuration read-only from UI unless requested. Provide Copy audio diagnostics for physical triage. No system device default, driver, audio recording or native routing changed.
- **CI proof requested:** Windows build, installed launch, compact layout, original installer smoke, independent device-free APO contract test (missing engine, commented include, preservation, stale settings, update, no duplicate include); Android unaffected.
- **Remaining blocker:** an installed Equalizer APO package and its attachment to the real Windows playback endpoint, plus real-device A/B audible/signal loopback proof. Native C++ engine and driver remain experimental and do not process global playback in stable Windows. No source release, public release or version bump until true audio behavior is verified. This branch cannot honestly be described as a complete fix to the user's silence without real-PC evidence.

## 2026-10-12 — User-operated negative-gain audio path proof candidate

- **Motivation:** 'APO configured' cannot prove that a real Windows application plays through the device to which Equalizer APO is attached. The owner reports sound unchanged despite moving the LouderMe controls.
- **Added diagnostic:** explicit opt-in **Test audio path** action, active only with valid LouderMe configuration, temporarily appends -18 dB to the managed APO file for four seconds while the user plays sound and automatically restores the current persisted settings in `finally`. The dialog asks whether attenuation was audible. A negative (quieter) probe limits risk compared with applying an unsolicited positive 250% gain. The routine uses no microphone, recording, network or driver change.
- **Reporting:** user response is included in the Copy audio diagnostics snapshot (reported yes/no, not a measured acoustic value). 'Yes' suggests that the processed APO route is in use; 'No' indicates the actual output route is unproven, not that volume slider mathematics are wrong. Test success in synthetic CI validates file write/restore only, NOT audibility. Manual physical Windows verification remains blocking.
- **Release:** no new release/version until physical owner proof; the app must not claim globally working 250% from this simulated test alone.

## 2026-10-12 — Inactive DSP controls are not presented as functional

- **UI contract fix:** when Equalizer APO is absent, Windows output master volume remains available but Boost enable, its slider/quick levels, EQ enable/preset and all seven bands are disabled; the warning explains which separate backend is missing. Refresh engine restores interaction after detecting an installation.
- **Interaction fix:** selecting non-neutral Boost above 100% automatically checks Enable global boost; choosing an EQ preset or changing an EQ band automatically checks Enable equalizer. The actual file-processing/permission and real endpoint attachment gates remain separate and visible, so selecting a percentage cannot falsely certify audible amplification.
- **Remaining:** Windows actual playback test on the owner's device is still required; do not infer acoustic effect from screenshots, file writes or green CI alone.

## 2026-10-12 — Windows v0.1.13 owner-authorized release candidate

- **Authorization:** owner explicitly directed that functional checking happens by installing from the official GitHub Release, not Actions artifacts. Release Windows test build as soon as exact candidate build, APO contract, installed UI and installer smoke gates pass; do not wait for owner hardware verification **before** making a testable installer available.
- **Scope:** Windows v0.1.13, includes P0 PR #73 (inactive Boost/EQ behavior, explicit APO connection, Windows permission bootstrap, -18 dB temporary audible test and copyable diagnostics). Native Windows system-wide virtual-driver DSP is not shipped. Android stays at v0.1.12.
- **Gate:** Desktop source release workflow must pass installed launch/uninstall and final rendered evidence, exact APO contract checks and checksum generation, then create an immutable `desktop-v0.1.13` source release. Dedicated public publisher combines Android v0.1.12 unchanged with Desktop v0.1.13 and advances only the Desktop updater version.
- **Limitations:** official installer remains dependent on separately installed/attached Equalizer APO. Actual physical audio A/B test requires the owner's PC after release. Mark the audible-audio bug #74 as open until proven; do not claim 250% effective without sound evidence.
- **Status:** release candidate staged for CI; no source/public release claimed until verified links, release assets and manifests are present.


## 2026-10-20 — Orden permanente GRANADA GRANDE (gobernanza; no release)

- El propietario exige bloques **más grandes y ambiciosos**, con entregables relacionados y funcionamiento de extremo a extremo. Vigente el protocolo maestro en `michels-lab/Michel-Software-Standards/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md` y la copia local `.michelslab/GRANADA.md`.
- Para el siguiente comando GRANADA: leer HEAD, issues, PR abiertos, claims y este log; escoger un paquete de **tres o más entregables sustanciales relacionados cuando haya alcance real**, incluyendo implementación, prueba del flujo principal, errores/reintentos y validación. Un solo P0 indivisible puede ser suficiente; no inventar trabajo artificial.
- Si cualquier parte está ocupada por otra rama, requiere equipo físico, una cuenta de proveedor, resultados científicos que solo existen en el portátil o autorización del propietario, **aparcar con evidencia y pasar a otra subparte independiente**. Conservar identidad visual, datos, credenciales y estándares de publicación.
- Registro obligatorio: A/B/C con estados separados, ruta/PR/sha, QA **ejecutado** (no simplemente escrito), bloqueos, recuperación, reentrada. Esta actualización de política **no significa ninguna funcionalidad del producto implementada, probada ni publicada**.
- Repositorio: `michels-lab/LouderMe`. En los siguientes bloques aplicar este alcance sin modificar los PR activos o trabajos no relacionados.

## 2026-10-21 — Operación Granada: LAB single-use evidence (source change, not released)

- A. Evidence freshness: require previously nonexistent evidence directory and fresh GUID lock before privileged installation; manual VM workflow uses distinct run ID / attempt folder.
- B. Write-once proof: replace overwritable positive/negative, log, metadata and ratio output with atomic FileMode.CreateNew. Probe rejects inconsistent lock or preexisting phase artifact.
- C. Privacy and negative tests: redact WASAPI endpoint IDs from archived/printed runner traces, retain raw IDs in memory for routing; add pure no-device fixture for reuse, collisions, file preservation and redaction.
- Scope: LouderMe Windows audio only; no other app or OpenFOAM research rules. Branch: granada/lab-evidence-single-use-20261021.
- Exact-head CI: pending at writing; do not claim runtime/signed driver hardware PASS. Signed VM, physical audio and universal third-party integration still unverified (#46/#48).
- Public release unchanged: Android v0.1.12 + Windows v0.1.13; no release candidate. PR #95 previously merged at fad832a9af0a3fedde1f72e052d03625a74a5496.

## 2026-10-21 — Granada: 7-band native EQ contract audit (separate source PR)

- Root cause: native C++ EQ centers `60/170/310/600/1000/3000/12000` did not match public Android/Windows UI `60/150/400/1000/2500/6000/12000`. Native 1-kHz synthetic tests also mistakenly used index 4 instead of product index 3.
- A. Align **experimental** native `AudioEngine::CenterHz` only; no shipping APK/EXE UI or Android device EQ changed.
- B. Test real synthetic response at each of seven center frequencies at 48 kHz, preserve existing bypass/live click-attenuation/channel tests; correct Windows bridge C# 1-kHz index.
- C. Add permanent Python source-contract guard comparing three product source arrays and wire into native CI; Android/Desktop EQ source changes also trigger verification. Detailed root-cause and limits: `docs/audits/GRANADA_2026-10-21_NATIVE_EQ_PARITY.md`.
- QA: exact-head checks to be recorded on PR; physical device and driver acceptance not performed. No stable release or version bump. Issue #46/#48 remain open.

## 2026-10-22 — Granada: Windows listening-test interruption recovery (source branch)

- **Defect:** `ApplyDiagnosticAttenuation` appended -18 dB to Equalizer APO and relied entirely on `finally`. A killed/crashed app could leave this attenuation in effect indefinitely until someone manually rewrote `LouderMe.txt`.
- **A — Recovery:** a distinctive tagged, temporary -18 dB segment is restored when the app next opens, but only when the complete file matches generated LouderMe config for saved settings. The old v0.1.13 unmarked suffix is recovered only with an exact entire-file match.
- **B — Data safety:** third-party changes within a tagged probe are never overwritten by automatic recovery, the finally handler, or later ordinary Apply; show a warning rather than claiming processing works.
- **C — Regression:** `--check-apo-contract` covers crash-style omission of finally, repeat no-op, manual-file conflicts, normal Apply refusal, legacy exact match, legacy foreign edit, and ordinary configuration. No physical audio proof.
- **PR / CI:** `granada/windows-apo-probe-crash-recovery-20261022`; Windows desktop CI is mandatory before merge. No version bump, driver release or public update. Details in [audio recovery audit](docs/audits/GRANADA_2026-10-22_APO_DIAGNOSTIC_RECOVERY.md).

- **D — Interacción durante la prueba:** clonar la configuración de Boost y siete bandas al iniciar la atenuación, suspender los controles Boost/EQ durante esos cuatro segundos y restaurar contra la copia exacta. Nueva regresión impide recuperar usando ajustes mutados durante el test.

## 2026-10-22 — Granada: external-app WASAPI route null dereference (source only)

- **Root cause:** external-app `--probe-app-route` creates no internal `sourceToneOutput` or `toneStream`, but the shared `provePhysicalRoute` branch called `sourceToneOutput.Init(toneStream)` anyway, throwing before `EXTERNAL_SOURCE_READY` and blocking both positive and no-source controls.
- **Fix:** `PhysicalRouteStimulus.Initialize` selects exactly one route: internal tone only when `--probe-route`; external app must remain external. The real monitor setup now uses that mode guard.
- **Regression:** `--check-route-tone` runs additional hardware-free lifecycle fixtures: null internal tone for external-app, exactly one internal initialization for own-tone mode, reject missing/mixed modes. Exact-head Windows native CI required.
- **Release:** no public update, device installation, signed virtual driver, physical playback or user-route switch. Hardware integration remains #46/#48. Detailed audit: `docs/audits/GRANADA_2026-10-22_EXTERNAL_AUDIO_NULL_ROUTE.md`.

## 2026-10-22 — Granada: Windows stable maintenance 0.1.14 packaging (proposed release gate)

- Implemented safe crash recovery in PR #101, merged into main at `113fd10c5891053e1207f1ef577f13edb755d8cb`, with Windows installer/APO and Android CI passing at exact PR source.
- Proposed a Windows **stable maintenance** bump from `0.1.13` to `0.1.14` in the existing desktop project version metadata, plus `desktop/releases/v0.1.14.md`. No Android version/signing/app UI change. The experimental native global-audio driver is *not shipped*.
- Release trigger: new `desktop/releases/v0.1.14.md` committed to main would start the source repo's actual Windows stable release workflow. Do not treat proposed notes, source CI or a package artifact as a published release; verify installer self-tests, installed screenshot evidence and checksum sidecars at the exact release source SHA.
- Unified distribution remains Android 0.1.12 + Windows 0.1.13 until an authenticated `desktop-v0.1.14` source tag, four real Windows release assets, and a separately validated public LouderME-Releases bundle exist. Do not update public manifests prematurely or reuse existing tags.
- The −18 dB recovery is deterministic file-level protection, not actual measured loudness, own OS audio routing or signed driver integration. The user-reported issue of no audible global Boost on Windows remains under #46/#48.

## 2026-10-23 — Granada: restore official LouderMe Windows wordmark and icon (v0.1.15 planned)

- **Owner screenshot evidence:** dark main header shows generic four-tile Windows icon and a wave covering the first letter of `LouderMe`, reading `auderMe`. This is NOT the approved product lockup.
- **Confirmed root cause:** header used a manually composed `WaveformMarkControl` (150 px minimum) in an 88 px column alongside an independent Segoe UI title. Product official branding is already in `app/src/main/assets/branding/louderme/official-lockup.svg`, sourced from `Michel-Software-Standards`.
- **Fix:** render exact official lockup SVG to an embedded PNG during existing ImageMagick Windows branding stage, show in Main/Splash/About on a light plate to preserve approved dark-navy wordmark. Explicitly embed and use official `LouderMe.ico` in Main, About, Developer window titlebars.
- **Regression:** real WinForms compact layout at 480 and 600 px must check lockup visible and disjoint from About, PNG dimensions/palette and source logo text/geometry, generated ICO and embedded resources. Installer build and final Home/About screenshots must PASS on the exact SHA before merging/releasing.
- **Release:** unique Windows v0.1.15 maintenance candidate (not RC); current verified stable public bundle remains Android 0.1.12 + Windows 0.1.14 until actual source + unified publishing succeed. Audio engine, EQ, Android source and SysVAD work untouched. Detailed audit: `docs/audits/GRANADA_2026-10-23_OFFICIAL_WINDOWS_LOGO.md`.

## 2026-10-24 — Granada: urgent Windows UI regression repair (About, dark logo, interactive EQ)

- Owner screenshots of public v0.1.15 proved an unacceptable regression: About cards collapsed to narrow blank columns, canonical logo was rendered on a glaring white panel in otherwise dark UI, and seven-band EQ looked like a static numeric form rather than a usable graphic instrument.
- Root cause of About: `FlowLayoutPanel` card `Panel AutoSize=true` enclosing `Dock=Top` AutoSize table caused sizing feedback and a visually empty card. Set explicit card width and measured height from child preferred content, preserve existing scroll and About functions. Added real `AboutForm.AssertVisibleContent` for all 4 sections, called in Windows screenshot CI before any screenshot is accepted.
- Dark brand: **derive** transparent dark logo from the approved official SVG, changing only inaccessible navy text/tagline colors to readable white/muted color. Preserve waveform, geometry, official font and blue. Reuse across Home, About, Splash. New bitmap CI checks dark asset is actually transparent and includes recognizable light + blue.
- EQ: custom graphic becomes an interactive 7-node / 7-track curve with visible 0 dB reference, dB and frequency labels, pointer dragging at 0.5 dB increments. Existing numeric controls, presets, exact frequency mapping, gain persistence, and the current Equalizer APO application logic remain the source of truth.
- QA gate: exact-head Windows compile, interactive About render test at 600/900 viewports, Home/About screenshot artifacts and installer launch, existing APO + Developer checks, Android nonregression; no immediate update to public installer, no phantom image mockup, no native-driver audio proof.

## 2026-10-24 — Granada: Windows v0.1.16 visual maintenance release preflight

- Owner-reported Windows v0.1.15 regressions addressed by main merge PR #107 (commit `796c857e5128d4fbfa120e6e1eb091f0f7dbced8`): collapsed About, white logo sticker and form-like seven-band EQ. Additional QA found first-open scroll clipping and a magenta Michel's Lab author graphic; both were fixed before merge.
- Inspected actual installed WinForms screenshots from exact PR head `0ec3deec251ee90a170c0b9b8f3b46038b13c115` (Windows run `40117533908` successful): Home, About and EQ, each 600×520 and 900×700, with screen-capture manifest SHA-binding. Android emulated install and Developer audit run `40117533782` also passed. Do not use screenshots as evidence of physical audio performance.
- New release packaging assigns Windows-only v0.1.16 with standalone notes `desktop/releases/v0.1.16.md`. No Android version/signing change. This staged source PR must first PASS Windows installer and Android nonregression CI at its **own** exact head. Merging source notes triggers source Windows stable release; verify tag `desktop-v0.1.16` maps to exact merge SHA and all four EXE/SHA-256 assets.
- The official unified distributor must then separately preserve signed Android v0.1.12 and publish a **new** immutable Windows v0.1.16 bundle with six assets/updater feed checks. Existing Windows 0.1.15 and older public releases must not be overwritten. No RC and no native driver shipped.

## 2026-10-26 — Granada: exact Windows About author/logo/header fixes (QA pending)

- Owner's v0.1.16 screenshots show four gaps in shipping UI: About portrait stuck at 96×128 px, Michel's Lab official lockup replaced with plain text, product title crammed/clipped, Home logo visually centered in a 100%-width PictureBox.
- Applied surgical WinForms fixes on branch `granada/windows-about-author-brand-header-20261026`: fixed-width 308px left header logo / flexible spacer / right About; About title gets explicit 70px height and adequate padding; author photo is 196×250 wide or 148×194 compact and studio lockup is restored as approved PNG prepared for the exact dark card surface, not reconstructed from text.
- CI must verify canonical logo not blank/magenta, real portrait and lockup visibility at 600px/900px, no clipping, all existing Home/Equalizer/APO/Developer tests and Android nonregression. Do not merge or release until verified actual runtime screenshot results.
- Full findings and gate: `docs/audits/GRANADA_2026-10-26_WINDOWS_ABOUT_AUTHOR_AND_HEADER.md`. Public stable version remains Windows 0.1.16 / Android 0.1.12. No native audio/hardware claims.

## 2026-10-26 — Granada: package canonical author branding and left-header fixes as Windows 0.1.17 (release gate)

- Visual source fix PR #109 is merged at `70a31562f2fe08955977cfe094411df84b96f4d6`; Windows CI `40397119450` and Android installed emulator/Developer CI `40397119448` completed SUCCESS at exact head. Six real Windows Home/About/EQ screenshots were inspected: large author photo, actual gradient Michel's Lab approved lockup, full product title, LouderMe left header and right About.
- Original parent-brand PNG in private standards repo and vendored LouderMe source have the **same Git blob SHA** `7fd48093968b31ddacd3098f5b15d962de580652`; released builds no longer need cross-repo access. The old damaged PNG is not embedded in Windows EXE.
- Windows-only version metadata staged for **v0.1.17**, notes in `desktop/releases/v0.1.17.md`. Do not merge/release until exact-head Windows installer/portable + six real screenshots and Android QA pass. After source tag and four checksummed Windows binaries, dedicated public bundle may update Windows only while retaining exact original signed Android 0.1.12 bytes.
- Stable public tag continues Android 0.1.12 + Windows 0.1.16 until the full source and distributor gates succeed. Physical Windows output and experimental independent audio driver remain unverified.

## 2026-10-26 — Granada: fix exact Windows v0.1.17 release gate drift after merge

- **A — integrated:** PR #110 Windows-only version 0.1.17 merged into `main` as `e3338e88f68e971a0a4678d165a98afe0a08c3b8` following exact-head Windows `40398535260` and Android `40398535087` full SUCCESS, including actual installed UI evidence. **This merge is not publication.**
- **B — release blocker:** source publishing run `40400827387` failed in the static `Restore, build and validate` contract **after .NET build succeeded without warnings**. Root cause: `.github/workflows/release-louderme-desktop.yml` still used `MichelsLabLockup` old About token and approved the legacy corrupted bitmap, whereas the new About implementation uses the byte-verified `MichelsLabCanonicalLockup.png` plus `MichelsLabDarkLockup`.
- **C — recovery code:** on isolated `fix/granada-windows-017-release-brand-gate-20261026`, synchronize release workflow brand hash/About checks with tested Windows build, add read-only publishing-vs-build parity verifier and negative cases, include in both Windows CI and release CI. Edit v0.1.17 notes to trigger a **new exact-source release attempt only after merge and CI**, preserving unique tag, immutable source, checksum and unchanged Android signer.
- **Safety:** no unverified installer, no public feed update or v0.1.17 release was claimed during failing run. No DSP/physical audio change. PR #111 native experimental evidence QA completed successful on all three workflows after rerunning the unrelated emulator navigation failure; do not let that source-only work alter the v0.1.17 release SHA.
- **Reentry:** PR of this fix must pass Windows PR build + Android real emulator and Developer regression; then merge, require new Windows source release + four assets/SHA-256, verify source tag exact SHA, then separately advance public LouderME-Releases with an identical Android v0.1.12 asset.


## 2026-10-26 — Granada: reject false-positive external-app Windows audio proof (native source branch)

- **Isolation:** branch `granada/native-positive-route-proof-20261026` from LouderMe main `1bcb533c`. Concurrent PR #109 owns Windows About/header/branding, untouched by this block.
- **Defect:** external-app probe accepted generic success text and partial 440 Hz amplitude/coherence data. It did not bind that PASS to a unique bridge readiness, separately completed source process, a full real physical monitor report with virtual/physical PCM frames and zero drops. The final 100/150 ratio manifest gate was also missing those frame counters.
- **A — source completion and signal validation:** new `PositiveSourceCheck.ps1` verifies separate-app exit, full source PCM completion, bridge scoped success, one unique complete WASAPI record, coherent nonzero 440 Hz, RMS/peak and zero drops. Pure parser: no driver/device operations.
- **B — end-to-end lab handoff:** `probe_independent_app_route.ps1` uses that parser to fail closed before persisting PASS; session-bound JSON now includes measured physical and source frames.
- **C — final ratio provenance:** `IndependentGainCheck.ps1` requires coherent frame and source counters for BOTH 100% and 150% phases, preventing fabricated amplitude-only success.
- **D — regression:** `test_PositiveSourceCheck.ps1` covers 27 false positives; extended `test_IndependentGainCheck.ps1` covers missing/fractional/dropped/phantom frames; existing Windows native workflow now triggers on new files and runs these fixtures.
- **Quality status at writing:** code committed on isolated branch. Exact-head Windows GitHub CI and PR reviews still required; do not claim unit tests executed locally (no PowerShell runtime in this environment). No physical VM, signed driver, actual owner device/audio A/B proof, merge or stable release claimed. Hardware acceptance remains #46/#48; public bundle Windows 0.1.16 + Android 0.1.12 unchanged.
- **Reentry:** after CI, inspect positive parser fixtures and physical route logs/manifest contract; only merge when tests pass, then physically qualify signed isolated VM setup separately. Full audit: `docs/audits/GRANADA_2026-10-26_INDEPENDENT_AUDIO_POSITIVE_EVIDENCE.md`.

## 2026-10-26 — Granada: conflict-safe native QA integration after v0.1.17 publication

- The original native-only PR #111 passed DSP, SysVAD derived-driver CI and the Android emulator/Developer test on exact source head `637500ef0cb1cd557649ba90339dbf7a710408b4`, but it conflicted with later Windows v0.1.17 release log entries on `main`. GitHub returned HTTP 405 for the first merge attempt; no force merge was used.
- To retain ALL Windows v0.1.17 publication audit records, the native implementation/test/audit files were copied byte-for-byte from the PR #111 reviewed head into `granada/native-pcm-evidence-rebased-20261026`, newly based on the latest `main`. Existing source-file blob SHAs were checked against PR #111's original base before copying (no native path collisions). The old source log was appended here instead of replacing the product history.
- The official unified public stable release is Android v0.1.12 + Windows v0.1.17, already verified against source and public artifacts and both updater feeds. This PR makes no version, UI, release or public distribution change. Real signed-driver/physical third-party audio acceptance remains open (#46/#48).
- New branch must pass exact-head native DSP/virtual-driver and Android nonregression CI again prior to merging. No additional stable release is needed for source-only LAB validation.


## 2026-10-27 — Operación Granada: honest WASAPI render-consumed PCM proof (#46/#48)

- **Current stable:** Android 0.1.12 + Windows 0.1.17 remains the officially verified unified release. No release/version bump, driver install or user data touched in this block.
- **A — cleanup:** redundant old visual Windows About/EQ PRs #105 and #106 closed as superseded by merged #107 (and final official branding #109). No obsolete code was merged.
- **B — root cause:** bridge label `physicalEmitted` counted PCM at queue insertion (`outputFrames`), not actual WASAPI render-provider consumption. NAudio `ReadFully` can also return zero-padded empty frames; it must not be mistaken for queued PCM. External 100/150 frame checks therefore allowed an ungrounded emission counter.
- **C — functional changes:** `MonitoredRenderBuffer` counts real queued bytes provided to WASAPI callback separately from silence padding for both array/Span reads; full/partial/empty read tests. Physical route now prints distinct `physicalQueued`, `renderConsumed`, `starvedRenderReads`; demands minimum one second of render-consumed output and `renderConsumed <= physicalQueued`.
- **D — chain of evidence:** independent source/physical loopback parser, no-source negative control, session JSON, and final 100/150 gain acceptance enforce the new frame counters. Negative before/after controls reject any unexpected virtual or output PCM; obsolete `physicalEmitted` proofs cannot be used as passes. New adversarial fixtures and Python static regression.
- **E — QA/reentry:** new CI at exact PR head pending at initial coding. Require successful Windows native and PowerShell proof fixtures, virtual driver source/WDK jobs and Android installed emulation/Developer checks before merge. **No actual installed lab hardware, trusted driver signing or acoustic SPL claim.** Audit: `docs/audits/GRANADA_2026-10-27_RENDER_CONSUMPTION_PROVENANCE.md`. Owner's target of real independent system-wide Windows enhancement remains blocked until separate signed-device/physical acceptance.


## 2026-10-27 — Granada continuation: default render route protection for disposable Windows driver lab

- **Merged first:** native source QA PR #115 merged to `main` at `7c145e739005213c2488af5430efc0e2604deeca` after full exact-head native C++/managed Windows+Linux, SysVAD WDK/INF/CAT, Android installed UI/Developer CI all SUCCESS. This corrected the false `physicalEmitted` queue-only metric and added actual render-read provenance. The stable public Windows 0.1.17 / Android 0.1.12 release remains unchanged.
- **New safety hazard:** Windows may reassign its Console, Multimedia and Communications default playback identities automatically when a PnP render driver is installed. The old disposable-VM test explicitly did not call SetDefault, but lacked objective pre/post verification, so its manual "check after uninstall" was not adequate.
- **A — actual metadata sensor:** explicit single-purpose `--default-render-fingerprint` option queries the three real default WASAPI render roles, refuses missing/inactive defaults, and emits one SHA-256 of ordered identities without raw endpoint names, device IDs, sound capture or OS mutation.
- **B — fail closed before playback:** disposable-VM helper captures this hash before `devcon`, checks after PnP before initiating any physical sound, again after the separate-app gain proof, and in `finally` after driver removal. Unknown/changed hash is a hard LAB failure and VM snapshot reversion warning; no automatic replacement of user-selected device.
- **C — safer ownership:** once a root instance is identified, `pnputil` removes only that exact created instance. Ambiguous partial installation of multiple root instances no longer sweeps them all; halt with VM-snapshot recovery.
- **D — QA:** pure guard PowerShell adversarial fixtures (14 cases), native Windows CI hook/script parser, static SysVAD Python contract checks for default guard placement and signed-lab scope. All actual audio/hardware evidence still PENDING; no signed production driver/physical PCM/default device acceptance claimed.
- **Full audit:** `docs/audits/GRANADA_2026-10-27_DEFAULT_RENDER_LAB_GUARD.md`. Reentry: new PR exact-head Windows-native/DSP CI + WDK/INF source CI + Android installed/Developer nonregression; merge only if all pass, without producing a stable installer or changing Android signature.


## 2026-10-27 — Operación Granada: Windows Developer Edition notes backup/restore (#77)

- **Audit of existing features:** Windows Developer already launches separately, shares real app engine/UI, isolates `LouderMe.Developer` local files, offers live section annotations, local read-only audit and reviewed JSON/AI export. Android Developer already has owner-controlled note backup/import with conflict preview. No provider login exists in the public LouderMe app, so no fake sign-in is introduced.
- **A: Real Windows UI parity:** add **Backup notes** and **Restore notes** to the actual Developer WinForms inspector. Backup requires privacy warning and owner-selected save location; JSON retains notes, stable UI target, severity/status and creation/update timestamps exactly. Destination may be a user-selected synced folder: never automatically upload or share.
- **B: No destructive restore:** schema/product/platform/edition and UTF-8 size guards; max 250 notes, max 12K chars per comment, 2 MB input/output. Preview new/identical/conflicts. Yes = owner explicitly replace matching IDs; No = new notes only; Cancel = nothing. Never delete notes missing from a backup, or update the current UI list before successfully writing Developer-only local data. Android export is intentionally not auto-imported into incompatible Windows anchors.
- **C: Corruption and regression:** validate local saved JSON contents (not just syntax) before accepting notes. Validate next list before existing atomic write. Add exact real .NET migration tests to `--check-developer-contract`: Unicode/newline verbatim roundtrip, matching-ID conflict safety, malformed/oversized/wrong-platform files, 13 adversarial cases, isolation from public mode, preserved corrupted files and time consistency. Tests create only a disposable temp directory.
- **Scope:** no Windows/Android stable release or native-driver change; public Windows 0.1.17 / Android 0.1.12 remains unchanged. New source PR requires exact-head Windows compile/UI/installed Developer smoke and Android installed/Developer nonregression. Remaining #77: broader event/crash audit and external/account scopes only if product authentication actually exists.
- **Audit:** `docs/audits/GRANADA_2026-10-27_WINDOWS_DEVELOPER_NOTES_MIGRATION.md`. Reentry after CI: fix compiler/runtime regressions, merge only if all required gates succeed, keep physical #46/#48 open.


## 2026-10-27 — Granada: persistent Developer runtime incident evidence (#77)

- **Baseline audited:** current stable public Windows 0.1.17 / Android 0.1.12, no outstanding PR; independent Developer app surfaces already implement actual Windows/Android annotations, read-only audits and reviewed AI exports. Issue #77 remains open because transient runtime errors were not retained for later inspection. No public auth exists; no fake sign-in/workspace.
- **A — Android actual state observer:** Developer-only Compose watches real AudioEngineUiState/EqualizerUiState changes and records transitions to five strictly allowed error/invariant codes, with bounded count and timestamps; deduplicates an ongoing condition and counts recurrence after recovery. Persist in isolated package prefs, separate from user notes. No engine message, endpoint name, trace, PCM, user content or credentials stored.
- **B — Windows actual caught-fault census:** Developer-only atomic metadata history records closed-code startup faults and failed notes/report save operations; read-only DeveloperAudit includes observed evidence, rejects corrupt runtime ledger without replacing it. Existing crash handlers and public app unchanged.
- **C — QA:** Android JVM tests for observed state, dedup, JSON roundtrip, malicious/free-text rejection; Windows `--check-developer-contract` for persistence, repeated incidents, corruption and whitelist. Build and actual installed UI/Developer smoke workflows mandatory at exact PR head. No microphone/system audio capture or physical driver evidence.
- **Reentry:** run Windows + Android exact-head CI; fix compiler/assertion failures before merge. Source-only change; do not sign/publish Windows/Android release. Audit `docs/audits/GRANADA_2026-10-27_DEVELOPER_RUNTIME_EVIDENCE.md`. Actual renderer crashes, broader asynchronous fault tracing, user acceptance and native global gain remain pending under #77/#46/#48.


## 2026-10-27 — GRANADA: verified live Home/About navigation and safe inspector geometry (#77)

- **Observed root causes:** Android Developer `Locate` previously only set `focused` and switched a declared screen, with no proof its anchor was actually displayed; stale `visibleBounds` survived Compose conditional unmount until a screen change. Windows Developer checked existence/width of About but not clipping in its actual host client area; genuine user About-modal failures were not categorized.
- **A — Android true UI evidence:** `DeveloperNavigationEvidence` only accepts known, same-screen Home/About target requests. `Locate` verification requires the exact live Compose anchor to have finite positive bounds intersecting the real measured screen viewport. Its status remains `Waiting`/not yet observed for missing, offscreen, wrong-screen and unmounted targets; no false verified navigation. Inspector shows current result and structured Developer report records just locator, screen, UTC request/verified times, honest status; no raw note/private data collected by automatic navigation proof.
- **B — lifecycle and negative tests:** `DisposableEffect` unregisters real controls on unmount; invalid geometry does not populate pick targets. `DeveloperNavigationEvidenceTest` covers valid navigation, wrong screen, obsolete target, zero/negative/NaN/Infinity dimensions, offscreen viewport, unknown viewport and time ordering. Existing Android Home/About+Developer app install tests required.
- **C — Windows About diagnostics:** `DeveloperAudit` checks button hit rectangle is fully in the real client viewport and whether a *visible* About form has live mounted controls, no screen scrolling/input. Seven deterministic clipped/invalid geometry fixtures added to existing `--check-developer-contract` test. `OpenAbout` logs allowlisted `ABOUT_NAVIGATION_NOT_SHOWN` or `ABOUT_NAVIGATION_EXCEPTION` from actual unshown/throwing modal paths only in Developer Edition; no exception/stack/path telemetry.
- **QA / limits:** source branch PR pending CI. Require exact-head Windows installer/runtime visuals/Developer launch and Android unit+installed visuals+Developer persistence green before merge. No release/version bump, no claimed signed hardware audio. Public Windows 0.1.17 + Android 0.1.12 remain unchanged. Audit `docs/audits/GRANADA_2026-10-27_LIVE_NAVIGATION_EVIDENCE.md`. Reentry: inspect CI; fix exceptions and merge only when all checks pass; keep #77/#46/#48 open.


## 2026-10-27 — Granada: exact shipping Windows Setup + Portable visual binding and signed Android final APK (#33)

- **Verified baseline without duplication:** Android already runs separate RELEASE-signed APK emulator screenshots *after signing and before publishing*, not merely Debug capture. Windows release and build already install the actual Setup output, capture Home/About/EQ from the installed real WinForms EXE and pass exact source SHA. The real gap is **no enforced installed EXE vs shipped portable EXE byte comparison**, and signed Android evidence lacked strong coverage/image-file/source validation of its own.
- **A — Windows shipping provenance:** new fail-closed gate reads actual installed LouderMe.exe, final Portable vX.exe, tested Setup vX.exe, two SHA256 sidecars and six actual installed WinForms screenshot manifest entries. Requires installed EXE digest == Portable asset digest, all sidecar digests and filenames correct, Setup version matching portable, source SHA and unique compact/wide Home/About/EQ screenshot coverage. Emits shipping-provenance.json with Setup/Portable/installed/manifest hashes and explicit QA status. Both Windows CI + stable release workflow run the same device-free adversarial tests AND the real installed candidate gate before uninstall/release.
- **B — Android final signed evidence:** improve existing post-signing verifier to require source SHA, exact 4 unique signed-emulator Home/About shots, actual image bytes matching hashes, path containment and correct Android installed capture provenance. Existing release visual_release_gate still validates PNG integrity; no fake test certificates, secret access or extra signing in PRs. Add 12 adversarial hermetic cases to routine Android validation so changed verifier code is tested before next release.
- **C — QA/documentation:** permanent audit docs/audits/GRANADA_2026-10-27_FINAL_SHIPPING_VISUAL_PROVENANCE.md, tests tools/test_windows_shipping_provenance.py and tools/tests/test_signed_android_evidence.py. Require exact-head Win installed UI/Developer smoke plus Android Gradle/JVM/emulated Home/About/Developer QA before merge. Keep #33 open until a future actual published version's release assets and after-publication human review are checked; no new Windows/Android stable release or audio driver proof.


## 2026-10-27 — Operación Granada: legacy Android signer-vault exposure and credentials upload prevention (#40)

- **Historical finding:** Issue #40's original 2026-10-08 text was stale. The owner already authorized permanent signing identity migration in Android 0.1.11; subsequent signed APK 0.1.12 and unified Android 0.1.12 / Windows 0.1.17 package exist. Old October 8 Android workflow source wrote a local `signing/github-actions-secrets.txt` and mentioned Actions artifact vault recovery. Subsequent one-time Oct 8 fallback referred to a historical Actions artifact containing old signing material. The current release workflow eliminated this fallback and checks the owner-approved public certificate twice. **Historical archive deletion/access has NOT been verified.**
- **A — no key exfil regression:** add `tools/audit_android_signing_artifacts.py`: mandatory four GitHub Secret variables, both public certificate pins, final APK signature verification and ephemeral keystore cleanup; ban Actions archive fallback and upload-artifact paths matching JKS/private key/vault/backups. No secrets read, extracted, committed or logged.
- **B — safe read-only history audit:** new isolated first-main-merge/weekly/manual workflow `.github/workflows/android-signing-artifact-hygiene.yml` can enumerate GitHub Actions artifact **metadata** with Actions:read, flag suspicious nonexpired names, and optionally query the artifact ID the owner inputs for a known old signing vault. It **never downloads ZIP data, never deletes anything, and never prints archive identifiers**. Incomplete or unauthorized API access fails closed. A clean name scan is not proof old archive contents are safe.
- **C — CI and boundary:** hermetic `tools/test_android_signing_artifact_hygiene.py` exercises old fallback, forged pins, credential upload, 403 failure, paging, active/expired/deleted historical IDs, and no ZIP content access. CI must confirm it passes on exact PR head plus existing Android installed/Developer checks. No public release or version/signature change.
- **Pending external/admin:** repository/org Secrets permission review, inspect old signing/recovery runs, secure deletion of any historical credential artifacts, check sharing/access retention; revoke retired key if its exposure warrants it. Keep #40 OPEN. Full audit: `docs/audits/GRANADA_2026-10-27_SIGNER_VAULT_ARTIFACT_HYGIENE.md`.


## 2026-10-27 — GRANADA: reusable managed PCM scratch in real experimental WASAPI bridge (#46/#48)

- **Measured design gap:** C++ `AudioEngine::process` already avoids heap allocation but the real Windows bridge callback created a new float decoder array and allocated/resized a second render array for every capture packet. Per-packet GC is avoidable and potentially bad for audio continuity.
- **A — Actual callback integration:** reserve PCM16/float32 decoded float and target render scratch ONCE after validating selected virtual/physical device formats. Maximum 500 ms of source PCM, upper bounded by 8 channels/sample-rate and ±250 ppm resampling allowance. Reject larger incoming packets or insufficient scratch safely, instead of implicitly heap allocating on WASAPI callback. No endpoint defaults/driver installation affected.
- **B — Streaming parity:** new `DecodeInto` and `EncodeInto` APIs operate on caller-owned buffers; streaming FIR accepts span with history retained; legacy allocating test convenience wrappers remain. No heap work or resizing in new callback path. Continue finite sample check, frame alignment, anti-clipping and sample-rate drift behavior.
- **C — Device-free QA:** `RunScratchSelfTests()`, CLI `--check-scratch`, Windows native CI: 6 PCM16/float32 44.1/48/96 kHz mono/stereo/8-channel routing matrix scenarios x60 packets, sample-for-sample parity to old API, decode/output undersize fail-closed, GC allocation budget over 256 warmed 10 ms PCM packets. No physical sound/signed virtual driver proof or production release. Documents `docs/audits/GRANADA_2026-10-27_NATIVE_WASAPI_REUSABLE_PCM.md`.
- **Next:** CI exact-head Windows bridge C++ native Linux, existing WDK lab/source testing. Fix any compiler/numeric regression before squash merge. Keep #46/#48 open pending real physical VM and production signing, true-peak limiter and other platform proof.


## 2026-10-27 — GRANADA: prevent binary substitution during isolated native Windows physical-lab proof (#48/#46)

- **Observed issue:** manually provisioned disposable VM lab had coherent 100/150 independent-source session evidence but did not verify that the actual INF/CAT/SYS, NAudio bridge, native C++ DSP DLL, independent tone DLL and WDK devcon.exe stayed byte-identical across every stage. A binary could be replaced between silent controls/physical monitors without invalidating the result. Additionally, VM test console previously printed raw private PnP instance IDs.
- **A — preflight + immutable binary evidence:** added reusable source-only PowerShell `LabInputIntegrity.ps1` taking seven explicit distinct ordinary-file inputs, SHA-256, lengths, rejecting missing/reparse-point/aliased files. The real `run_disposable_lab.ps1` now records only hash metadata and revalidates the exact seven binary contents before installation/discovery/each lab signal and negative/positive phase and AFTER owned-device cleanup. Any mismatch fails closed while retaining bounded owned-device cleanup and the default Windows audio endpoint identity guards.
- **B — privacy and negative verification:** raw root PnP instance IDs no longer printed to shared CI logs. Added offline `test_LabInputIntegrity.ps1` with same-size bridge mutation, shortened C++ DSP, deleted kernel SYS, empty CAT, missing/aliased source/bridge, metadata redaction and source checks for every VM phase. Routed through normal Windows/native audio workflow including PowerShell parser syntax checks. No PnP/install/hardware touched in normal CI.
- **C — limitations:** existing pinned Microsoft SysVAD-derived WDK build is NOT a signed production audio driver; hashes alone are not proof of trusted provenance, hardware output or application-level OS routing. Manual owner-consented trusted and snapshot-backed disposable VM still required for real independent app -> virtual endpoint -> DSP -> physical monitor proof. No new release/version, no refactor of stable fallback. Full audit: `docs/audits/GRANADA_2026-10-27_LAB_INPUT_IDENTITY.md`.
- **Next:** check exact-head native Windows/Linux and virtual WDK CI; fix issues before merge. Keep #48/#46 OPEN.


## 2026-10-27 — Granada: transparent unity native DSP bypass, smooth limiter engagement (#46/#48)

- **Source defect found:** C++ native `AudioEngine::process` always soft-limited input over amplitude 0.88 even with Boost disabled and flat EQ. It compressed legitimate near-full-scale dry PCM, thus bypass was not transparent. Real limiter engagement also happened without transition when switching controls.
- **A — native audio engine:** independent `limiterMix_/targetLimiterMix_` smoothed over existing 5 ms coefficient, enabled only for Boost >100% or nonflat active seven-band EQ. Exact normalized float32 dry samples at unity now pass through without soft-knee compression; nonfinite inputs and >1/-1 samples still safely bounded. With active effects, knee engages progressively and a final [-1,+1] hard bound prevents temporary overload. No new audio memory allocation, driver operation, thread or credential handling.
- **B — regression:** native C++ tests prove bit-exact 0.88–1.0 dry stereo peaks across 44.1/48/96 kHz, 250% setting while Boost disabled, zero-dB EQ, first-frame limiter ramp, controlled soft-knee reduction, disabled effect settling to dry, invalid PCM sanitation, and frame-exact parity with irregular capture packets. Existing Windows C++/Linux C++/native Windows bridge and Android installed Developer tests mandatory.
- **C — limits:** experimental native route only. Stable Windows Equalizer APO unchanged; signed virtual driver/physical playback and intersample true-peak/professional acoustic quality remain UNVERIFIED; no public release. See `docs/audits/GRANADA_2026-10-27_NATIVE_TRANSPARENT_BYPASS.md`.
- **Reentry:** inspect exact-head CI, fix any tests and merge only on green. Keep #46/#48 open for real VM audio.


## 2026-10-27 — GRANADA: bounded physical audio VM child process/pipe handling (#48/#46)

- **Actual risk audited:** disposable VM runner launched long-running native dotnet bridge, Devcon installer and PnPUtil cleanup directly, without per-process timeouts. If any stalled, the overall 25-minute GitHub workflow cancellation might prevent the `finally` PnP cleanup. The independent-app probe redirected stdout and stderr but waited for exit before reading pipes, susceptible to deadlock at OS pipe capacity; bridge stderr could block before the single readiness marker.
- **A — owned child-process lifecycle:** `LabProcessGuard.ps1` starts owned process with `ArgumentList` (not shell string), concurrently drains stdout + stderr, enforces local duration and bounded evidence size, retains exit codes and kills *only* its owned process tree on timeout. Real runner uses it for finite list-devices, two tone probes, Devcon install and PnPUtil remove; fail closed and preserve existing `finally` owned-device cleanup, unchanged physical/default-render role checks and source hash guards.
- **B — independent Windows source:** probe drains bridge stderr from launch, awaits real `EXTERNAL_SOURCE_READY` within 12 sec with bounded log, drains bridge stdout tail before separate source launch, drains source stdout/stderr concurrently and bounds all waits. Source still starts **only** after bridge readiness, uses same separately selected virtual and physical output endpoints, and preserves existing negative controls and PCM proof scopes.
- **C — device-free adverse QA:** Windows native workflow runs `test_LabProcessGuard.ps1` with actual synthetic pwsh children: 70KiB both output pipes, source readiness with full stderr, output ceiling, nonzero exit, hung child local 1.2 sec timeout and owned termination, plus static guard of the real VM callsites. PowerShell parses both new files. No driver, physical sound, permissions, PCM recording or published release. Full audit `docs/audits/GRANADA_2026-10-27_BOUNDED_LAB_PROCESS_LIFECYCLE.md`.
- **Limits/reentry:** Kernel device operations can outlive a killed user-mode command, and external CI cancellation/hypervisor failure still requires VM snapshot restoration. Require exact-head native Windows/Linux, Android installed Developer/Home/About, WDK if triggered. No global audio proof; keep #46/#48 OPEN until actual signed isolated driver, independent app PCM and physical endpoint tests.


## 2026-12-09 — Granada Windows-first integration receipt

**33% → 33% (4/12).** [#194](https://github.com/michels-lab/LouderMe/pull/194) merged `a6db4c1a0b9c964ac09c16828545a6724302ee09` after exact head `790ee52a6b29728c053ceacc9c13a3acecbafa07` passed three workflows: [Windows](https://github.com/michels-lab/LouderMe/actions/runs/48298747668), [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48298747683), [Android regression](https://github.com/michels-lab/LouderMe/actions/runs/48298747665). Windows job 148285059600: five-field migration, portable preference strict wire/hash, no clobber, disabled restore, atomic preference recovery, historical Setup identity/upgrade, installed candidate legacy UI, uninstall preservation and screenshot provenance PASS. Android job 148286395774: installed seed/clean/verify result -1, ANDROID_PREFERENCES_CACHE_AND_RELAUNCH_PASS, render gate PASS (existing Android only; no new feature acceptance). MSIX GUI preflight SUCCESS; native signed route still blocked. Windows-first master v2026-12-09.3 adopted; Android feature branch unmerged at `61ae15505e34b3d83be94d004ecfc51a8fd56a5b`. No physical audio, real owner data, separate analyst execution or publication. Stable Android 0.1.15 / Windows 0.1.21; distribution standby. #192 remains open for remaining acceptance and parked Android work.


## 2026-12-09 — Granada #195 checkpoint: Windows native route continuity

**33% → 33% (4/12).** [PR #195](https://github.com/michels-lab/LouderMe/pull/195) head `76fb44966595ed6a37e7a0da68b8f3af9ebd3c74`, 7 implementation commits, 16 files, +832/-165 lines at checkpoint. [Exact-head native DSP run 48308338581](https://github.com/michels-lab/LouderMe/actions/runs/48308338581) SUCCESS: three jobs (Windows bridge, Windows/Linux C++ DSP). Job 148318538464 logs confirm synthetic route ABA/hotplug/format latching, actual capture-stop receipt contract, PCM suppression and conservation, concurrent control and teardown, 11 format matrices × 60 packet fragments, 256 warmed conversion packets without managed PCM allocation. These are device-free tests, not physical sound. Desktop 48308355048 in progress; Android 48308355062 and PR-native 48308355253 queued; WDK/kit 48308355079 pending; final MSIX run not yet observed. No merge or release at checkpoint. Protocol v2 rejects incompatible older interactive kit; any observed route drift is terminal; no retry for physical probes. No authorized signed VM or physical Windows/audio endpoint available; no independent analyst execution claimed. #48 remains open, issue-level reservation because master has no corresponding execution ID. Android feature branch remains parked, distribution standby, stable Android 0.1.15 / Windows 0.1.21 unchanged.


### #195 closing observation

Exact candidate `76fb44966595ed6a37e7a0da68b8f3af9ebd3c74`; 48308355169 LouderMe Microsoft Store MSIX GUI packaging preflight (native route blocked): in_progress; 48308355062 LouderMe Android CI & Direct Release: in_progress; 48308355253 Michel's Lab native audio DSP CI: in_progress; 48308355079 LouderME Virtual Render Driver Lab CI: in_progress; 48308355048 Build LouderMe Desktop for Windows: success; 48308338581 Michel's Lab native audio DSP CI: success. Desktop log confirms actual historical Setup migration, installed launch, byte-bound screenshot and portable provenance, and synthetic preferences preserved after uninstall. No physical audio or owner data. No signed VM or release. 4/12 (33%) unchanged; PR open. Remaining integration gates are pending, not failed or passed by inference. Issue #48 remains open; no live worker or separate analyst execution claimed.


## 2026-12-09 — Granada #195 convergence and integration

**33% → 33% (4/12).** [#195](https://github.com/michels-lab/LouderMe/pull/195) merged `9b3776617be128597c46866a3d8c43f4e362f4a3` after all six exact-head workflows on `76fb44966595ed6a37e7a0da68b8f3af9ebd3c74` SUCCESS: [48308355253](https://github.com/michels-lab/LouderMe/actions/runs/48308355253), [48308355169](https://github.com/michels-lab/LouderMe/actions/runs/48308355169), [48308355048](https://github.com/michels-lab/LouderMe/actions/runs/48308355048), [48308355062](https://github.com/michels-lab/LouderMe/actions/runs/48308355062), [48308355079](https://github.com/michels-lab/LouderMe/actions/runs/48308355079), [48308338581](https://github.com/michels-lab/LouderMe/actions/runs/48308338581). Verified merge comparison only four progress/log files changed relative to tested head. WDK job 148321165512 compiled x64 kernel SYS and validated official StampInf/InfVerif/Inf2Cat, built and self-verified full unsigned-catalog VM kit; artifact 16287248607, 1,353,489 bytes, digest sha256:db939890e65a9f0f6fcb96f28ac3f3c9129dea91560fcd199e972cc9bffaa824 (Actions archive metadata, not downloaded/rehashed). WDK build merge-ref 3868b94793ed7518e07c5aeda696a0a3d6d2c113 parents exact prior base and head; no tree differences to head. MSIX job 148318597623 unpacked native QA protocol/continuity/recovery contracts PASS; Android existing build/installed regression SUCCESS; signing/release skipped. No installed signed virtual driver, physical audio, owner data or separate analyst run. Distribution standby; Android features parked. #48 remains open. Next eligible Windows source block: stable APO listening-probe route continuity and reliable restoration, without changing default devices or permissions.


## 2026-12-09 — Granada Windows stable listening safety candidate

**33% → 33% (4/12).** #195 integrated first after 6/6 CI and verified WDK kit. Next scoped [#196](https://github.com/michels-lab/LouderMe/issues/196), [PR #197](https://github.com/michels-lab/LouderMe/pull/197) head `b88a9e9219fa6d81e9e3785a04cbfe827395fb32` (7 commits, 7 files, +867/-214). Source-level findings: 1.5s polling missed transient default/device changes, close could leave a temporary attenuation in APO, probe called ordinary Apply and could reapply stale gain, previous listening result not tied to exact configuration. Implemented notification epoch/coherent refresh, bounded route-specific volume/mute, exact file fingerprints and single direct include check, append/readback/rollback with exclusive writer, exact owned suffix truncation preserving bytes and ACL, synchronous close/cancel and retry blocking uncertain recovery, invalidation after route/config drift. New synthetic tests in existing --check-apo-contract, executed also on actual installed binary by historical-upgrade harness. No actual physical sound, APO attachment, device writes or release claimed. Candidate CI: [Windows](https://github.com/michels-lab/LouderMe/actions/runs/48314303309), [MSIX](https://github.com/michels-lab/LouderMe/actions/runs/48314303229), [Android regression](https://github.com/michels-lab/LouderMe/actions/runs/48314303238) in progress at checkpoint. [Audit](docs/audits/GRANADA_2026-12-09_WINDOWS_LISTENING_SAFETY.md), [review](docs/product-reviews/2026-12-09_WINDOWS_LISTENING_SAFETY.md). No independent analyst log found in tracked trees; single assistant used role lenses. Distribution standby, Android features parked.


## 2026-12-09 — Granada #197 integration and final receipt

**33% → 33% (4/12).** [#197](https://github.com/michels-lab/LouderMe/pull/197) merged `efc87d7423af1af35b19573b854230d9d64891c0` on exact tested head `b88a9e9219fa6d81e9e3785a04cbfe827395fb32`, 7 files, 7 commits, +867/-214. 3/3 exact-head workflows SUCCESS: [Windows 48314303309](https://github.com/michels-lab/LouderMe/actions/runs/48314303309), [MSIX 48314303229](https://github.com/michels-lab/LouderMe/actions/runs/48314303229), [Android 48314303238](https://github.com/michels-lab/LouderMe/actions/runs/48314303238). Windows job 148339527019 logs PASS for route epoch, consent fingerprint, stale gain/duplicate include rejection, synchronous close/restore, rollback and exact byte preservation; installed marker INSTALLED_APO_LISTENING_SAFETY_CONTRACT_PASS, installed legacy prefs, real launch, rendered visual geometry and uninstall preservation PASS. Android job 148341638182 installed seed/clean/verify, INSTRUMENTATION_CODE -1, ANDROID_PREFERENCES_CACHE_AND_RELAUNCH_PASS and Home/About render PASS; release signing/publication skipped. Merge tree differences to tested head only seven documentation/progress files. #196 source defect addressed; physical M07 stays pending. Prior #195 integrated in same invocation with six green workflows and unsigned WDK VM kit. No signed installed native driver, acoustic output measurement, real owner data, separate analyst execution or release. Stable Android 0.1.15 / Windows 0.1.21 unchanged. Android feature branch parked; distribution standby. Decisions: fail closed when notification monitoring unavailable, conservative rejection on render-role/format/byte drift, preserve unknown external APO changes; no new permissions. File snapshots cannot certify recursive includes/transient foreign config changes, and COM notification/write cannot be atomic.

---

## 2026-12-10 Monterrey — Granada independent native Windows audio checkpoint

**33% → 33% (4/12).** Native audio Granada: #214 b77d21ac and #215 0e493ffe open, four functional commits, DSP CI 48567341077 and catalog trust CI 48567532760 SUCCESS at exact heads; remaining exact PR workflows pending at checkpoint. Stale session/consent fences, render stall detection, per-channel gain/EQ verification and signed VM staging safeguards implemented. Independent Windows physical audio, production signing and stable release gates remain unverified. [PR #214](https://github.com/michels-lab/LouderMe/pull/214), [PR #215](https://github.com/michels-lab/LouderMe/pull/215). [DSP CI](https://github.com/michels-lab/LouderMe/actions/runs/48567341077), [catalog CI](https://github.com/michels-lab/LouderMe/actions/runs/48567532760). No physical device, real signing certificate, production driver, merge, or new release claimed. Converge #214/#215 after exact required CI and combined diff checks; run authorized signed disposable VM and actual external-app PCM/audio measurement, cleanup and rollback. Release only after stable gates, no Developer Edition.

---
