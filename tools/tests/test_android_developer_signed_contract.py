"""Retired edition regression guard; no APK build, install or signer access."""
import unittest
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
GRADLE = "app/build.gradle.kts"
CI = ".github/workflows/android-ci-release.yml"
TEMPLATE = "infra/private-developer-signer/.github/workflows/developer-android-signed-owner-qa.yml"


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


def check(gradle, workflow, template):
    if set(re.findall(r'create\("([^"]+)"\)', gradle)) != {"play", "sideload"}:
        raise AssertionError("Only public Play and Direct flavors may exist")
    if 'buildConfigField("boolean", "DEVELOPER_EDITION", "false")' not in gradle:
        raise AssertionError("Public app must disable retired UI")
    if re.search(r'applicationIdSuffix|developerVersionCode|"DEVELOPER_EDITION", "true"', gradle):
        raise AssertionError("Retired package or override reintroduced")
    for token in ("assembleDeveloper", "testDeveloper", "developer_qa:",
                  "capture_android_developer.py", "developer-debug.apk",
                  "developer-release-unsigned.apk", "LOUDERME_DEVELOPER_"):
        if token in workflow:
            raise AssertionError("Active retired CI surface: " + token)
    for token in (":app:testPlayDebugUnitTest", ":app:testSideloadDebugUnitTest",
                  ":app:assembleSideloadRelease", "needs: [validate, visual_qa]",
                  "signed_visual_qa:", "publish_private_release:", "verify_signed_android_evidence.py"):
        if token not in workflow:
            raise AssertionError("Normal product QA lost: " + token)
    if "permissions: {}" not in template or "exit 1" not in template:
        raise AssertionError("Retired private template must fail closed")
    for token in ("secrets.", "uses:", "assembleDeveloper", "apksigner", "upload-artifact"):
        if token in template:
            raise AssertionError("Retired template could execute signing/build: " + token)


class RetiredEditionTests(unittest.TestCase):
    def test_active_surfaces(self):
        self.assertFalse((ROOT / ".github/workflows/developer-android-signed-owner-qa.yml").exists())
        check(read(GRADLE), read(CI), read(TEMPLATE))

    def test_old_behaviors_fail(self):
        original = [read(GRADLE), read(CI), read(TEMPLATE)]
        for index, addition in ((0, '\ncreate("developer") {}\n'),
                                (0, '\napplicationIdSuffix = ".developer"\n'),
                                (1, '\n  developer_qa:\n'),
                                (1, '\n  run: gradle :app:assembleDeveloperRelease\n'),
                                (2, '\n  run: apksigner sign\n')):
            altered = original.copy()
            altered[index] += addition
            with self.subTest(addition=addition), self.assertRaises(AssertionError):
                check(*altered)

    def test_normal_gate_cannot_be_removed(self):
        with self.assertRaises(AssertionError):
            check(read(GRADLE), read(CI).replace("signed_visual_qa:", "removed:"), read(TEMPLATE))


if __name__ == "__main__":
    unittest.main()
