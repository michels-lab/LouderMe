# Windows native route continuity — scoped review, 2026-12-09

Observed source at `10510a601fdaf89891f1de387959ed6f62c19be8`, issue #48. Three lenses applied by one assistant; not independent agent execution. No tracked analyst log found in observed repository trees.

| Lens | Observed risk | Smallest viable alternative / selected disposition | Acceptance and uncertainty |
|---|---|---|---|
| Contrarian | Polls can miss transient default/device/format changes; renderer may still hold submitted data | Stop all on event latch and retain existing poll; do not automate route switching or install driver | High safety impact, bounded source work, deterministic A→B→A/format tests; physical scheduling and already-handed-off audio unknown |
| User advocate | GUI claimed stop even after denied kill; stdin EOF left owned audio live | Serial lifecycle, close on EOF, retain process until confirmed exit, disable control while uncertain | High impact, medium effort; fake denied kill/timeout tests and existing WinForms build; actual virtual driver run pending |
| Intelligence architect | Setter-only receipts and racy queue occupancy are not signal proof | Protocol v2 and exact final queue accounting with bounded scratch, no AI/telemetry service | High evidence quality, medium effort; strict wire/PCM tests, physical output still separate |

Synthesis: one related Windows-only functional block; no stable APO replacement, no signing, no Android feature or release. Reuse existing CI and lab route, no duplicate system. Remaining owner/signed VM/hardware acceptance must remain pending. References: product AGENTS.md; .michelslab/agents/; master v2026-12-09.3.
