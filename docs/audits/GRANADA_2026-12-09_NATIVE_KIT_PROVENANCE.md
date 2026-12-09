# Granada — Windows native kit runtime provenance (#48)

Date: 2026-12-09. Source base `0fcf49f658e0d5bc6e3857e00997023f6e42c3bf`. Candidate branch `granada/windows-native-kit-runtime-provenance-20261209`. Owner explicitly authorized recovery of orphaned File Steward reservation; master recorded release in `9e50bdafc91c3ff2cbb049f8fbfa4091dfc1dd63`. Verified zero active LouderMe master claims and PRs at selection; #48 issue-scoped implementation reservation. Windows first; no Android features or distribution/release actions.

## Source defect and correction

The existing kit builder validated the complete ZIP and inner WDK manifest; the disposable VM runner accepted independently supplied bridge, tone and WDK paths and froze only seven inputs. A same-size dependency replacement, a copied executable from a different build, or altered probe helper could be outside its trust anchor. This is a source-level finding, not an observed physical incident. The previous tests covered in-session mutation of seven files rather than the actual complete runtime provenance.

Use independently approved outer ZIP SHA256 + source SHA + Actions run, the whole extracted kit, exact executable paths and a separately trusted checkout. Bind scripts including Python verifier sources to the original kit; verify all payload bytes and refuse missing/additional members, path redirects, Windows aliases, symlinks/reparse points, oversized archives and wrong source/run. Recheck at the existing phase boundaries, before final silence probe and before any bridge-based cleanup query; remove only the owned device first, so failed integrity checks cannot suppress driver cleanup. Preserve existing signature trust, VM consent, no default-switch policy, and local audio privacy. Fresh kit and Python 3.11+ required; old kit intentionally rejected. Trusted operator/runtime and VM snapshot are still required. The verifier is not a sandbox against malicious simultaneous filesystem mutation.

## Regression / acceptance

New synthetic fixtures cover valid full extraction, same-byte alternative paths, different source/run/digest, archive replacement, changed same-size dependency and script, extra or missing members, symlink/Windows alias rejection and exact CLI pass receipt. Existing PowerShell source contract verifies ordering and phase coupling. WDK CI also verifies full actual extracted WDK + DSP + .NET artifacts on hosted Windows, without running or installing from the extraction. Device-free candidate validation is pending until exact CI results; no actual signed driver, physical sound, default routing, product release or independent analyst execution claimed.

The existing File Steward failure 48326036320 was a deliberate competing-inventory publication rejection, not an authorization to weaken the guard. Fresh post-integration audit and independent verification remain separate. Product progress stays 4/12 (33%).

## Candidate regression correction

Candidate `9532e4eec295a8d716e9888fcc0b85764aa651bb`: [kit CI 48341992271](https://github.com/michels-lab/LouderMe/actions/runs/48341992271), Ubuntu 23/23 PASS, Windows 21/23 PASS including all five new runtime verification tests. Two inherited case-alias fixture failures: ordinary Windows NTFS treats case-only filenames as the same entry, so writing an alias did not create the intended duplicate. Corrected fixture to exercise ambiguous directory enumeration / the exact kit validator, and added real archive alias negatives on both hosts. No production validator was weakened. WDK CI now emits source SHA, run and exact inner kit digest from the completed artifact verification as an independent operator receipt. Fresh exact-head CI required; do not infer a pass from the corrected source.
