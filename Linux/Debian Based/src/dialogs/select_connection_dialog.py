#!/usr/bin/env python3
"""
RDP Shadow - Select Connection Dialog ([+] Quick Connect Modal)
Provides fast machine picker with search filter to connect in a new tab.
"""

from PyQt5.QtWidgets import (
    QDialog, QVBoxLayout, QHBoxLayout, QLabel, QLineEdit, QListWidget,
    QListWidgetItem, QPushButton
)
from PyQt5.QtCore import Qt
from connection_manager import ConnectionManager, ConnectionModel

class SelectConnectionDialog(QDialog):
    def __init__(self, manager: ConnectionManager, parent=None):
        super().__init__(parent)
        self.manager = manager
        self.selected_connection = None
        self.setWindowTitle("Select Remote Connection")
        self.setFixedSize(450, 420)
        self.setStyleSheet("""
            QDialog {
                background-color: #18191D;
                color: #ECECED;
            }
            QLineEdit {
                background-color: #202227;
                color: #FFFFFF;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 8px 12px;
                font-size: 13px;
            }
            QListWidget {
                background-color: #202227;
                color: #FFFFFF;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 4px;
            }
            QListWidget::item {
                padding: 10px;
                border-bottom: 1px solid #2B2D33;
                border-radius: 4px;
            }
            QListWidget::item:hover {
                background-color: #2B2D33;
            }
            QListWidget::item:selected {
                background-color: #1A73E8;
                color: #FFFFFF;
            }
        """)
        self.init_ui()

    def init_ui(self):
        layout = QVBoxLayout(self)
        layout.setContentsMargins(20, 18, 20, 18)
        layout.setSpacing(12)

        title = QLabel("⚡ Open Remote Machine in New Tab")
        title.setStyleSheet("color: #FFFFFF; font-size: 15px; font-weight: bold;")
        layout.addWidget(title)

        self.txt_search = QLineEdit()
        self.txt_search.setPlaceholderText("🔍 Type to search by name or IP...")
        self.txt_search.textChanged.connect(self.filter_list)
        layout.addWidget(self.txt_search)

        self.list_widget = QListWidget()
        self.list_widget.itemDoubleClicked.connect(self.connect_selected)
        layout.addWidget(self.list_widget, 1)

        btn_layout = QHBoxLayout()
        self.btn_cancel = QPushButton("Cancel")
        self.btn_cancel.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #ECECED;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 8px 16px;
            }
            QPushButton:hover { background-color: #2B2D33; }
        """)
        self.btn_cancel.clicked.connect(self.reject)
        btn_layout.addWidget(self.btn_cancel)

        self.btn_connect = QPushButton("⚡ Connect")
        self.btn_connect.setStyleSheet("""
            QPushButton {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: none;
                border-radius: 6px;
                padding: 8px 20px;
                font-weight: bold;
            }
            QPushButton:hover { background-color: #1557B0; }
        """)
        self.btn_connect.clicked.connect(self.connect_selected)
        btn_layout.addWidget(self.btn_connect)

        layout.addLayout(btn_layout)
        self.populate()

    def populate(self):
        self.list_widget.clear()
        query = self.txt_search.text().lower().strip()
        for conn in self.manager.connections:
            if not query or (query in conn.name.lower() or query in conn.server.lower()):
                item = QListWidgetItem(f"🖥️  {conn.name} ({conn.server})")
                item.setData(Qt.UserRole, conn)
                self.list_widget.addItem(item)
        if self.list_widget.count() > 0:
            self.list_widget.setCurrentRow(0)

    def filter_list(self):
        self.populate()

    def connect_selected(self):
        current = self.list_widget.currentItem()
        if current:
            self.selected_connection = current.data(Qt.UserRole)
            self.accept()
