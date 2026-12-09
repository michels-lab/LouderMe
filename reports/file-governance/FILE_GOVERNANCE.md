# File steward: repository file audit

All tracked files classified; Markdown/text docs inspected with size cap. Binary/media-content validity and untracked files not assessed.
No file is auto-deleted or declared unused.

## Coverage

Tracked: 406; classified: 401; readable documents: 131; above read cap: 1; findings: 7.

## File roles

| Role | Count |
|---|---:|
| agent | 9 |
| asset | 10 |
| bitacora | 2 |
| build_script | 7 |
| config | 23 |
| document | 123 |
| index | 7 |
| installer_metadata | 1 |
| license | 1 |
| source | 144 |
| test | 57 |
| text_metadata | 2 |
| workflow | 15 |

## Findings (human review required)

- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/INFRASTRUCTURE_AUDIT.md: Missing: docs/docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md. Next: Fix link or restore target (ID add32cf1f0e74b20)
- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/INFRASTRUCTURE_AUDIT.md: Missing: docs/docs/audits/GRANADA_2026-12-09_WINDOWS_LISTENING_SAFETY.md. Next: Fix link or restore target (ID 0b02034d8c9e5ec5)
- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/INFRASTRUCTURE_AUDIT.md: Missing: docs/docs/product-reviews/2026-12-09_WINDOWS_LISTENING_SAFETY.md. Next: Fix link or restore target (ID 95eb022994947f93)
- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/PROJECT_PROGRESS.md: Missing: docs/docs/audits/GRANADA_2026-12-09_WINDOWS_LISTENING_SAFETY.md. Next: Fix link or restore target (ID a0a3b08f98a0cf5f)
- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/PROJECT_PROGRESS.md: Missing: docs/docs/product-reviews/2026-12-09_WINDOWS_LISTENING_SAFETY.md. Next: Fix link or restore target (ID bc067be4450b59e6)
- **CONFIRMED / BROKEN_RELATIVE_LINK** docs/RELEASE_NOTES_v0.1.14.md: Missing: docs/docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md. Next: Fix link or restore target (ID e899946628b4703e)
- **REVIEW / POTENTIAL_UNLOGGED_CHANGES** PROJECT_LOG.md: 8 implementation/config paths changed since this log's last commit; examples: .github/workflows/android-ci-release.yml, .github/workflows/file-steward-pr-validation.yml, .michelslab/project-progress.json, tools/file_governance_audit_proof.py, tools/file_steward_publish.py, tools/test_android_release_trigger_guard.py. Next: Inspect diffs and reconcile only meaningful decisions/results in the canonical log (ID 085d25856f5eac1c)

Complete path → purpose/role/certainty list lives in FILE_GOVERNANCE.json. SUMMARY.json has counts only for master polling.
A dated file, duplicate, or suspicious name is an **investigation candidate**, not unwanted material.
No historical science cases, audit logs or evidence may be deleted automatically.
