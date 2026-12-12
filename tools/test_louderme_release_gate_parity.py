#!/usr/bin/env python3
"""Fail closed when Windows stable-release checks lag behind the tested build.

This is a read-only source and release-gate regression test. It does NOT
pretend to compile an installer or validate physical audio.
"""
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
BUILD = ROOT / ".github/workflows/build-louderme-desktop.yml"
RELEASE = ROOT / ".github/workflows/release-louderme-desktop.yml"
ACCEPTANCE = ROOT / "desktop/tools/check_windows_installed_acceptance.ps1"
ABOUT = ROOT / "desktop/src/LouderMeDesktop/AboutForm.cs"
PROJECT = ROOT / "desktop/src/LouderMeDesktop/LouderMeDesktop.csproj"
LOGO_SOURCE = ROOT / "desktop/src/LouderMeDesktop/Assets/MichelsLabCanonicalLockup.png"
EXPECTED_SHA = "d03e8549af2cbcb04c2329029a02f0cd078972ce1b1ff948ef66c3aebe7d10f4"
LEGACY_SHA = "7819ef5c7d1a5c338c67c9bbd517e5448724a5cf"


def check_native_build_triggers(build: str, project: str) -> None:
    # Keep the automatic Windows installer/portable proof attached to both
    # native implementation owners, not just managed UI edits. The bridge
    # files are linked by the real desktop csproj, and C++ is embedded by
    # build_native_direct_dsp.ps1. The stable release trigger stays unchanged.
    if "../../../native/windows-bridge/*.cs" not in project:
        raise AssertionError("Re-evaluate native build triggers after bridge ownership changes")
    events = build.split("\npermissions:", 1)[0]
    for event in ("push", "pull_request"):
        match = re.search(rf"(?m)^  {event}:\s*\n(?P<body>(?:    [^\n]*\n|\n)*)", events)
        if not match:
            raise AssertionError(f"Windows build missing {event} event")
        paths = re.search(r"(?m)^    paths:\s*\n(?P<body>(?:      [^\n]*\n)*)", match.group("body"))
        if not paths:
            raise AssertionError(f"Windows build missing {event} path filters")
        filters = re.findall(r"(?m)^      - '([^']+)'\s*$", paths.group("body"))
        for required in ("desktop/**", "native/audio-engine/**", "native/windows-bridge/**",
                         "tools/test_louderme_release_gate_parity.py"):
            if filters.count(required) != 1:
                raise AssertionError(f"Windows {event} must include exactly one native/package dependency: {required}")


def check_gates(build: str, release: str, about: str, project: str, acceptance: str) -> None:
    check_native_build_triggers(build, project)
    for label, script in (("build", build), ("stable release", release)):
        for required in (
            "python tools/test_louderme_desktop_logo.py",
            "python tools/verify_canonical_identity.py",
            "MichelsLabCanonicalLockup.png",
            EXPECTED_SHA,
            "MichelsLabDarkLockup",
            "MichelDuarte.jpg",
            "Equalizer APO",
            "desktop/tools/build_native_direct_dsp.ps1",
        ):
            if required not in script:
                raise AssertionError(f"{label} omits approved logo/About check: {required}")
        # Both pipelines must execute the exact same staged script, once and in order.
        phases = []
        for phase in ("Prepare", "Validate", "Uninstall"):
            marker = f"desktop/tools/check_windows_installed_acceptance.ps1 -Phase {phase} -Version"
            if script.count(marker) != 1:
                raise AssertionError(f"{label} omits or duplicates installed acceptance phase {phase}")
            phases.append(script.index(marker))
            step = script[script.rfind("      - name:", 0, phases[-1]):phases[-1]]
            if not re.search(r"timeout-minutes: [1-9][0-9]*", step):
                raise AssertionError(f"{label} has no finite deadline for {phase}")
        if phases != sorted(phases) or "desktop/tools/test_windows_qa_process.ps1" not in script:
            raise AssertionError(f"{label} has invalid installed acceptance order or missing process fixture")
        for forbidden in (LEGACY_SHA, "Assets/MichelsLabLockup.png",
                          "'MichelsLabLockup'", "--check-developer-contract", "--developer-smoke-test"):
            if forbidden in script:
                raise AssertionError(f"{label} accepts obsolete or corrupted logo: {forbidden}")
    # The shared implementation, not comments in the workflows, owns
    # all installed acceptance checks. A removed command must fail parity.
    shared_required = (
        "desktop/tools/check_windows_settings_upgrade.ps1 -Phase Prepare",
        "desktop/tools/check_windows_settings_upgrade.ps1 -Phase Candidate",
        "desktop/tools/check_windows_settings_upgrade.ps1 -Phase AfterUninstall",
        "desktop/tools/check_packaged_native_direct.ps1",
        "desktop/tools/check_developer_installed.ps1",
        "desktop/tools/windows_launch_smoke.ps1",
        "desktop/tools/capture_windows_visual.ps1",
        "tools/visual_release_gate.py",
        "windows-desktop --surfaces home,about,equalizer,splash,native-direct",
        "tools/verify_windows_shipping_provenance.py",
        "BRAND_VISUAL_GEOMETRY_PASS",
        "Installed main window launch gate failed",
        "Invoke-LouderMeQaProcess -Exe $setup",
        "Invoke-LouderMeQaProcess -Exe $uninstaller",
        "Final owned uninstall left the installed executable",
    )
    for required in shared_required:
        if required not in acceptance:
            raise AssertionError(f"Shared installed acceptance omits {required}")
    if "Start-Process" in acceptance or "WaitForExit()" in acceptance:
        raise AssertionError("Shared acceptance reintroduced an unbounded direct wait")
    if "Assets.MichelsLabDarkLockup.png" not in about:
        raise AssertionError("Real Windows About form does not load approved studio artwork")
    if "MichelsLabCanonicalLockup.png" not in project or (
        "MichelsLabDarkLockup.png" not in project
    ):
        raise AssertionError("Approved source and dark-surface logo must be embedded")
    if "python tools/test_louderme_release_gate_parity.py" not in build or (
        "python tools/test_louderme_release_gate_parity.py" not in release
    ):
        raise AssertionError("Both build and stable publishing must enforce the same guard")
    for release_step in (
        "pwsh -File desktop/tools/verify_release_identity.ps1",
        "--check-apo-contract",
        "--check-settings-contract",
        "gh release view $tag",
        "gh release create $tag",
    ):
        if release_step not in release:
            raise AssertionError(f"Stable Windows release lost an important gate: {release_step}")
    version_match = re.search(r"<Version>(\d+\.\d+\.\d+)</Version>", project)
    if not version_match:
        raise AssertionError("Windows version must be explicit in project metadata")
    if f"desktop/releases/v{version_match.group(1)}.md" not in release and (
        '$notes = "desktop/releases/v$v.md"' not in release
    ):
        raise AssertionError("Publishing must use version-matching release notes")


