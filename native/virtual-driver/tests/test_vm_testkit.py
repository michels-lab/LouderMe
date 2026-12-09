"""Device-free adversarial tests of the single offline Windows VM test kit."""
import json
import pathlib
import shutil
import subprocess
import sys
import tempfile
import unittest
import zipfile

ROOT = pathlib.Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))
from test_package_wdk_lab import PinnedWdkArtifactTests
import build_vm_testkit as vm


class VmKitTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = pathlib.Path(self.tmp.name)
        self.wdk = PinnedWdkArtifactTests()
        self.wdk.setUp()
        self.wdk.build()
        self.stage = self.root / "stage"
        self.stage.mkdir()
        self.kit = self.root / "LouderMe-Windows-VM-TEST-LAB.zip"
        for n in vm.MUST_HAVE:
            f = self.stage / n
            f.parent.mkdir(parents=True, exist_ok=True)
            if n == vm.INNER:
                f.write_bytes(self.wdk.output.read_bytes())
            elif n == vm.SIDECAR:
                f.write_bytes(vm.expected_sidecar(
                    self.wdk.output.read_bytes(), "LouderMe-VirtualRender-LAB-UNSIGNED.zip"))
            elif n.endswith(".json"):
                f.write_text('{"runtimeOptions": {"tfm": "net10.0"}}')
            elif n.endswith(".dll"):
                f.write_bytes(b"MZ" + n.encode())
            else:
                f.write_text("VM lab fixture " + n)

    def tearDown(self):
        self.wdk.tearDown()
        self.tmp.cleanup()

    def build(self):
        vm.build(self.stage, self.kit, "0" * 40, "43329002049")

    def alter(self, name, payload):
        with zipfile.ZipFile(self.kit) as z:
            files = {x: z.read(x) for x in z.namelist()}
        files[vm.PREFIX + name] = payload
        self.kit.unlink()
        with zipfile.ZipFile(self.kit, "w") as z:
            for n, raw in files.items():
                z.writestr(n, raw)

    def test_real_unsigned_wdk_and_native_bridge_bundle_contract(self):
        self.build()
        vm.verify(self.kit)
        with zipfile.ZipFile(self.kit) as z:
            manifest = json.loads(z.read(vm.PREFIX + vm.MANIFEST))
        self.assertFalse(manifest["real_audio_verified"])
        self.assertFalse(manifest["driver_signed_for_production"])
        self.assertEqual(manifest["actions_run_id"], "43329002049")
        self.assertTrue(self.kit.with_suffix(".zip.sha256").is_file())
        with self.assertRaises(FileExistsError):
            self.build()

    def test_mutated_native_dsp_and_manifest_claims_are_refused(self):
        self.build()
        self.alter("bridge/louderme_audio_c.dll", b"MZ tampered")
        with self.assertRaises(ValueError):
            vm.verify(self.kit)
        self.kit.unlink()
        self.kit.with_suffix(".zip.sha256").unlink()
        self.build()
        with zipfile.ZipFile(self.kit) as z:
            info = json.loads(z.read(vm.PREFIX + vm.MANIFEST))
        info["real_audio_verified"] = True
        self.alter(vm.MANIFEST, json.dumps(info).encode())
        with self.assertRaises(ValueError):
            vm.verify(self.kit)

    def test_sidecar_or_unsigned_driver_tampering_is_refused(self):
        sidecar = self.stage / vm.SIDECAR
        sidecar.write_text("0" * 64 + "  LouderMe-VirtualRender-LAB-UNSIGNED.zip")
        with self.assertRaises(ValueError):
            self.build()
        sidecar.write_bytes(vm.expected_sidecar(
            self.wdk.output.read_bytes(), "LouderMe-VirtualRender-LAB-UNSIGNED.zip"))
        nested = self.stage / vm.INNER
        nested.write_bytes(b"not a genuine unsigned WDK ZIP")
        with self.assertRaises((ValueError, zipfile.BadZipFile)):
            self.build()

    def test_missing_real_source_or_own_dsp_refused(self):
        (self.stage / "source/LouderMeIndependentTone.dll").unlink()
        with self.assertRaises(ValueError):
            self.build()
        (self.stage / "source/LouderMeIndependentTone.dll").write_bytes(b"MZ")
        (self.stage / "bridge/louderme_audio_c.dll").unlink()
        with self.assertRaises(ValueError):
            self.build()

    def test_driver_dsp_commit_and_actions_run_must_match(self):
        with self.assertRaises(ValueError):
            vm.build(self.stage, self.kit, "b" * 40, "43329002049")
        with self.assertRaises(ValueError):
            vm.build(self.stage, self.kit, "0" * 40, "43342673254")
        self.assertFalse(self.kit.exists())

    def test_extra_executable_symlink_path_and_case_alias_refused(self):
        extra = self.stage / "evil.exe"
        extra.write_bytes(b"MZ")
        with self.assertRaises(ValueError):
            self.build()
        extra.unlink()
        # Model distinct case aliases at the exact shared validator,
        # rather than overwriting the real DLL on ordinary Windows NTFS.
        alias = "bridge/louderme_aUdio_c.DLL"
        files = vm.collect(self.stage)
        files[alias] = b"MZ"
        with self.assertRaisesRegex(ValueError, "Case alias collision"):
            vm.validate_contents(files, complete=False)
        sym = self.stage / "lab/junction.ps1"
        try:
            sym.symlink_to(self.stage / "lab/run_disposable_lab.ps1")
        except OSError:
            pass
        else:
            with self.assertRaises(ValueError):
                self.build()
            sym.unlink()
        # The real archive parser must independently reject both names,
        # even when the extracting filesystem could collapse them.
        self.build()
        with zipfile.ZipFile(self.kit, "a") as z:
            z.writestr(vm.PREFIX + alias, b"MZ")
        with self.assertRaisesRegex(ValueError, "Case alias collision"):
            vm.verify(self.kit)

    def runtime_fixture(self):
        self.build()
        with zipfile.ZipFile(self.kit) as z:
            z.extractall(self.root)
        extracted = self.root / vm.PREFIX.rstrip("/")
        trusted = self.root / "trusted-source"
        shutil.copytree(extracted / "lab", trusted)
        args = dict(archive=self.kit, expected_sha256=vm.sha(self.kit.read_bytes()),
                    source_sha="0" * 40, run_id="43329002049", root=extracted,
                    runner_dir=trusted,
                    bridge=extracted / "bridge/LouderMeAudioBridge.dll",
                    tone=extracted / "source/LouderMeIndependentTone.dll",
                    inner=extracted / vm.INNER, sidecar=extracted / vm.SIDECAR)
        return args

    def test_runtime_complete_payload_and_exact_executed_paths(self):
        args = self.runtime_fixture()
        vm.verify_runtime(**args)
        for key in ("bridge", "tone", "inner", "sidecar"):
            other = self.root / ("different-" + key)
            shutil.copyfile(args[key], other)
            with self.subTest(key=key), self.assertRaises(ValueError):
                vm.verify_runtime(**{**args, key: other})
        with self.assertRaises(ValueError):
            vm.verify_runtime(**{**args, "runner_dir": args["root"] / "lab"})

    def test_runtime_cli_receipt_is_fail_closed(self):
        args = self.runtime_fixture()
        command = [sys.executable, "-E", "-s", "-B", str(ROOT / "build_vm_testkit.py"),
                   "--verify", str(args["archive"]),
                   "--verify-runtime", str(args["root"]),
                   "--expected-kit-sha256", args["expected_sha256"],
                   "--source-sha", args["source_sha"], "--run-id", args["run_id"],
                   "--runner-dir", str(args["runner_dir"]),
                   "--bridge-path", str(args["bridge"]), "--source-path", str(args["tone"]),
                   "--inner-zip-path", str(args["inner"]),
                   "--inner-sidecar-path", str(args["sidecar"])]
        passed = subprocess.run(command, capture_output=True, text=True, timeout=30)
        self.assertEqual(passed.returncode, 0, passed.stderr)
        self.assertEqual(passed.stdout.strip(), "VM_KIT_RUNTIME_PROVENANCE_PASS")
        self.assertEqual(passed.stderr, "")
        command[command.index("--expected-kit-sha256") + 1] = "b" * 64
        denied = subprocess.run(command, capture_output=True, text=True, timeout=30)
        self.assertNotEqual(denied.returncode, 0)
        self.assertNotIn("VM_KIT_RUNTIME_PROVENANCE_PASS", denied.stdout)

    def test_runtime_mixed_build_approval_and_archive_replacement(self):
        args = self.runtime_fixture()
        for key, wrong in (("source_sha", "b" * 40),
                           ("run_id", "43342673254"),
                           ("expected_sha256", "c" * 64)):
            with self.subTest(key=key), self.assertRaises(ValueError):
                vm.verify_runtime(**{**args, key: wrong})
        self.alter("bridge/louderme_audio_c.dll", b"MZ different build")
        with self.assertRaises(ValueError):
            vm.verify_runtime(**args)

    def test_runtime_dependency_and_script_mutation_detected_at_recheck(self):
        (self.stage / "bridge/NAudio.Core.dll").write_bytes(b"MZ dependency")
        args = self.runtime_fixture()
        vm.verify_runtime(**args)
        for path in (args["root"] / "bridge/NAudio.Core.dll",
                     args["root"] / "source/LouderMeIndependentTone.deps.json",
                     args["runner_dir"] / "probe_independent_app_route.ps1",
                     args["runner_dir"] / "package_wdk_lab.py"):
            original = path.read_bytes()
            path.write_bytes(bytes([original[0] ^ 1]) + original[1:])
            with self.subTest(path=path.name), self.assertRaises(ValueError):
                vm.verify_runtime(**args)
            path.write_bytes(original)
            vm.verify_runtime(**args)
        extra = args["root"] / "bridge/unapproved.dll"
        extra.write_bytes(b"MZ extra")
        with self.assertRaises(ValueError):
            vm.verify_runtime(**args)
        extra.unlink()
        args["tone"].unlink()
        with self.assertRaises(ValueError):
            vm.verify_runtime(**args)

    def test_runtime_reparse_and_windows_alias_paths_rejected(self):
        args = self.runtime_fixture()
        for name in ("bridge/CON.dll", "bridge/foo.dll:stream",
                     "bridge/alias./evil.dll"):
            with self.subTest(name=name), self.assertRaises(ValueError):
                vm.check_file_name(name)
        link = self.root / "link"
        try:
            link.symlink_to(args["root"], target_is_directory=True)
        except OSError:
            return
        with self.assertRaises(ValueError):
            vm.verify_runtime(**{**args, "root": link})

    def test_unexpected_zip_members_or_traversal_rejected(self):
        self.build()
        with zipfile.ZipFile(self.kit, "a") as z:
            z.writestr(vm.PREFIX + "../escape.exe", b"MZ")
        with self.assertRaises(ValueError):
            vm.verify(self.kit)


if __name__ == "__main__":
    unittest.main()
