import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from verify_canonical_identity import blob_sha, verify, ASSETS

class IdentityTest(unittest.TestCase):
    def test_exact_current_sources(self):
        self.assertEqual(len(ASSETS), 10)
        verify()

    def test_changed_and_missing_bytes_fail(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            path = root / "logo.png"
            original = b"canonical image fixture"
            path.write_bytes(original)
            expected = {"logo.png": blob_sha(original)}
            verify(root, expected)
            path.write_bytes(original[:-1] + b"!")
            with self.assertRaises(ValueError):
                verify(root, expected)
            path.unlink()
            with self.assertRaises(FileNotFoundError):
                verify(root, expected)
