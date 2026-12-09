"""Synthetic local Git repository tests; no production file mutations."""
import datetime as dt
import importlib.util
import re
import subprocess
import tempfile
import unittest
from pathlib import Path

HERE=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location("file_steward",HERE/"repository_file_auditor.py")
audit=importlib.util.module_from_spec(spec)
spec.loader.exec_module(audit)

class FileStewardTests(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.root=Path(self.tmp.name)
        subprocess.run(["git","init","-q",str(self.root)],check=True)
        for key,value in (("user.name","Test"),("user.email","test@example.invalid")):
            subprocess.run(["git","-C",str(self.root),"config",key,value],check=True)
        (self.root/"docs").mkdir()
        (self.root/"README.md").write_text("[ok](docs/notes.md) [bad](missing.md) [offsite](https://example.org)\n",encoding="utf-8")
        (self.root/"docs/notes.md").write_text("Last reviewed: 2026-01-01\n",encoding="utf-8")
        (self.root/"docs/copy.md").write_text("Last reviewed: 2026-01-01\n",encoding="utf-8")
        (self.root/"feature.py").write_text("print(1)\n")
        (self.root/"mystery.abc").write_text("x\n")
        subprocess.run(["git","-C",str(self.root),"add","-A"],check=True)
        subprocess.run(["git","-C",str(self.root),"commit","-qm","synthetic"],check=True)
        self.policy={**audit.DEFAULT,"canonical_logs":["PROJECT_LOG.md"]}
    def test_tracked_tree_and_findings(self):
        r=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        self.assertEqual(r["tracked_files_total"],5)
        self.assertEqual(r["classified_files_total"],5)
        codes={f["code"] for f in r["findings"]}
        for code in ("BROKEN_RELATIVE_LINK","DUPLICATE_DOC_CONTENT","MISSING_LOG","OLD_REVIEW_DATE","UNKNOWN_PURPOSE"):
            self.assertIn(code,codes)
        self.assertFalse(r["deletion_approved"])
    def test_not_affected_by_untracked_temp(self):
        before=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        (self.root/"unsaved_personal_notes.txt").write_text("private")
        after=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        self.assertEqual(before["inventory_fingerprint"],after["inventory_fingerprint"])
        self.assertFalse(after["untracked_audited"])
    def test_link_boundaries(self):
        paths={"docs/a.md","docs/b.md"}
        self.assertEqual(audit.link_result("docs/a.md","b.md#fragment",paths),(True,"docs/b.md"))
        self.assertIsNone(audit.link_result("docs/a.md","https://example.com",paths))
        self.assertFalse(audit.link_result("docs/a.md","../../secret",paths)[0])
    def test_log_does_not_repeat_on_identical_snapshot(self):
        result=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        audit.write_reports(self.root,result,self.policy)
        log=self.root/"docs/audits/FILE_GOVERNANCE_LOG.md"
        snapshot=log.read_text()
        audit.write_reports(self.root,result,self.policy)
        self.assertEqual(log.read_text(),snapshot)
        summary=(self.root/"reports/file-governance/SUMMARY.json").read_text()
        self.assertNotIn("unsaved_personal_notes",summary)
        self.assertNotIn("README.md",summary)
    def test_log_records_new_and_no_longer_detected_findings(self):
        initial=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        audit.write_reports(self.root,initial,self.policy)
        (self.root/"missing.md").write_text("Restored index target.",encoding="utf-8")
        subprocess.run(["git","-C",str(self.root),"add","missing.md"],check=True)
        subprocess.run(["git","-C",str(self.root),"commit","-qm","restore document"],check=True)
        later=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        audit.write_reports(self.root,later,self.policy)
        history=(self.root/"docs/audits/FILE_GOVERNANCE_LOG.md").read_text(encoding="utf-8")
        self.assertIn("NO_LONGER_DETECTED — BROKEN_RELATIVE_LINK",history)
        self.assertIn("1 new paths",history)
        audit.write_reports(self.root,later,self.policy)
        self.assertEqual((self.root/"docs/audits/FILE_GOVERNANCE_LOG.md").read_text(encoding="utf-8"),history)

    def test_audio_product_and_release_file_roles(self):
        cases = {
            "README.md": "index",
            "tools/repository_file_auditor.py": "source",
            "tools/test_repository_file_auditor.py": "test",
            ".github/workflows/file-governance-audit.yml": "workflow",
            ".github/workflows/native-audio-engine-ci.yml": "workflow",
            ".michelslab/file-audit-policy.json": "config",
            "docs/audits/FILE_GOVERNANCE_LOG.md": "bitacora",
            "reports/file-governance/SUMMARY.json": "config",
        }
        for path, role in cases.items():
            with self.subTest(path=path):
                self.assertEqual(audit.identify(path,{})[0],role)
        self.assertEqual(audit.identify("external_project/0/metal/T",{})[0],"unknown")

    def test_android_release_ci_ignores_only_file_steward_changes(self):
        workflow=(HERE.parent/".github/workflows/android-ci-release.yml").read_text(encoding="utf-8")
        for section in ("  push:\n", "  pull_request:\n"):
            region=workflow.split(section,1)[1].split("  workflow_dispatch:",1)[0]
            self.assertIn("    paths-ignore:\n",region)
            for exclusion in ("tools/repository_file_auditor.py",
                              "tools/test_repository_file_auditor.py",
                              "reports/file-governance/**"):
                self.assertIn(exclusion,region)
        self.assertIn("  workflow_dispatch:", workflow)

    def test_file_steward_preserves_exact_scan_on_concurrent_main_updates(self):
        workflow=(HERE.parent/".github/workflows/file-governance-audit.yml").read_text(encoding="utf-8")
        publisher=(HERE/"file_steward_publish.py").read_text(encoding="utf-8")
        # One scan at the event SHA; publication may reuse its exact bytes
        # on a newer descendant only if there is no competing output.
        self.assertEqual(workflow.count("python3 tools/repository_file_auditor.py --repo ."),1)
        self.assertIn('test "$(git rev-parse HEAD)" = "$GITHUB_SHA"',workflow)
        self.assertIn("--require-actions --expected-repository michels-lab/LouderMe",workflow)
        self.assertIn('python3 tools/file_steward_publish.py "$GITHUB_SHA"',workflow)
        self.assertIn("competing_inventory_snapshot",publisher)
        self.assertIn("snapshot_run_attempt_mismatch",publisher)
        self.assertIn('git("checkout", snapshot, "--", *outputs)',publisher)
        self.assertIn('["git", "push", "origin", "HEAD:main"]',publisher)
        self.assertNotIn("repository_file_auditor.py",publisher)
        self.assertNotIn("git rebase",workflow+publisher)
        self.assertNotIn("git push --force",workflow+publisher)
        pr=(HERE.parent/".github/workflows/file-steward-pr-validation.yml").read_text(encoding="utf-8")
        for path in (".github/workflows/file-governance-audit.yml","tools/file_steward_publish.py","tools/test_file_steward_publish.py"):
            self.assertIn("'"+path+"'",pr)
        self.assertIn("python3 tools/test_file_steward_publish.py",pr)

    def test_shared_css_and_native_header_have_purpose(self):
        self.assertEqual(audit.identify("shared-components/about-web/about.css", {})[0],"style")
        self.assertEqual(audit.identify("native/audio-engine/include/louderme/AudioEngine.hpp", {})[0],"source")
        self.assertEqual(audit.identify("reports/agent-health.json", {})[0],"config")

    def test_research_taxonomy_not_cloned_into_audio(self):
        source=(HERE/"repository_file_auditor.py").read_text(encoding="utf-8")
        for token in ("cleanproy", "doctor_original", "freesurface", "OpenFOAM case"):
            with self.subTest(token=token):
                self.assertNotIn(token,source)

    def test_agent_contract_is_app_specific_and_synced(self):
        # Read only local sources; no network or cross-repository checkout.
        agents=(HERE.parent/"AGENTS.md").read_text(encoding="utf-8")
        copilot=(HERE.parent/".github/copilot-instructions.md").read_text(encoding="utf-8")
        begin="<!-- MICHELSLAB_SHARED_CONTRACT_BEGIN id=child-agent-core"
        end="<!-- MICHELSLAB_SHARED_CONTRACT_END id=child-agent-core -->"
        pattern=re.compile(re.escape(begin)+r" version=([^\s]+) -->\n(.*?)\n"+re.escape(end),re.S)
        contents=[]
        for text in (agents,copilot):
            self.assertEqual(text.count(begin),1)
            self.assertEqual(text.count(end),1)
            matches=pattern.findall(text)
            self.assertEqual(len(matches),1)
            version,body=matches[0]
            self.assertRegex(version,r"^\d{4}-\d{2}-\d{2}\.\d+$")
            self.assertTrue(body.strip())
            self.assertIn("Mandatory cross-product isolation",body)
            self.assertIn("Each product owns its functionality",body)
            for foreign in ("Data shows only data ingestion/catalog/filter controls",
                            "Field only 3D tools", "scientific canvas",
                            "scientific functional checks and human review"):
                with self.subTest(foreign=foreign):
                    self.assertNotIn(foreign,body)
            contents.append((version,body))
        self.assertEqual(contents[0],contents[1])
        self.assertIn("installed/device/runtime/audio/privacy gates",agents)
        source=(HERE/"repository_file_auditor.py").read_text(encoding="utf-8")
        self.assertIn('"product_runtime_validation":"NOT_CHECKED"',source)
        self.assertNotIn('"scientific_validation":"NOT_CHECKED"',source)

    def test_android_backup_rules_not_disposable(self):
        self.assertEqual(audit.identify("android/app/src/main/res/xml/backup_rules.xml", {})[0], "config")
    def test_audio_native_and_web_assets_have_real_roles(self):
        self.assertEqual(audit.identify("shared-components/about-web/about.css",{})[0],"style")
        self.assertEqual(audit.identify("native/audio-engine/include/louderme/AudioEngine.hpp",{})[0],"source")
        self.assertEqual(audit.identify("reports/agent-health.json",{})[0],"config")
        self.assertEqual(audit.identify("src/MichelsLife/Program.cs.gz.b64",{})[0],"unknown")

    def test_backup_and_draft_labels_are_not_unused_evidence(self):
        for name in ("docs/BACKUP_PREFLIGHT.md","tools/test_granada_backup_preflight.py",
                     "android/PLAY_CONSOLE_SUBMISSION_DRAFT.md"):
            self.assertIsNone(audit.OLD.search(name),name)
        self.assertIsNotNone(audit.OLD.search("legacy/obsolete.test.py"))

    def test_real_source_edit_after_log_needs_reconciliation(self):
        log=self.root/"PROJECT_LOG.md"
        log.write_text("Initial implementation was validated here.\n",encoding="utf-8")
        subprocess.run(["git","-C",str(self.root),"add","PROJECT_LOG.md"],check=True)
        subprocess.run(["git","-C",str(self.root),"commit","-qm","add log"],check=True)
        (self.root/"feature.py").write_text("print(2)\n",encoding="utf-8")
        subprocess.run(["git","-C",str(self.root),"add","feature.py"],check=True)
        subprocess.run(["git","-C",str(self.root),"commit","-qm","change code without log"],check=True)
        dirty=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        self.assertIn("POTENTIAL_UNLOGGED_CHANGES",{x["code"] for x in dirty["findings"]})
        self.assertEqual(audit.log_change_candidates(self.root,"PROJECT_LOG.md"),["feature.py"])
        log.write_text("Code change reviewed.\n",encoding="utf-8")
        subprocess.run(["git","-C",str(self.root),"add","PROJECT_LOG.md"],check=True)
        subprocess.run(["git","-C",str(self.root),"commit","-qm","reconcile log"],check=True)
        clean=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        self.assertNotIn("POTENTIAL_UNLOGGED_CHANGES",{x["code"] for x in clean["findings"]})

    def test_historical_is_not_assumed_obsolete(self):
        self.assertIsNotNone(audit.HISTORY.search("docs/archive/2026-01-01-experiment.md"))
    def test_idempotent_digests(self):
        a=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        b=audit.scan(self.root,self.policy,dt.date(2026,10,21))
        self.assertEqual(a["evidence_fingerprint"],b["evidence_fingerprint"])

if __name__=="__main__": unittest.main()
