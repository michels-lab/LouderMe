# File steward: repository file audit

All tracked files classified; Markdown/text docs inspected with size cap. Binary/media-content validity and untracked files not assessed.
No file is auto-deleted or declared unused.

## Coverage

Tracked: 418; classified: 413; readable documents: 139; above read cap: 1; findings: 1.

## File roles

| Role | Count |
|---|---:|
| agent | 9 |
| asset | 10 |
| bitacora | 2 |
| build_script | 7 |
| config | 23 |
| document | 131 |
| index | 7 |
| installer_metadata | 1 |
| license | 1 |
| source | 148 |
| test | 57 |
| text_metadata | 2 |
| workflow | 15 |

## Findings (human review required)

- **REVIEW / POTENTIAL_UNLOGGED_CHANGES** PROJECT_LOG.md: 6 implementation/config paths changed since this log's last commit; examples: .michelslab/project-progress.json, native/windows-bridge/DirectPhysicalDspProbe.cs, native/windows-bridge/DirectPhysicalEqComparison.cs, native/windows-bridge/DirectPhysicalGainComparison.cs, native/windows-bridge/DirectPhysicalRouteFence.cs, native/windows-bridge/LoopbackToneVerifier.cs. Next: Inspect diffs and reconcile only meaningful decisions/results in the canonical log (ID b7bf950161c32150)

Complete path → purpose/role/certainty list lives in FILE_GOVERNANCE.json. SUMMARY.json has counts only for master polling.
A dated file, duplicate, or suspicious name is an **investigation candidate**, not unwanted material.
No historical science cases, audit logs or evidence may be deleted automatically.
