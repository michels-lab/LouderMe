#!/usr/bin/env python3
"""Publish a source-bound File Steward snapshot without overwriting a competing scan."""
from __future__ import annotations
import argparse
import json
import os
import subprocess
import sys
import re

from file_governance_audit_proof import REPO, validate_repository

PROOF = "reports/file-governance/AUDIT_PROOF.json"
SUMMARY = "reports/file-governance/SUMMARY.json"
LOG = "docs/audits/FILE_GOVERNANCE_LOG.md"
LOCAL_OUTPUTS = (PROOF, SUMMARY, "reports/file-governance/FILE_GOVERNANCE.json",
                 "reports/file-governance/FILE_GOVERNANCE.md", LOG)
OUTPUTS = LOCAL_OUTPUTS + (
           "reports/FILE_GOVERNANCE_ECOSYSTEM.md", "reports/FILE_GOVERNANCE_ECOSYSTEM.json",
           "reports/FILE_GOVERNANCE_HEAD_PILOT.json", "reports/FILE_GOVERNANCE_HEAD_PILOT.md")

def owned_outputs(repository):
    validate_repository(repository)
    return OUTPUTS if repository == REPO else LOCAL_OUTPUTS
SHA = re.compile(r"^[0-9a-f]{40}$")

class PublicationBlocked(RuntimeError):
    pass

def git(*args):
    return subprocess.check_output(["git", *args], text=True)

def ancestor(a, b):
    result = subprocess.run(["git", "merge-base", "--is-ancestor", a, b], capture_output=True)
    if result.returncode not in (0, 1):
        raise PublicationBlocked("ancestry_unavailable")
    return result.returncode == 0

def validate_snapshot(proof, summary, source, *, repository=REPO, expected_run=None):
    validate_repository(repository)
    if (not isinstance(proof, dict) or not isinstance(summary, dict)
            or not SHA.fullmatch(source) or proof.get("audited_head_sha") != source
            or type(proof.get("schema_version")) is not int or proof["schema_version"] != 1
            or summary.get("audit_kind") != "deterministic_full_tracked_tree"
            or proof.get("repository") != repository
            or proof.get("scan_stage") != "FILE_STEWARD_SCAN_COMPLETED"
            or proof.get("evidence_state") != "ACTIONS_CLAIM_PENDING_EXTERNAL_VERIFICATION"
            or not re.fullmatch(r"[a-f0-9]{64}", str(proof.get("inventory_fingerprint", "")))
            or proof.get("inventory_fingerprint") != summary.get("inventory_fingerprint")
            or type(proof.get("workflow_run_id")) is not int or proof["workflow_run_id"] <= 0
            or type(proof.get("workflow_run_attempt")) is not int or proof["workflow_run_attempt"] <= 0):
        raise PublicationBlocked("invalid_source_bound_snapshot")
    if expected_run is not None and (proof["workflow_run_id"], proof["workflow_run_attempt"]) != expected_run:
        raise PublicationBlocked("snapshot_run_attempt_mismatch")

def publication_decision(source, target, changed, *, repository=REPO):
    """Never rebase across a competing owned output set, even if files look mergeable."""
    if not ancestor(source, target):
        raise PublicationBlocked("source_not_ancestor_of_target")
    if set(changed).intersection(owned_outputs(repository)):
        raise PublicationBlocked("competing_inventory_snapshot")
    return True

def publish(source, snapshot, *, repository=REPO, expected_run=None):
    outputs = owned_outputs(repository)
    if not SHA.fullmatch(source) or not SHA.fullmatch(snapshot):
        raise PublicationBlocked("invalid_full_commit_identity")
    proof = json.loads(git("show", f"{snapshot}:{PROOF}"))
    summary = json.loads(git("show", f"{snapshot}:{SUMMARY}"))
    validate_snapshot(proof, summary, source, repository=repository, expected_run=expected_run)
    if git("rev-list", "--parents", "-n", "1", snapshot).split() != [snapshot, source]:
        raise PublicationBlocked("snapshot_not_direct_child_of_audited_source")
    delta = git("diff", "--no-renames", "--name-only", "-z", source, snapshot).split("\0")
    if any(path and path not in outputs for path in delta):
        raise PublicationBlocked("snapshot_contains_unowned_changes")
    for attempt in range(3):
        git("fetch", "origin", "main")
        target = git("rev-parse", "origin/main").strip()
        changed = git("diff", "--no-renames", "--name-only", "-z", source, target).split("\0")
        publication_decision(source, target, changed, repository=repository)
        git("reset", "--hard", target)
        # Exact bytes from the source-bound scan; do not recompute a proof at target.
        git("checkout", snapshot, "--", *outputs)
        if subprocess.run(["git", "diff", "--cached", "--quiet"]).returncode == 0:
            raise PublicationBlocked("snapshot_not_published_by_this_run")
        git("commit", "-m", "chore(file-governance): publish source-bound scan [skip ci]")
        if subprocess.run(["git", "push", "origin", "HEAD:main"]).returncode == 0:
            print("File Steward source-bound snapshot published.")
            return 0
        print("Concurrent main update; recheck the exact owned output set.")
    raise PublicationBlocked("publication_attempts_exhausted")

def require_actions_context(source, repository, env):
    validate_repository(repository)
    if (env.get("GITHUB_ACTIONS") != "true" or
            env.get("GITHUB_REPOSITORY") != repository or
            env.get("GITHUB_SHA") != source or
            env.get("GITHUB_REF") != "refs/heads/main" or
            env.get("GITHUB_EVENT_NAME") not in ("push", "schedule", "workflow_dispatch")):
        raise PublicationBlocked("exact_owning_main_actions_context_required")
    run, attempt = (env.get("GITHUB_RUN_ID", ""), env.get("GITHUB_RUN_ATTEMPT", ""))
    if not all(isinstance(x, str) and re.fullmatch(r"[1-9][0-9]*", x) for x in (run, attempt)):
        raise PublicationBlocked("invalid_actions_run_attempt")
    return int(run), int(attempt)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source")
    parser.add_argument("snapshot")
    parser.add_argument("--expected-repository", default=REPO)
    args = parser.parse_args()
    try:
        run = require_actions_context(args.source, args.expected_repository, os.environ)
        return publish(args.source, args.snapshot, repository=args.expected_repository, expected_run=run)
    except (PublicationBlocked, ValueError, KeyError, subprocess.SubprocessError) as exc:
        print("File Steward publication blocked:", str(exc) if isinstance(exc, PublicationBlocked) else type(exc).__name__)
        return 2

if __name__ == "__main__":
    raise SystemExit(main())
