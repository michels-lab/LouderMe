import unittest
from unittest.mock import patch
import file_steward_publish as p

class PublicationTests(unittest.TestCase):
    def fixture(self):
        source = "a"*40
        proof = {"schema_version": 1, "repository": "michels-lab/Michel-Software-Standards",
                 "audited_head_sha": source, "scan_stage": "FILE_STEWARD_SCAN_COMPLETED",
                 "evidence_state": "ACTIONS_CLAIM_PENDING_EXTERNAL_VERIFICATION",
                 "inventory_fingerprint": "b"*64, "workflow_run_id": 10, "workflow_run_attempt": 1}
        return source, proof, {"audit_kind": "deterministic_full_tracked_tree", "inventory_fingerprint": "b"*64}

    def test_exact_source_and_matching_fingerprint(self):
        sha, proof, summary = self.fixture()
        p.validate_snapshot(proof, summary, sha)
        for altered in ({**proof, "audited_head_sha": "c"*40},
                        {**proof, "workflow_run_id": True},
                        {**proof, "inventory_fingerprint": "c"*64}):
            with self.assertRaises(p.PublicationBlocked):
                p.validate_snapshot(altered, summary, sha)

    def test_same_source_old_run_attempt_cannot_publish(self):
        sha, proof, summary = self.fixture()
        p.validate_snapshot(proof, summary, sha, expected_run=(10,1))
        for run in ((10,2),(11,1)):
            with self.assertRaisesRegex(p.PublicationBlocked,"snapshot_run_attempt_mismatch"):
                p.validate_snapshot(proof, summary, sha, expected_run=run)
        with self.assertRaises(p.PublicationBlocked):
            p.validate_snapshot(proof, {**summary,"audit_kind":"partial"}, sha)

    def test_unrelated_changes_can_reuse_exact_scan(self):
        with patch.object(p, "ancestor", return_value=True):
            self.assertTrue(p.publication_decision("a", "b", ["MASTER_LOG.md", "reports/FILE_GOVERNANCE_HEAD_MASTER.json"]))

    def test_any_competing_owned_output_blocks(self):
        with patch.object(p, "ancestor", return_value=True):
            for path in p.OUTPUTS:
                with self.subTest(path=path), self.assertRaises(p.PublicationBlocked):
                    p.publication_decision("a", "b", [path])

    def test_child_owns_only_local_outputs(self):
        repo="michels-lab/LouderMe"
        sha, proof, summary = self.fixture()
        with self.assertRaises(p.PublicationBlocked):
            p.validate_snapshot(proof, summary, sha, repository=repo)
        p.validate_snapshot({**proof, "repository": repo}, summary, sha, repository=repo)
        self.assertEqual(set(p.owned_outputs(repo)), set(p.LOCAL_OUTPUTS))
        self.assertNotIn("reports/FILE_GOVERNANCE_ECOSYSTEM.json",p.owned_outputs(repo))
        with patch.object(p,"ancestor",return_value=True):
            with self.assertRaises(p.PublicationBlocked):
                p.publication_decision("a","b",[p.PROOF],repository=repo)

    def test_child_publication_rejects_nonmain_or_foreign_actions(self):
        repo="michels-lab/LouderMe"
        sha="a"*40
        env={"GITHUB_ACTIONS":"true","GITHUB_REPOSITORY":repo,"GITHUB_SHA":sha,
             "GITHUB_REF":"refs/heads/main","GITHUB_EVENT_NAME":"push",
             "GITHUB_RUN_ID":"10","GITHUB_RUN_ATTEMPT":"1"}
        self.assertEqual(p.require_actions_context(sha,repo,env),(10,1))
        for changed in ({"GITHUB_REPOSITORY":p.REPO},{"GITHUB_SHA":"b"*40},
                        {"GITHUB_REF":"refs/heads/topic"},{"GITHUB_EVENT_NAME":"pull_request"},
                        {"GITHUB_ACTIONS":"false"},{"GITHUB_RUN_ID":"0"},{"GITHUB_RUN_ATTEMPT":"bad"}):
            with self.assertRaises(p.PublicationBlocked):
                p.require_actions_context(sha,repo,{**env,**changed})

    def test_divergent_history_blocks(self):
        with patch.object(p, "ancestor", return_value=False), self.assertRaises(p.PublicationBlocked):
            p.publication_decision("a", "b", [])

if __name__ == "__main__":
    unittest.main()
