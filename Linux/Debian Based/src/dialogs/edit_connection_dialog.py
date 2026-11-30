#!/usr/bin/env python3
"""
RDP Shadow - Add/Edit Connection Dialog for Linux
Provides clean modal for configuring remote PC credentials and display options.
"""

from PyQt5.QtWidgets import (
    QDialog, QVBoxLayout, QHBoxLayout, QLabel, QLineEdit, QComboBox,
    QCheckBox, QPushButton, QFrame, QMessageBox
)
from PyQt5.QtCore import Qt
from connection_manager import ConnectionModel

class EditConnectionDialog(QDialog):
    def __init__(self, connection: ConnectionModel = None, parent=None):
        super().__init__(parent)
        self.connection = connection or ConnectionModel()
        self.is_edit = connection is not None
        self.setWindowTitle("Edit Remote Computer" if self.is_edit else "Add New Remote Computer")
        self.setFixedSize(480, 520)
        self.setStyleSheet("""
            QDialog {
                background-color: #18191D;
                color: #ECECED;
            }
            QLabel {
                color: #B2B5BC;
                font-size: 12px;
                font-weight: bold;
            }
            QLineEdit, QComboBox {
                background-color: #202227;
                color: #FFFFFF;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 8px 12px;
                font-size: 13px;
            }
            QLineEdit:focus, QComboBox:focus {
                border: 1px solid #1A73E8;
            }
            QCheckBox {
                color: #ECECED;
                font-size: 12px;
                spacing: 8px;
            }
        """)
        self.init_ui()

    def init_ui(self):
        layout = QVBoxLayout(self)
        layout.setContentsMargins(24, 20, 24, 20)
        layout.setSpacing(14)

        # Header Title
        title = QLabel("💻 Remote Computer Configuration")
        title.setStyleSheet("color: #FFFFFF; font-size: 16px; font-weight: bold; margin-bottom: 4px;")
        layout.addWidget(title)

        # Computer Label / Display Name
        layout.addWidget(QLabel("DISPLAY NAME / LABEL:"))
        self.txt_name = QLineEdit(self.connection.name)
        self.txt_name.setPlaceholderText("e.g. Office Ubuntu Server, Win11 Workstation")
        layout.addWidget(self.txt_name)

        # Server IP / Hostname
        layout.addWidget(QLabel("SERVER IP OR HOSTNAME:"))
        self.txt_server = QLineEdit(self.connection.server)
        self.txt_server.setPlaceholderText("e.g. 192.168.1.150 or rdp.domain.local")
        layout.addWidget(self.txt_server)

        # Username
        layout.addWidget(QLabel("USERNAME:"))
        self.txt_user = QLineEdit(self.connection.username)
        self.txt_user.setPlaceholderText("e.g. Administrator or user")
        layout.addWidget(self.txt_user)

        # Password
        layout.addWidget(QLabel("PASSWORD (DPAPI-EQUIVALENT AES ENCRYPTED):"))
        self.txt_pass = QLineEdit(self.connection.password)
        self.txt_pass.setEchoMode(QLineEdit.Password)
        self.txt_pass.setPlaceholderText("••••••••••••")
        layout.addWidget(self.txt_pass)

        # Resolution Dropdown
        layout.addWidget(QLabel("RESOLUTION:"))
        self.combo_res = QComboBox()
        self.combo_res.addItems([
            "Auto-Fit (Smart Sizing)",
            "1920x1080 (Full HD)",
            "1366x768 (Laptop Standard)",
            "1280x720 (HD)",
            "2560x1440 (2K QHD)"
        ])
        index = self.combo_res.findText(self.connection.resolution)
        if index >= 0:
            self.combo_res.setCurrentIndex(index)
        layout.addWidget(self.combo_res)

        # Options Checkboxes
        self.chk_low_quality = QCheckBox("⚡ Low Bandwidth Mode (16-bit color, compression, no wallpaper)")
        self.chk_low_quality.setChecked(self.connection.low_quality)
        layout.addWidget(self.chk_low_quality)

        self.chk_clipboard = QCheckBox("📋 Bidirectional Clipboard Redirection")
        self.chk_clipboard.setChecked(self.connection.enable_clipboard)
        layout.addWidget(self.chk_clipboard)

        self.chk_drive = QCheckBox("📁 Redirect Local Home Directory (/drive:Home)")
        self.chk_drive.setChecked(self.connection.enable_drive)
        layout.addWidget(self.chk_drive)

        layout.addStretch()

        # Action Buttons
        btn_layout = QHBoxLayout()
        btn_layout.setSpacing(12)

        self.btn_cancel = QPushButton("Cancel")
        self.btn_cancel.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #ECECED;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 10px 18px;
                font-weight: bold;
            }
            QPushButton:hover {
                background-color: #2B2D33;
            }
        """)
        self.btn_cancel.clicked.connect(self.reject)
        btn_layout.addWidget(self.btn_cancel)

        self.btn_save = QPushButton("💾 Save Computer")
        self.btn_save.setStyleSheet("""
            QPushButton {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: none;
                border-radius: 6px;
                padding: 10px 22px;
                font-weight: bold;
            }
            QPushButton:hover {
                background-color: #1557B0;
            }
        """)
        self.btn_save.clicked.connect(self.save)
        btn_layout.addWidget(self.btn_save)

        layout.addLayout(btn_layout)

    def save(self):
        name = self.txt_name.text().strip()
        server = self.txt_server.text().strip()
        if not name or not server:
            QMessageBox.warning(self, "Validation Error", "Please provide both Display Name and Server IP/Hostname.")
            return

        self.connection.name = name
        self.connection.server = server
        self.connection.username = self.txt_user.text().strip()
        self.connection.password = self.txt_pass.text()
        self.connection.resolution = self.combo_res.currentText()
        self.connection.low_quality = self.chk_low_quality.isChecked()
        self.connection.enable_clipboard = self.chk_clipboard.isChecked()
        self.connection.enable_drive = self.chk_drive.isChecked()
        self.accept()
