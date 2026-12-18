"""Installer regression: no misleading or forced taskbar pin actions."""
import re
from pathlib import Path
import unittest

class InstallerTaskbarContract(unittest.TestCase):
    def test_no_taskbar_instruction_or_pin_workaround(self):
        root = Path(__file__).resolve().parents[1]
        installer = root / "desktop/installer/LouderMe.iss"
        source = installer.read_text(encoding="utf-8")
        self.assertNotRegex(source, r"(?i)TaskbarPinning[.]txt|(?:Pin)?TaskbarHelp|notepad[.]exe|Show how to pin|Ver cómo anclar|RequestPinCurrentAppAsync|taskbarpin|User Pinned")
        self.assertFalse((installer.parent / "TaskbarPinning.txt").exists())
        self.assertIn("Tasks: desktopicon", source)
        self.assertRegex(source, r'Name: "desktopicon".*Flags: unchecked')

if __name__ == "__main__":
    unittest.main()
