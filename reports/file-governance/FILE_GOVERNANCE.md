# File steward: repository file audit

All tracked files classified; Markdown/text docs inspected with size cap. Binary/media-content validity and untracked files not assessed.
No file is auto-deleted or declared unused.

## Coverage

Tracked: 438; classified: 433; readable documents: 151; above read cap: 1; findings: 1.

## File roles

| Role | Count |
|---|---:|
| agent | 9 |
| asset | 10 |
| bitacora | 2 |
| build_script | 7 |
| config | 23 |
| document | 143 |
| index | 7 |
| installer_metadata | 1 |
| license | 1 |
| source | 156 |
| test | 57 |
| text_metadata | 2 |
| workflow | 15 |

## Findings (human review required)

- **REVIEW / POTENTIAL_UNLOGGED_CHANGES** PROJECT_LOG.md: 17 implementation/config paths changed since this log's last commit; examples: .github/workflows/build-louderme-desktop.yml, desktop/src/LouderMeDesktop/NativeRouteControlProtocol.cs, desktop/src/LouderMeDesktop/NativeRouteEvidenceSession.cs, desktop/src/LouderMeDesktop/NativeRouteLabForm.cs, desktop/src/LouderMeDesktop/NativeRouteSession.cs, native/audio-engine/include/louderme/AudioEngine.hpp. Next: Inspect diffs and reconcile only meaningful decisions/results in the canonical log (ID 1c7227d1970c83b4)

Complete path → purpose/role/certainty list lives in FILE_GOVERNANCE.json. SUMMARY.json has counts only for master polling.
A dated file, duplicate, or suspicious name is an **investigation candidate**, not unwanted material.
No historical science cases, audit logs or evidence may be deleted automatically.
