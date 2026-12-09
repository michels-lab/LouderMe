# File steward: repository file audit

All tracked files classified; Markdown/text docs inspected with size cap. Binary/media-content validity and untracked files not assessed.
No file is auto-deleted or declared unused.

## Coverage

Tracked: 412; classified: 407; readable documents: 135; above read cap: 1; findings: 1.

## File roles

| Role | Count |
|---|---:|
| agent | 9 |
| asset | 10 |
| bitacora | 2 |
| build_script | 7 |
| config | 23 |
| document | 127 |
| index | 7 |
| installer_metadata | 1 |
| license | 1 |
| source | 146 |
| test | 57 |
| text_metadata | 2 |
| workflow | 15 |

## Findings (human review required)

- **REVIEW / POTENTIAL_UNLOGGED_CHANGES** PROJECT_LOG.md: 6 implementation/config paths changed since this log's last commit; examples: .michelslab/project-progress.json, native/virtual-driver/IndependentGainCheck.ps1, native/virtual-driver/LabEvidenceDirectory.ps1, native/virtual-driver/run_disposable_lab.ps1, native/virtual-driver/test_IndependentGainCheck.ps1, native/virtual-driver/tests/test_independent_source_contract.py. Next: Inspect diffs and reconcile only meaningful decisions/results in the canonical log (ID 6363ed9045ddbcaf)

Complete path → purpose/role/certainty list lives in FILE_GOVERNANCE.json. SUMMARY.json has counts only for master polling.
A dated file, duplicate, or suspicious name is an **investigation candidate**, not unwanted material.
No historical science cases, audit logs or evidence may be deleted automatically.
