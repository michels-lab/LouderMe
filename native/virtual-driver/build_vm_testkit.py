#!/usr/bin/env python3
"""Build and verify an isolated-VM TEST KIT from real WDK + .NET + C++ CI output.

No driver installation, code signing, certificate creation, boot-policy changes,
or audio endpoints are accessed. This deliberately CANNOT produce a release.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import io
import os
import re
import stat
import zipfile
from pathlib import Path, PurePosixPath

from package_wdk_lab import verify_zip as verify_unsigned_wdk_zip

PREFIX = "LouderMe-Windows-VM-TEST-LAB/"
INNER = "driver/LouderMe-VirtualRender-LAB-UNSIGNED.zip"
SIDECAR = INNER + ".sha256"
README = "LAB-VM-README.txt"
MANIFEST = "TESTKIT-MANIFEST.json"
SUMS = "TESTKIT-SHA256SUMS.txt"
MUST_HAVE = {
    INNER, SIDECAR, README,
    "bridge/LouderMeAudioBridge.dll",
    "bridge/LouderMeAudioBridge.deps.json",
    "bridge/LouderMeAudioBridge.runtimeconfig.json",
    "bridge/louderme_audio_c.dll",
    "source/LouderMeIndependentTone.dll",
    "source/LouderMeIndependentTone.deps.json",
    "source/LouderMeIndependentTone.runtimeconfig.json",
    "lab/build_vm_testkit.py",
    "lab/package_wdk_lab.py",
    "lab/SignedLabCatalogGuard.ps1",
    "lab/prepare_signed_vm_lab.ps1",
    "lab/run_disposable_lab.ps1",
    "lab/LabProcessGuard.ps1",
    "lab/LabInputIntegrity.ps1",
    "lab/DefaultRenderGuard.ps1",
    "lab/LabEvidenceDirectory.ps1",
    "lab/IndependentGainCheck.ps1",
    "lab/VirtualSourceSilenceCheck.ps1",
    "lab/VirtualSourceCompletionCheck.ps1",
    "lab/VirtualSpeakerMapCheck.ps1",
    "lab/PositiveSourceCheck.ps1",
    "lab/NoSourceControlCheck.ps1",
    "lab/probe_independent_virtual_pcm.ps1",
    "lab/probe_independent_app_route.ps1",
}
FLAGS = ("driver_installed", "driver_signed_for_production",
         "real_audio_verified", "microsoft_store_approved")
FIXED_TIME = (2026, 1, 1, 0, 0, 0)
MAX_ENTRY = 35 * 1024 * 1024
MAX_ARCHIVE = 80 * 1024 * 1024
MAX_TOTAL = 160 * 1024 * 1024
MAX_MEMBERS = 512


def sha(raw: bytes) -> str:
    return hashlib.sha256(raw).hexdigest()


def expected_sidecar(raw: bytes, name: str) -> bytes:
    return f"{sha(raw)}  {name}\n".encode("ascii")


def check_file_name(name: str) -> None:
    p = PurePosixPath(name)
    if (not name or name.startswith("/") or "\\" in name or
            len(name) > 220 or p.as_posix() != name or
            any(x in {"", ".", ".."} for x in name.split("/"))):
        raise ValueError("Unsafe kit entry path")
    # Windows extraction must not reinterpret names as devices, alternate
    # streams, trailing-dot aliases, or other filesystem paths.
    for part in p.parts:
        if (not re.fullmatch(r"[A-Za-z0-9_.-]+", part) or part.endswith(".") or
                part.split(".")[0].upper() in {"CON", "PRN", "AUX", "NUL",
                    *("COM" + str(i) for i in range(1, 10)),
                    *("LPT" + str(i) for i in range(1, 10))}):
            raise ValueError("Unsafe Windows kit entry name")
    if name in (INNER, SIDECAR, README, MANIFEST, SUMS,
                "lab/build_vm_testkit.py", "lab/package_wdk_lab.py"):
        return
    if name.startswith("bridge/") and p.suffix.lower() in (".dll", ".json", ".exe"):
        return
    if name.startswith("source/") and p.suffix.lower() in (".dll", ".json", ".exe"):
        return
    if name.startswith("lab/") and p.suffix.lower() == ".ps1":
        return
    raise ValueError(f"Unexpected kit entry: {name}")


def direct_path(path: Path) -> Path:
    """Refuse relative paths, UNC shares, symlinks and Windows junctions."""
    if not path.is_absolute() or ".." in path.parts or str(path).startswith("\\\\"):
        raise ValueError("VM runtime input must use a direct absolute local path")
    for component in (*reversed(path.parents), path):
        info = component.lstat()
        if (stat.S_ISLNK(info.st_mode) or
                getattr(info, "st_file_attributes", 0) & 0x400):
            raise ValueError("Filesystem link or reparse point refused in VM kit")
    return path


def read_bounded(path: Path, limit: int) -> bytes:
    path = direct_path(path)
    info = path.stat()
    if not stat.S_ISREG(info.st_mode) or not 0 < info.st_size <= limit:
        raise ValueError("Nonregular, empty or oversized VM kit input")
    with path.open("rb") as handle:
        raw = handle.read(limit + 1)
    if not 0 < len(raw) <= limit or len(raw) != info.st_size:
        raise ValueError("VM kit input changed or exceeded its size bound")
    return raw


def collect(stage: Path) -> dict[str, bytes]:
    stage = direct_path(stage.absolute())
    if not stage.is_dir():
        raise ValueError("Kit staging directory must be a real directory")
    result = {}
    total = 0
    for entry in stage.rglob("*"):
        direct_path(entry)
        if entry.is_dir():
            continue
        name = entry.relative_to(stage).as_posix()
        check_file_name(name)
        raw = read_bounded(entry, MAX_ENTRY)
        total += len(raw)
        if len(result) >= MAX_MEMBERS or total > MAX_TOTAL:
            raise ValueError("VM kit exceeds aggregate payload bound")
        result[name] = raw
    return result


def validate_contents(files: dict[str, bytes], *, complete: bool) -> None:
    required = set(MUST_HAVE) | ({MANIFEST, SUMS} if complete else set())
    if not required.issubset(files):
        raise ValueError(f"Incomplete VM kit payload: {sorted(required - files.keys())}")
    lowered = [x.casefold() for x in files]
    if len(lowered) != len(set(lowered)):
        raise ValueError("Case alias collision in VM kit")
    for name, value in files.items():
        check_file_name(name)
        if not value or len(value) > MAX_ENTRY:
            raise ValueError(f"Empty or oversized kit payload: {name}")
    if files[SIDECAR].strip() != expected_sidecar(
            files[INNER], "LouderMe-VirtualRender-LAB-UNSIGNED.zip").strip():
        raise ValueError("Embedded WDK artifact SHA256 sidecar mismatches the driver")
    # Reuse the same verifier that guarded the original full-WDK unsigned ZIP.
    # Check its *actual bytes*, not a path that might be swapped after parsing.
    import io
    with zipfile.ZipFile(io.BytesIO(files[INNER])) as z:
        from package_wdk_lab import ZIP_FILES, ZIP_PREFIX, check_payload, digest
        expected = sorted(ZIP_PREFIX + x for x in ZIP_FILES)
        names = z.namelist()
        if len(names) != len(set(names)) or sorted(names) != expected:
            raise ValueError("Nested WDK ZIP has unexpected/missing members")
        if z.testzip() is not None:
            raise ValueError("Nested WDK ZIP corrupted")
        inner = {x: z.read(ZIP_PREFIX + x) for x in ZIP_FILES}
        check_payload({x: inner[x] for x in (
            "LouderMeVirtualRenderLab.inf", "LouderMeVirtualRenderLab.cat",
            "TabletAudioSample.sys", "LOUDERME_LAB_MANIFEST.json",
            "LICENSE-MS-PL.txt")})
        proof = json.loads(inner["LAB_PACKAGE_PROVENANCE.json"])
        if (proof.get("catalog_signed") is not False or
                proof.get("package_installed") is not False or
                proof.get("real_audio_verified") is not False or
                proof.get("microsoft_store_approved") is not False):
            raise ValueError("Nested driver falsely claims installation/signing")
        checksums = proof.get("source_checksums_sha256", {})
        for n in ("LouderMeVirtualRenderLab.inf", "LouderMeVirtualRenderLab.cat",
                  "TabletAudioSample.sys", "LOUDERME_LAB_MANIFEST.json",
                  "LICENSE-MS-PL.txt"):
            if checksums.get(n) != digest(inner[n]):
                raise ValueError("WDK inner source/provenance SHA256 failed")
        checksum_names = sorted(x for x in ZIP_FILES if x != "SHA256SUMS.txt")
        expected_inner_sums = [f"{digest(inner[x])}  {x}" for x in checksum_names]
        if inner["SHA256SUMS.txt"].decode("ascii").splitlines() != expected_inner_sums:
            raise ValueError("WDK inner SHA256SUMS was altered")
    if complete:
        try:
            manifest = json.loads(files[MANIFEST])
        except (ValueError, UnicodeError) as exc:
            raise ValueError("VM kit manifest is not valid JSON") from exc
        if manifest.get("kind") != "VM_OFFLINE_UNSIGNED_DRIVER_NATIVE_DSP_TEST_ONLY":
            raise ValueError("Wrong VM kit distribution kind")
        if any(manifest.get(k) is not False for k in FLAGS):
            raise ValueError("VM kit manifest misrepresents release readiness")
        if not re.fullmatch(r"[0-9a-f]{40}", manifest.get("source_sha", "")):
            raise ValueError("Missing concrete source commit")
        if not re.fullmatch(r"[0-9]{5,20}", manifest.get("actions_run_id", "")):
            raise ValueError("Missing GitHub Actions run")
        if (manifest["source_sha"] != proof.get("louderme_source_sha") or
                manifest["actions_run_id"] != proof.get("github_actions_run_id")):
            raise ValueError("WDK kernel source/run and own native DSP build differ")
        hashes = {x: sha(v) for x, v in files.items() if x not in (MANIFEST, SUMS)}
        if manifest.get("payload_sha256") != hashes:
            raise ValueError("VM kit manifest payload checksum mismatch")
        checksum_text = files[SUMS].decode("ascii")
        lines = [f"{digest}  {name}" for name, digest in sorted(hashes.items())]
        lines.append(f"{sha(files[MANIFEST])}  {MANIFEST}")
        if checksum_text.splitlines() != lines:
            raise ValueError("VM kit SHA256SUMS does not match payload")


def build(stage: Path, output: Path, source_sha: str, run_id: str) -> None:
    if not re.fullmatch(r"[0-9a-f]{40}", source_sha):
        raise ValueError("Need full lowercase source SHA")
    if not re.fullmatch(r"[0-9]{5,20}", run_id):
        raise ValueError("Need real GitHub Actions run identifier")
    if output.exists() or output.with_suffix(output.suffix + ".sha256").exists():
        raise FileExistsError("Refuse to overwrite a previous VM kit or its hash")
    files = collect(stage)
    if MANIFEST in files or SUMS in files:
        raise ValueError("CI must generate its own kit metadata, never accept staged metadata")
    validate_contents(files, complete=False)
    hashes = {k: sha(v) for k, v in sorted(files.items())}
    metadata = {
        "kind": "VM_OFFLINE_UNSIGNED_DRIVER_NATIVE_DSP_TEST_ONLY",
        "source_sha": source_sha,
        "actions_run_id": run_id,
        **{k: False for k in FLAGS},
        "payload_sha256": hashes,
    }
    files[MANIFEST] = (json.dumps(metadata, indent=2, sort_keys=True) + "\n").encode()
    sums = [f"{h}  {name}" for name, h in sorted(hashes.items())]
    sums.append(f"{sha(files[MANIFEST])}  {MANIFEST}")
    files[SUMS] = ("\n".join(sums) + "\n").encode("ascii")
    validate_contents(files, complete=True)
    output.parent.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(output, "w", compression=zipfile.ZIP_DEFLATED) as z:
        for name in sorted(files):
            info = zipfile.ZipInfo(PREFIX + name, FIXED_TIME)
            info.compress_type = zipfile.ZIP_DEFLATED
            info.external_attr = 0o600 << 16
            z.writestr(info, files[name], compress_type=zipfile.ZIP_DEFLATED)
    verify(output)
    output.with_suffix(output.suffix + ".sha256").write_bytes(
        expected_sidecar(output.read_bytes(), output.name))


def verify(path: Path, expected_sha256: str | None = None) -> dict[str, bytes]:
    raw = read_bounded(path.absolute(), MAX_ARCHIVE)
    # The operator must obtain this digest independently from the approved
    # Actions artifact. A sidecar next to an untrusted ZIP is not authority.
    if expected_sha256 is not None and (
            not re.fullmatch(r"[a-f0-9]{64}", expected_sha256) or
            sha(raw) != expected_sha256):
        raise ValueError("VM kit SHA256 does not match independent approval")
    with zipfile.ZipFile(io.BytesIO(raw)) as z:
        names = z.namelist()
        if (len(names) > MAX_MEMBERS or len(names) != len(set(names)) or
                not all(x.startswith(PREFIX) for x in names)):
            raise ValueError("Duplicate, excessive or untrusted VM kit members")
        if sum(info.file_size for info in z.infolist()) > MAX_TOTAL:
            raise ValueError("VM kit exceeds aggregate payload bound")
        files = {}
        for info in z.infolist():
            mode = (info.external_attr >> 16) & 0xffff
            if (not 0 < info.file_size <= MAX_ENTRY or
                    stat.S_ISLNK(mode) or info.is_dir()):
                raise ValueError("Invalid VM kit member size or type")
            name = info.filename[len(PREFIX):]
            check_file_name(name)
            files[name] = z.read(info)  # CRC checked by zipfile after bounds
    validate_contents(files, complete=True)
    return files


def verify_runtime(archive: Path, expected_sha256: str, source_sha: str,
                   run_id: str, root: Path, runner_dir: Path,
                   bridge: Path, tone: Path, inner: Path, sidecar: Path) -> None:
    """Bind actual VM payload and trusted checkout scripts to one kit.

    This is a read-only phase-boundary check, not a filesystem sandbox or
    signature for production deployment. Launch from separately trusted
    source checkout, never from the untrusted ZIP.
    """
    direct_path(archive)
    root = direct_path(root)
    runner_dir = direct_path(runner_dir)
    if not runner_dir.is_dir() or runner_dir == root / "lab":
        raise ValueError("Use the separately trusted checkout, not extracted lab scripts")
    files = verify(archive, expected_sha256)
    manifest = json.loads(files[MANIFEST])
    if manifest["source_sha"] != source_sha or manifest["actions_run_id"] != run_id:
        raise ValueError("VM kit source SHA or Actions run differs from approval")
    actual = collect(root)
    if actual.keys() != files.keys() or any(
            sha(actual[name]) != sha(raw) for name, raw in files.items()):
        raise ValueError("Extracted VM kit differs from approved complete payload")
    for path, relative in (
            (bridge, "bridge/LouderMeAudioBridge.dll"),
            (tone, "source/LouderMeIndependentTone.dll"),
            (inner, INNER), (sidecar, SIDECAR)):
        actual_path = direct_path(path)
        if os.path.normcase(str(actual_path)) != os.path.normcase(str(root / relative)):
            raise ValueError("Runtime input is not the exact approved kit path")
    for name, raw in files.items():
        if name.startswith("lab/"):
            trusted_script = runner_dir / PurePosixPath(name).relative_to("lab")
            if sha(read_bounded(trusted_script, MAX_ENTRY)) != sha(raw):
                raise ValueError("Trusted checkout lab script differs from approved kit")



def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--stage", type=Path)
    parser.add_argument("--output", type=Path)
    parser.add_argument("--source-sha", type=str)
    parser.add_argument("--run-id", type=str)
    parser.add_argument("--verify", type=Path)
    parser.add_argument("--verify-runtime", type=Path, help="exact extracted kit root")
    parser.add_argument("--expected-kit-sha256")
    parser.add_argument("--runner-dir", type=Path)
    parser.add_argument("--bridge-path", type=Path)
    parser.add_argument("--source-path", type=Path)
    parser.add_argument("--inner-zip-path", type=Path)
    parser.add_argument("--inner-sidecar-path", type=Path)
    args = parser.parse_args()
    if args.verify_runtime:
        values = (args.verify, args.expected_kit_sha256, args.source_sha,
                  args.run_id, args.verify_runtime, args.runner_dir,
                  args.bridge_path, args.source_path, args.inner_zip_path,
                  args.inner_sidecar_path)
        if not all(values):
            parser.error("Runtime verification requires approved ZIP, digest, source SHA, run, root and exact executed paths")
        verify_runtime(*values)
        print("VM_KIT_RUNTIME_PROVENANCE_PASS")
        return
    if args.verify:
        verify(args.verify)
        print("PASS: complete offline Windows VM driver+bridge+DSP kit verified (NOT signed/installed).")
        return
    if not all([args.stage, args.output, args.source_sha, args.run_id]):
        parser.error("Building requires --stage, --output, --source-sha, --run-id")
    build(args.stage, args.output, args.source_sha, args.run_id)
    print("PASS: source-pinned unsigned WDK+native audio VM kit built; NOT signed or installed.")


if __name__ == "__main__":
    main()
