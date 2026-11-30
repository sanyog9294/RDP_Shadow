#!/usr/bin/env python3
"""
RDP Shadow - Input Simulator & Clipboard Security for Linux
Provides hardware-level keyboard typing for GPO password bypass (Ctrl+Shift+P)
and a 20-second automatic clipboard wipe timer to protect sensitive passwords.
"""

import sys
import shutil
import subprocess
from PyQt5.QtCore import QTimer
from PyQt5.QtWidgets import QApplication

class InputSimulator:
    @staticmethod
    def type_text(text: str, window_id: int = None) -> bool:
        """
        Injects keystrokes directly into the target X11 window using xdotool.
        Bypasses remote GPO restrictions that block API credential passing.
        """
        if not text:
            return False

        # Method 1: xdotool (Standard on Debian / Ubuntu)
        if shutil.which("xdotool"):
            try:
                cmd = ["xdotool", "type"]
                if window_id:
                    cmd.extend(["--window", str(window_id)])
                cmd.extend(["--delay", "12", "--", text])
                subprocess.Popen(cmd)
                return True
            except Exception as e:
                sys.stderr.write(f"xdotool typing failed: {e}\n")

        # Method 2: ydotool (Wayland compatible)
        if shutil.which("ydotool"):
            try:
                cmd = ["ydotool", "type", "--", text]
                subprocess.Popen(cmd)
                return True
            except Exception as e:
                sys.stderr.write(f"ydotool typing failed: {e}\n")

        return False

class ClipboardSecurity:
    _clear_timer: QTimer = None

    @classmethod
    def copy_password_with_timer(cls, password: str, seconds: int = 20):
        """
        Copies password to the Linux system clipboard and arms a 20-second auto-clear timer.
        Prevents credentials from persisting in the clipboard buffer.
        """
        if not password:
            return

        clipboard = QApplication.clipboard()
        clipboard.setText(password)

        if cls._clear_timer is None:
            cls._clear_timer = QTimer()
            cls._clear_timer.setSingleShot(True)
            cls._clear_timer.timeout.connect(cls._on_timer_wipe)

        cls._clear_timer.stop()
        cls._clear_timer.start(seconds * 1000)

    @classmethod
    def _on_timer_wipe(cls):
        try:
            clipboard = QApplication.clipboard()
            clipboard.clear()
        except Exception:
            pass
