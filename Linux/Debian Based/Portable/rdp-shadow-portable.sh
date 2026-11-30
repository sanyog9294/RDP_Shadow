#!/usr/bin/env bash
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
