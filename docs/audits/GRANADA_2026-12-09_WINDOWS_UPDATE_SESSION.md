# Granada — Windows stable updater session safety (#202)

Date 2026-12-09. Baseline b068a932ce9bc40dff22f2b8da4fa11392e20654; prior #201 native kit provenance merged 5f5f70cd099551123c1932be4dc50fdcf3787434 after 5/5 workflows. Windows-first and distribution standby.

## Root causes / implemented source candidate

The two existing update entry points shared HTTP but not operation ownership. Home's silent startup check could overlap a click; About could download and launch without the Home audio recovery gate. Form closing did not cancel asynchronous I/O; late Progress callbacks could overwrite terminal status or access disposed controls. JsonSerializer allowed case-insensitive and duplicate fields. These are source-level defects, not reproduced owner incidents.

- One app-session lease shared by Home and About; no transfer of ownership until the cancelled await unwinds. Both surfaces use the same controller and parent audio safety predicate at download and final launch. No implicit installation on a stale displayed check; a fresh check requires another explicit action.
- Explicit Cancel and accepted window close cancel only the owned operation; late results/progress are fenced. A successful shell launch is latched for this running app; a launch exception allows retry. If Windows actually opened an installer and the user cancels it, restart LouderMe before another attempt. No claim of installation success from Process.Start.
- Canonical schema-1 feed parser rejects malformed UTF-8, duplicate/case-variant/unknown/missing properties, incorrect types and noncanonical versions. Existing exact product/tag/assets, stable-channel and SHA-256 verification retained. Live published feed has the ten canonical fields. Future schema changes require explicit compatibility planning.
- Reuse existing Windows runtime contract CLI. Pure lease negative fixtures and actual WinForms Button/Label controller with synthetic asynchronous transport, cancellation, late completion, stale check and launch callbacks. Existing installed upgrade gate invokes the same contract from both Setup-installed and Portable binaries. Existing Store gate, audio recovery, preference preservation, branding and version unchanged.

QA still pending until exact candidate CI. No actual installer/network transfer in new UI fixture; prior atomic file-backed transfer tests preserved. No owner-machine audio/real update or release. No other app changes. M10 remains pending, M11 signed VM/physical/default routing pending. Progress 4/12 (33%).
