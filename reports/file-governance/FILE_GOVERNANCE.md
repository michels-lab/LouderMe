# File steward: repository file audit

All tracked files classified; Markdown/text docs inspected with size cap. Binary/media-content validity and untracked files not assessed.
No file is auto-deleted or declared unused.

## Coverage

Tracked: 376; classified: 372; readable documents: 127; above read cap: 1; findings: 3.

## File roles

| Role | Count |
|---|---:|
| agent | 9 |
| asset | 10 |
| bitacora | 2 |
| build_script | 7 |
| config | 22 |
| document | 119 |
| index | 7 |
| installer_metadata | 1 |
| license | 1 |
| source | 127 |
| test | 50 |
| text_metadata | 2 |
| workflow | 15 |

## Findings (human review required)

- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/INFRASTRUCTURE_AUDIT.md: Missing: docs/docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md. Next: Fix link or restore target (ID add32cf1f0e74b20)
- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/RELEASE_NOTES_v0.1.14.md: Missing: docs/docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md. Next: Fix link or restore target (ID e899946628b4703e)
- **REVIEW / POTENTIAL_UNLOGGED_CHANGES** PROJECT_LOG.md: 11 implementation/config paths changed since this log's last commit; examples: native/virtual-driver/DefaultRenderGuard.ps1, native/virtual-driver/LouderMeLabPcmRelay.h, native/virtual-driver/run_disposable_lab.ps1, native/virtual-driver/test_DefaultRenderGuard.ps1, native/virtual-driver/tests/test_default_render_guard.py, native/virtual-driver/tests/test_pcm_relay_host.cpp. Next: Inspect diffs and reconcile only meaningful decisions/results in the canonical log (ID f13122e8e6ab8e72)

Complete path → purpose/role/certainty list lives in FILE_GOVERNANCE.json. SUMMARY.json has counts only for master polling.
A dated file, duplicate, or suspicious name is an **investigation candidate**, not unwanted material.
No historical science cases, audit logs or evidence may be deleted automatically.