def main() -> None:
    texts = [p.read_text(encoding="utf-8") for p in (BUILD, RELEASE, ABOUT, PROJECT, ACCEPTANCE)]
    check_gates(*texts)
    # Negative controls guard against repeating the exact regression that
    # caused the initial 0.1.17 publish job to fail after the WinForms build.
    mutants = [
        (1, texts[1].replace("MichelsLabCanonicalLockup.png",
                            "MichelsLabLockup.png")),
        (1, texts[1].replace(EXPECTED_SHA, LEGACY_SHA)),
        (1, texts[1].replace("MichelsLabDarkLockup", "MichelsLabLockup")),
        (4, texts[4].replace("tools/visual_release_gate.py",
                            "tools/fake_visual_gate.py")),
        (1, texts[1].replace("--check-settings-contract",
                             "--skip-settings-contract")),
        (4, texts[4].replace("desktop/tools/check_developer_installed.ps1",
                            "desktop/tools/skip_retired_guard.ps1")),
        (4, texts[4].replace("check_windows_settings_upgrade.ps1 -Phase Candidate",
                            "check_windows_settings_upgrade.ps1 -Phase Skipped")),
        (4, texts[4].replace("check_windows_settings_upgrade.ps1 -Phase AfterUninstall",
                            "check_windows_settings_upgrade.ps1 -Phase Skipped")),
        (0, texts[0].replace("check_windows_installed_acceptance.ps1 -Phase Validate", "check_windows_installed_acceptance.ps1 -Phase Skipped")),
        (1, texts[1].replace("timeout-minutes: 30", "timeout-minutes: 0")),
        (4, texts[4].replace("Invoke-LouderMeQaProcess -Exe $setup", "Start-Process -FilePath $setup")),
        (4, texts[4].replace("Installed main window launch gate failed", "Ignored launch failure")),
    ]
    # Individually remove each dependency in push and pull_request.
    # The old workflow omitted both native filters entirely.
    for pattern in ("native/audio-engine/**", "native/windows-bridge/**",
                    "tools/test_louderme_release_gate_parity.py"):
        line = f"      - '{pattern}'\n"
        first = texts[0].find(line)
        last = texts[0].rfind(line)
        if texts[0].count(line) != 2:
            raise AssertionError(f"Expected one {pattern} filter per event")
        for position in (first, last):
            mutants.append((0, texts[0][:position] + texts[0][position + len(line):]))
    for case, (index, candidate) in enumerate(mutants, start=1):
        altered = list(texts)
        altered[index] = candidate
        if altered[index] == texts[index]:
            raise AssertionError("Test mutation did not change its target")
        try:
            check_gates(*altered)
        except AssertionError:
            continue
        raise AssertionError(f"Unsafe release gate mutation {case} was accepted")
    if not LOGO_SOURCE.is_file() or LOGO_SOURCE.stat().st_size != 526482:
        raise AssertionError("Approved Michel's Lab source PNG is missing")
    print(f"PASS: build/release shared installed acceptance parity and {len(mutants)} negative publishing/trigger regressions")


if __name__ == "__main__":
    main()
