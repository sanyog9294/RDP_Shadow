#!/usr/bin/env python3
"""
RDP Shadow - Portable Package Builder for Linux
Assembles standalone, zero-installation portable tar.gz distribution.
"""

import os
import sys
import io
import time
import tarfile

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
SRC_DIR = os.path.join(BASE_DIR, "src")
PORTABLE_DIR = os.path.join(BASE_DIR, "Portable")
PORTABLE_NAME = "rdp-shadow-v1.0.0-linux-x64-portable"
OUTPUT_TAR_GZ = os.path.join(PORTABLE_DIR, f"{PORTABLE_NAME}.tar.gz")

LAUNCHER_SCRIPT = """#!/usr/bin/env bash
# ==============================================================================
# RDP Shadow - Portable Zero-Install Runner for Linux
# ==============================================================================
set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" >/dev/null 2>&1 && pwd)"
export PYTHONPATH="${SCRIPT_DIR}/src:${PYTHONPATH}"

# Check for python3
if ! command -v python3 &>/dev/null; then
    echo "Error: Python 3 is required to run RDP Shadow."
    echo "Please install Python 3 via: sudo apt install python3"
    exit 1
fi

# Check for PyQt5
if ! python3 -c "import PyQt5" 2>/dev/null; then
    echo "Notice: PyQt5 is required for the user interface."
    echo "Installing missing runtime dependencies:"
    echo "sudo apt update && sudo apt install -y python3-pyqt5 freerdp2-x11 xdotool"
fi

exec python3 "${SCRIPT_DIR}/src/rdp_shadow.py" "$@"
"""

README_TEXT = """==============================================================================
RDP SHADOW (PORTABLE EDITION FOR LINUX)
Version 1.0.0 (x64 / amd64)
==============================================================================

RDP Shadow Portable runs directly from this folder without root installation.

HOW TO RUN:
-----------
1. Ensure Python 3 and PyQt5 are installed:
   sudo apt install -y python3 python3-pyqt5 freerdp2-x11 xdotool

2. Make the launcher executable:
   chmod +x rdp-shadow-portable.sh

3. Launch RDP Shadow:
   ./rdp-shadow-portable.sh

FEATURES:
---------
- Single-window embedded RDP tabs (Google Chrome dark theme)
- DPAPI-equivalent AES-256 encrypted local credential storage
- GPO Password Auto-Type Assist (Ctrl+Shift+P)
- 20-second automatic clipboard wipe timer
- Support & Donate modal with BHIM UPI QR Standee and Crypto

For installation across the system via .deb package, see the Stable/ directory.
"""

def build_portable():
    os.makedirs(PORTABLE_DIR, exist_ok=True)
    print(f"Building Portable Linux package: {OUTPUT_TAR_GZ}...")

    # Write launcher and readme in Portable dir too for direct uncompressed use
    launcher_file = os.path.join(PORTABLE_DIR, "rdp-shadow-portable.sh")
    with open(launcher_file, "w", encoding="utf-8", newline="\n") as f:
        f.write(LAUNCHER_SCRIPT)

    readme_file = os.path.join(PORTABLE_DIR, "README-PORTABLE.txt")
    with open(readme_file, "w", encoding="utf-8", newline="\n") as f:
        f.write(README_TEXT)

    # Build tar.gz
    with tarfile.open(OUTPUT_TAR_GZ, mode="w:gz") as tar:
        # 1. Launcher script
        l_bytes = LAUNCHER_SCRIPT.encode("utf-8")
        ti = tarfile.TarInfo(name=f"{PORTABLE_NAME}/rdp-shadow-portable.sh")
        ti.size = len(l_bytes)
        ti.mode = 0o755
        ti.mtime = int(time.time())
        tar.addfile(ti, io.BytesIO(l_bytes))

        # 2. README
        r_bytes = README_TEXT.encode("utf-8")
        ti = tarfile.TarInfo(name=f"{PORTABLE_NAME}/README.txt")
        ti.size = len(r_bytes)
        ti.mode = 0o644
        ti.mtime = int(time.time())
        tar.addfile(ti, io.BytesIO(r_bytes))

        # 3. Source files
        for root, _, files in os.walk(SRC_DIR):
            for file in files:
                full_path = os.path.join(root, file)
                rel_path = os.path.relpath(full_path, SRC_DIR).replace("\\", "/")
                target_path = f"{PORTABLE_NAME}/src/{rel_path}"

                with open(full_path, "rb") as f:
                    content = f.read()
                if file.endswith((".py", ".sh", ".desktop", ".txt")):
                    content = content.replace(b"\r\n", b"\n")

                ti = tarfile.TarInfo(name=target_path)
                ti.size = len(content)
                ti.mode = 0o755 if file.endswith((".py", ".sh")) else 0o644
                ti.mtime = int(time.time())
                tar.addfile(ti, io.BytesIO(content))

    sz = os.path.getsize(OUTPUT_TAR_GZ)
    print(f"[OK] Successfully built Portable package: {OUTPUT_TAR_GZ} ({sz} bytes / {sz/1024:.1f} KB)")

if __name__ == "__main__":
    build_portable()
