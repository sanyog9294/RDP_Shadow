#!/usr/bin/env bash
# RDP Shadow Linux Launch Wrapper
APP_DIR="/usr/share/rdp-shadow"
export PYTHONPATH="${APP_DIR}:${PYTHONPATH}"
exec /usr/bin/python3 "${APP_DIR}/rdp_shadow.py" "$@"
