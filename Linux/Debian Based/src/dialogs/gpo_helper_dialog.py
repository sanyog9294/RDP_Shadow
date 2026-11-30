#!/usr/bin/env python3
"""
RDP Shadow - GPO Helper Dialog for Linux
Provides guidance on enabling remote desktop shadowing in domain Group Policies
and explains hardware keyboard keystroke injection (Ctrl+Shift+P).
"""

from PyQt5.QtWidgets import (
    QDialog, QVBoxLayout, QHBoxLayout, QLabel, QTextBrowser, QPushButton
)
from PyQt5.QtCore import Qt

class GpoHelperDialog(QDialog):
    def __init__(self, parent=None):
        super().__init__(parent)
        self.setWindowTitle("Group Policy (GPO) Shadowing & Credentials Guide")
        self.setFixedSize(620, 500)
        self.setStyleSheet("""
            QDialog {
                background-color: #18191D;
                color: #ECECED;
            }
            QTextBrowser {
                background-color: #202227;
                color: #D6D8DE;
                border: 1px solid #373C46;
                border-radius: 8px;
                padding: 14px;
                font-size: 13px;
                line-height: 1.5;
            }
            QPushButton {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: none;
                border-radius: 6px;
                padding: 10px 24px;
                font-weight: bold;
            }
            QPushButton:hover {
                background-color: #1557B0;
            }
        """)
        self.init_ui()

    def init_ui(self):
        layout = QVBoxLayout(self)
        layout.setContentsMargins(20, 20, 20, 20)
        layout.setSpacing(14)

        header = QLabel("🛡️ Remote Desktop Shadowing & GPO Bypass")
        header.setStyleSheet("color: #FFFFFF; font-size: 16px; font-weight: bold;")
        layout.addWidget(header)

        browser = QTextBrowser()
        browser.setHtml("""
            <h3 style="color:#64B5F6; margin-top:0;">1. What is RDP Shadowing?</h3>
            <p>Windows Terminal Services allows an administrator or authorized user to view or control an active remote session without logging the remote user out.</p>

            <h3 style="color:#64B5F6;">2. Enabling GPO Shadow Policy</h3>
            <p>On target Windows servers or domain controllers:</p>
            <ol>
                <li>Open <b>gpedit.msc</b> (Group Policy Editor).</li>
                <li>Navigate to: <code>Computer Configuration &gt; Administrative Templates &gt; Windows Components &gt; Remote Desktop Services &gt; Remote Desktop Session Host &gt; Connections</code>.</li>
                <li>Enable <b>"Set rules for remote control of Remote Desktop Services user sessions"</b>.</li>
                <li>Choose: <i>"Full Control without user's permission"</i> or <i>"Full Control with user's permission"</i>.</li>
            </ol>

            <h3 style="color:#64B5F6;">3. GPO Password Bypass (Ctrl+Shift+P)</h3>
            <p>If domain policy prevents automated password submission over FreeRDP API:</p>
            <ul>
                <li>Press <b>Ctrl+Shift+P</b> while focused on the remote session tab.</li>
                <li>RDP Shadow triggers simulated X11 hardware typing (via <code>xdotool</code>) to type the saved password directly into the login prompt.</li>
                <li>Alternatively, right-click the session tab to copy the password. It will be <b>automatically wiped from the clipboard in 20 seconds</b> for maximum security.</li>
            </ul>
        """)
        layout.addWidget(browser, 1)

        btn_layout = QHBoxLayout()
        btn_layout.addStretch()
        btn_close = QPushButton("Got it, Close")
        btn_close.clicked.connect(self.accept)
        btn_layout.addWidget(btn_close)

        layout.addLayout(btn_layout)
