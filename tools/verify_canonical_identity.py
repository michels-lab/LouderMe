#!/usr/bin/env python3
"""Offline byte-identity gate shared by Android and Windows; no rendering claim."""
from pathlib import Path
import hashlib

ROOT = Path(__file__).resolve().parents[1]
ASSETS = {
    "app/src/main/assets/branding/michels-lab/official-mark.png": "d92418d1525a47fe6c1a8374a622b9497697cf63",
    "desktop/src/LouderMeDesktop/Assets/MichelsLabMark.png": "d92418d1525a47fe6c1a8374a622b9497697cf63",
    "app/src/main/assets/branding/michels-lab/official-lockup.png": "7fd48093968b31ddacd3098f5b15d962de580652",
    "desktop/src/LouderMeDesktop/Assets/MichelsLabLockup.png": "7fd48093968b31ddacd3098f5b15d962de580652",
    "desktop/src/LouderMeDesktop/Assets/MichelsLabCanonicalLockup.png": "7fd48093968b31ddacd3098f5b15d962de580652",
    "app/src/main/assets/branding/louderme/official-app-icon.svg": "caf8391e37a4662e6c6027215bd88a43bac1730c",
    "app/src/main/assets/branding/louderme/official-mark.svg": "3163e1a2541c7f303e84744133f6e22e2acb00c0",
    "app/src/main/assets/branding/louderme/official-lockup.svg": "0fcb5b563a2d1adc5d7e08e8f9d46ef24b0f36c5",
    "app/src/main/res/drawable/michel_duarte_avatar.jpg": "18fe1a68722850c3d8f918dc0799f46ffeb6dbaf",
    "desktop/src/LouderMeDesktop/Assets/MichelDuarte.jpg": "18fe1a68722850c3d8f918dc0799f46ffeb6dbaf",
}

def blob_sha(data: bytes) -> str:
    return hashlib.sha1(f"blob {len(data)}".encode() + bytes([0]) + data).hexdigest()

def verify(root=ROOT, assets=ASSETS):
    for relative, expected in assets.items():
        data = (root / relative).read_bytes()
        # Git for Windows may materialize canonical text blobs with CRLF.
        # Normalize only SVG line endings; PNG/JPEG are never transformed.
        if relative.endswith(".svg"):
            data = data.replace(b"\r\n", b"\n")
        if blob_sha(data) != expected:
            raise ValueError(f"Canonical master asset mismatch: {relative}")

if __name__ == "__main__":
    verify()
    print(f"PASS: {len(ASSETS)} exact master identity assets; no rendering claim.")
