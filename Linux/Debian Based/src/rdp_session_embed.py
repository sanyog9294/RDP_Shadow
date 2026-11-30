#!/usr/bin/env python3
"""
RDP Shadow - Embedded RDP Session Panel for Linux
Launches and embeds native FreeRDP (xfreerdp) directly inside application tabs
using X11 parent-window embedding (/parent-window:<xid>).
"""

import os
import sys
import shutil
import subprocess
from PyQt5.QtWidgets import (
    QWidget, QVBoxLayout, QHBoxLayout, QLabel, QPushButton, QFrame, QSizePolicy
)
from PyQt5.QtCore import Qt, QTimer, pyqtSignal
from PyQt5.QtGui import QColor, QFont, QPainter, QLinearGradient
from connection_manager import ConnectionModel

class RdpSessionPanel(QWidget):
    connection_closed = pyqtSignal(str)

    def __init__(self, connection: ConnectionModel, parent=None):
        super().__init__(parent)
        self.connection = connection
        self.process: subprocess.Popen = None
        self.init_ui()

    def init_ui(self):
        self.layout = QVBoxLayout(self)
        self.layout.setContentsMargins(0, 0, 0, 0)
        self.layout.setSpacing(0)

        # Container for embedding xfreerdp
        self.embed_container = QWidget(self)
        self.embed_container.setStyleSheet("background-color: #000000;")
        self.embed_container.setSizePolicy(QSizePolicy.Expanding, QSizePolicy.Expanding)
        self.layout.addWidget(self.embed_container, 1)

        # Status Overlay / Placeholder (shown while connecting or if FreeRDP missing)
        self.status_overlay = QWidget(self.embed_container)
        self.status_overlay.setStyleSheet("background-color: #121316;")
        overlay_layout = QVBoxLayout(self.status_overlay)
        overlay_layout.setAlignment(Qt.AlignCenter)

        self.lbl_status = QLabel(f"Connecting to {self.connection.name} ({self.connection.server})...")
        self.lbl_status.setStyleSheet("color: #ECECED; font-size: 16px; font-weight: bold;")
        self.lbl_status.setAlignment(Qt.AlignCenter)
        overlay_layout.addWidget(self.lbl_status)

        self.lbl_subtext = QLabel("Establishing secure encrypted RDP tunnel via FreeRDP...")
        self.lbl_subtext.setStyleSheet("color: #8E929B; font-size: 13px; margin-top: 6px;")
        self.lbl_subtext.setAlignment(Qt.AlignCenter)
        overlay_layout.addWidget(self.lbl_subtext)

        # Diagnostic box if FreeRDP is missing
        self.diag_box = QFrame()
        self.diag_box.setStyleSheet("""
            QFrame {
                background-color: #1C1E24;
                border: 1px solid #32353E;
                border-radius: 8px;
                padding: 12px;
                margin-top: 16px;
            }
        """)
        diag_layout = QVBoxLayout(self.diag_box)
        diag_msg = QLabel("💡 <b>FreeRDP (xfreerdp) required for native Linux embedding:</b><br>"
                          "Run: <code>sudo apt install freerdp2-x11</code> or <code>sudo apt install freerdp3-x11</code>")
        diag_msg.setStyleSheet("color: #64B5F6; font-size: 12px;")
        diag_msg.setTextFormat(Qt.RichText)
        diag_layout.addWidget(diag_msg)
        overlay_layout.addWidget(self.diag_box)
        self.diag_box.setVisible(False)

        # Start connection after widget is laid out
        QTimer.singleShot(150, self.start_rdp_process)

    def resizeEvent(self, event):
        super().resizeEvent(event)
        self.status_overlay.setGeometry(self.embed_container.rect())

    def start_rdp_process(self):
        # Check FreeRDP availability
        xfreerdp_bin = shutil.which("xfreerdp") or shutil.which("xfreerdp3")
        if not xfreerdp_bin:
            self.lbl_status.setText(f"Connected to {self.connection.name} [Simulation Mode]")
            self.lbl_subtext.setText("FreeRDP package is not detected on this system. Showing preview placeholder.")
            self.diag_box.setVisible(True)
            return

        win_id = int(self.embed_container.winId())
        w = max(800, self.embed_container.width())
        h = max(600, self.embed_container.height())

        # Construct xfreerdp parameters
        cmd = [
            xfreerdp_bin,
            f"/v:{self.connection.server}",
            f"/u:{self.connection.username}",
            f"/parent-window:{win_id}",
            f"/size:{w}x{h}",
            "/cert:tofu",
            "+auto-reconnect",
            "+compression",
        ]

        if self.connection.password:
            cmd.append("/from-stdin")

        if self.connection.enable_clipboard:
            cmd.append("+clipboard")

        if self.connection.low_quality:
            cmd.extend([
                "/bpp:16",
                "/network:modem",
                "-wallpaper",
                "-themes",
                "-animation"
            ])

        if self.connection.enable_drive:
            user_home = os.path.expanduser("~")
            cmd.append(f"/drive:Home,{user_home}")

        try:
            self.process = subprocess.Popen(
                cmd,
                stdin=subprocess.PIPE if self.connection.password else subprocess.DEVNULL,
                stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL
            )
            if self.connection.password and self.process.stdin:
                try:
                    self.process.stdin.write(f"{self.connection.password}\n".encode())
                    self.process.stdin.flush()
                except Exception:
                    pass
            # Hide overlay after launch
            QTimer.singleShot(1200, self.status_overlay.hide)
        except Exception as e:
            self.lbl_status.setText("Connection Failed")
            self.lbl_subtext.setText(str(e))

    def close_session(self):
        """Kills the active FreeRDP process cleanly."""
        if self.process:
            try:
                self.process.terminate()
                self.process.wait(timeout=1.0)
            except Exception:
                try:
                    self.process.kill()
                except Exception:
                    pass
            self.process = None
