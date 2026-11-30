#!/usr/bin/env python3
"""
RDP Shadow - Multi-Tab Remote Desktop & Terminal Management (Linux Edition)
Provides single-window tabbed FreeRDP embedding, ChromeTabStrip, DPAPI-equivalent
encrypted storage, GPO hardware typing assist, and 20s clipboard security timer.
"""

import os
import sys
from PyQt5.QtWidgets import (
    QApplication, QMainWindow, QWidget, QVBoxLayout, QHBoxLayout,
    QLabel, QLineEdit, QPushButton, QStackedWidget, QScrollArea,
    QGridLayout, QFrame, QMenu, QMessageBox, QAction, QShortcut
)
from PyQt5.QtCore import Qt, QSize, QTimer
from PyQt5.QtGui import QIcon, QFont, QPixmap, QColor, QKeySequence

# Add src to sys.path
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from connection_manager import ConnectionManager, ConnectionModel
from chrome_tab_strip import ChromeTabStrip
from rdp_session_embed import RdpSessionPanel
from input_simulator import InputSimulator, ClipboardSecurity
from dialogs.edit_connection_dialog import EditConnectionDialog
from dialogs.select_connection_dialog import SelectConnectionDialog
from dialogs.gpo_helper_dialog import GpoHelperDialog
from dialogs.donate_dialog import DonateDialog

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.setWindowTitle("RDP Shadow - Multi-Tab Remote Desktop (Linux)")
        self.resize(1180, 750)
        self.manager = ConnectionManager()
        self.session_panels = {}  # index -> RdpSessionPanel

        # Load Icon
        icon_path = os.path.join(os.path.dirname(__file__), "resources", "app.png")
        if os.path.exists(icon_path):
            self.setWindowIcon(QIcon(icon_path))

        self.apply_theme()
        self.init_ui()
        self.setup_shortcuts()

    def apply_theme(self):
        self.setStyleSheet("""
            QMainWindow {
                background-color: #121316;
            }
            QWidget {
                color: #ECECED;
                font-family: 'Segoe UI', Ubuntu, Cantarell, sans-serif;
            }
            QScrollBar:vertical {
                background: #18191D;
                width: 10px;
                border-radius: 5px;
            }
            QScrollBar::handle:vertical {
                background: #373C46;
                border-radius: 5px;
            }
            QScrollBar::handle:vertical:hover {
                background: #4F5460;
            }
            QScrollBar::add-line:vertical, QScrollBar::sub-line:vertical {
                height: 0px;
            }
        """)

    def init_ui(self):
        central = QWidget(self)
        self.setCentralWidget(central)
        main_layout = QVBoxLayout(central)
        main_layout.setContentsMargins(0, 0, 0, 0)
        main_layout.setSpacing(0)

        # 1. Top Chrome Tab Strip
        self.tab_strip = ChromeTabStrip(self)
        self.tab_strip.tab_selected.connect(self.on_tab_selected)
        self.tab_strip.tab_closed.connect(self.on_tab_closed)
        self.tab_strip.add_tab_clicked.connect(self.on_quick_pick_connection)
        main_layout.addWidget(self.tab_strip)

        # 2. Main Stacked Widget (Page 0: Home, Page 1..N: RDP Sessions)
        self.stack = QStackedWidget(self)
        main_layout.addWidget(self.stack, 1)

        # Build Page 0: Home Page
        self.home_widget = self.build_home_page()
        self.stack.addWidget(self.home_widget)

    def setup_shortcuts(self):
        # Shift+Esc: Toggle Fullscreen
        self.shortcut_fs = QShortcut(QKeySequence("Shift+Esc"), self)
        self.shortcut_fs.activated.connect(self.toggle_fullscreen)

        # Ctrl+Shift+P: GPO Keystroke typing assist
        self.shortcut_gpo = QShortcut(QKeySequence("Ctrl+Shift+P"), self)
        self.shortcut_gpo.activated.connect(self.on_gpo_hotkey_triggered)

    def toggle_fullscreen(self):
        if self.isFullScreen():
            self.showNormal()
            self.tab_strip.show()
        else:
            self.showFullScreen()

    def on_gpo_hotkey_triggered(self):
        idx = self.tab_strip.selected_index
        if idx in self.session_panels:
            panel = self.session_panels[idx]
            pwd = panel.connection.password
            if pwd:
                win_id = int(panel.embed_container.winId()) if hasattr(panel, "embed_container") else None
                InputSimulator.type_text(pwd, window_id=win_id)

    def build_home_page(self) -> QWidget:
        widget = QWidget()
        layout = QVBoxLayout(widget)
        layout.setContentsMargins(32, 24, 32, 20)
        layout.setSpacing(20)

        # Top Bar: Quick Connect & Title
        top_bar = QHBoxLayout()
        top_bar.setSpacing(14)

        lbl_logo = QLabel("🛡️ RDP SHADOW")
        lbl_logo.setStyleSheet("color: #64B5F6; font-size: 18px; font-weight: 900; letter-spacing: 1px;")
        top_bar.addWidget(lbl_logo)

        self.txt_quick = QLineEdit()
        self.txt_quick.setPlaceholderText("Enter Computer Name or IP Address (e.g. 192.168.1.10)...")
        self.txt_quick.setStyleSheet("""
            QLineEdit {
                background-color: #1C1E24;
                color: #FFFFFF;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 10px 14px;
                font-size: 13px;
            }
            QLineEdit:focus { border: 1px solid #1A73E8; }
        """)
        self.txt_quick.returnPressed.connect(self.on_quick_connect_clicked)
        top_bar.addWidget(self.txt_quick, 1)

        btn_connect = QPushButton("⚡ Connect")
        btn_connect.setStyleSheet("""
            QPushButton {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: none;
                border-radius: 6px;
                padding: 10px 22px;
                font-weight: bold;
                font-size: 13px;
            }
            QPushButton:hover { background-color: #1557B0; }
        """)
        btn_connect.clicked.connect(self.on_quick_connect_clicked)
        top_bar.addWidget(btn_connect)

        btn_connect_all = QPushButton("⚡ Connect All")
        btn_connect_all.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #64B5F6;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 10px 18px;
                font-weight: bold;
                font-size: 13px;
            }
            QPushButton:hover { background-color: #2B2D33; }
        """)
        btn_connect_all.clicked.connect(self.on_connect_all_clicked)
        top_bar.addWidget(btn_connect_all)

        layout.addLayout(top_bar)

        # Action Strip: Add PC, GPO Helper, Donate
        action_strip = QHBoxLayout()
        action_strip.setSpacing(12)

        btn_add = QPushButton("➕ Add Remote Computer")
        btn_add.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #00E676;
                border: 1px solid #2E5A36;
                border-radius: 6px;
                padding: 8px 18px;
                font-weight: bold;
            }
            QPushButton:hover { background-color: #27382B; }
        """)
        btn_add.clicked.connect(self.on_add_computer_clicked)
        action_strip.addWidget(btn_add)

        btn_gpo = QPushButton("🛡️ GPO Shadowing Guide")
        btn_gpo.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #ECECED;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 8px 16px;
            }
            QPushButton:hover { background-color: #2B2D33; }
        """)
        btn_gpo.clicked.connect(self.open_gpo_dialog)
        action_strip.addWidget(btn_gpo)

        action_strip.addStretch()

        btn_donate = QPushButton("❤️ Support & Donate")
        btn_donate.setStyleSheet("""
            QPushButton {
                background-color: #381E26;
                color: #FF5252;
                border: 1px solid #5C2630;
                border-radius: 6px;
                padding: 8px 18px;
                font-weight: bold;
            }
            QPushButton:hover { background-color: #4A242E; }
        """)
        btn_donate.clicked.connect(self.open_donate_dialog)
        action_strip.addWidget(btn_donate)

        layout.addLayout(action_strip)

        # Saved PCs Grid
        layout.addWidget(QLabel("SAVED REMOTE MACHINES (DOUBLE-CLICK TO CONNECT):"))
        self.scroll_area = QScrollArea()
        self.scroll_area.setWidgetResizable(True)
        self.scroll_area.setStyleSheet("border: none; background: transparent;")
        
        self.grid_container = QWidget()
        self.grid_layout = QGridLayout(self.grid_container)
        self.grid_layout.setSpacing(16)
        self.scroll_area.setWidget(self.grid_container)
        layout.addWidget(self.scroll_area, 1)

        self.refresh_saved_grid()

        # Footer Tab Bar
        footer = QHBoxLayout()
        footer.addWidget(QLabel("RDP Shadow v1.0.0 (Linux Edition) • Zero Telemetry • DPAPI-Equivalent Security"))
        footer.addStretch()
        lbl_hint = QLabel("💡 Tip: Press Shift+Esc for Fullscreen • Ctrl+Shift+P for Password Auto-Fill")
        lbl_hint.setStyleSheet("color: #8E929B; font-size: 11px;")
        footer.addWidget(lbl_hint)
        layout.addLayout(footer)

        return widget

    def refresh_saved_grid(self):
        # Clear existing items
        while self.grid_layout.count():
            item = self.grid_layout.takeAt(0)
            if item.widget():
                item.widget().deleteLater()

        connections = self.manager.connections
        cols = 3
        for idx, conn in enumerate(connections):
            card = self.create_pc_card(conn)
            r = idx // cols
            c = idx % cols
            self.grid_layout.addWidget(card, r, c)

    def create_pc_card(self, conn: ConnectionModel) -> QFrame:
        card = QFrame()
        card.setStyleSheet("""
            QFrame {
                background-color: #1A1C22;
                border: 1px solid #2B2D33;
                border-radius: 10px;
                padding: 12px;
            }
            QFrame:hover {
                border: 1px solid #1A73E8;
                background-color: #20232B;
            }
        """)
        card.setCursor(Qt.PointingHandCursor)
        card_layout = QVBoxLayout(card)
        card_layout.setSpacing(6)

        # Header: Icon + Name
        h_layout = QHBoxLayout()
        lbl_icon = QLabel("🖥️")
        lbl_icon.setStyleSheet("font-size: 24px;")
        h_layout.addWidget(lbl_icon)

        name_layout = QVBoxLayout()
        lbl_name = QLabel(conn.name)
        lbl_name.setStyleSheet("color: #FFFFFF; font-size: 14px; font-weight: bold;")
        name_layout.addWidget(lbl_name)

        lbl_server = QLabel(conn.server)
        lbl_server.setStyleSheet("color: #64B5F6; font-size: 12px; font-family: monospace;")
        name_layout.addWidget(lbl_server)
        h_layout.addLayout(name_layout, 1)

        # Status badge
        badge = QLabel("READY")
        badge.setStyleSheet("color: #00E676; font-size: 10px; font-weight: bold; background: #1C2E20; padding: 2px 6px; border-radius: 4px;")
        h_layout.addWidget(badge)
        card_layout.addLayout(h_layout)

        # Details
        user_text = f"User: {conn.username}" if conn.username else "User: (Prompt at Login)"
        lbl_user = QLabel(user_text)
        lbl_user.setStyleSheet("color: #8E929B; font-size: 11px;")
        card_layout.addWidget(lbl_user)

        # Connect Button on card
        btn_connect = QPushButton("⚡ Connect in Tab")
        btn_connect.setStyleSheet("""
            QPushButton {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: none;
                border-radius: 5px;
                padding: 6px 12px;
                font-weight: bold;
                font-size: 11px;
                margin-top: 6px;
            }
            QPushButton:hover { background-color: #1557B0; }
        """)
        btn_connect.clicked.connect(lambda: self.connect_to_session(conn))
        card_layout.addWidget(btn_connect)

        # Context menu
        card.setContextMenuPolicy(Qt.CustomContextMenu)
        card.customContextMenuRequested.connect(lambda pos: self.show_card_context_menu(card, conn, pos))
        card.mouseDoubleClickEvent = lambda event: self.connect_to_session(conn)

        return card

    def show_card_context_menu(self, card, conn: ConnectionModel, pos):
        menu = QMenu(self)
        menu.setStyleSheet("""
            QMenu {
                background-color: #202227;
                color: #ECECED;
                border: 1px solid #373C46;
                padding: 4px;
            }
            QMenu::item {
                padding: 8px 24px;
                border-radius: 4px;
            }
            QMenu::item:selected {
                background-color: #1A73E8;
                color: #FFFFFF;
            }
        """)
        act_connect = menu.addAction("⚡ Connect in New Tab")
        act_edit = menu.addAction("✏️ Edit PC")
        act_dup = menu.addAction("📋 Duplicate PC")
        act_copy_pass = menu.addAction("🔑 Copy Password (20s Auto-Wipe)")
        menu.addSeparator()
        act_del = menu.addAction("🗑️ Delete PC")

        action = menu.exec_(card.mapToGlobal(pos))
        if action == act_connect:
            self.connect_to_session(conn)
        elif action == act_edit:
            self.edit_computer(conn)
        elif action == act_dup:
            self.manager.duplicate(conn.id)
            self.refresh_saved_grid()
        elif action == act_copy_pass:
            if conn.password:
                ClipboardSecurity.copy_password_with_timer(conn.password, 20)
                QMessageBox.information(self, "Password Copied", "Password copied to clipboard.\nIt will automatically wipe in 20 seconds for security.")
            else:
                QMessageBox.information(self, "No Password", "No saved password for this connection.")
        elif action == act_del:
            reply = QMessageBox.question(self, "Delete PC", f"Are you sure you want to delete '{conn.name}'?", QMessageBox.Yes | QMessageBox.No)
            if reply == QMessageBox.Yes:
                self.manager.delete(conn.id)
                self.refresh_saved_grid()

    def connect_to_session(self, conn: ConnectionModel):
        panel = RdpSessionPanel(conn, self)
        tab_idx = self.tab_strip.add_session_tab(conn.name, tag=conn)
        self.stack.addWidget(panel)
        self.session_panels[tab_idx] = panel
        self.tab_strip.select_tab(tab_idx)

    def on_tab_selected(self, index: int):
        if index == 0:
            self.stack.setCurrentIndex(0)
        else:
            if index in self.session_panels:
                panel = self.session_panels[index]
                self.stack.setCurrentWidget(panel)

    def on_tab_closed(self, index: int):
        if index <= 0:
            return
        if index in self.session_panels:
            panel = self.session_panels[index]
            panel.close_session()
            self.stack.removeWidget(panel)
            del self.session_panels[index]
            panel.deleteLater()

        self.tab_strip.remove_tab(index)

    def on_quick_connect_clicked(self):
        target = self.txt_quick.text().strip()
        if not target:
            return
        temp_conn = ConnectionModel(
            name=f"RDP: {target}",
            server=target,
            username="Administrator"
        )
        self.connect_to_session(temp_conn)

    def on_connect_all_clicked(self):
        for conn in self.manager.connections:
            self.connect_to_session(conn)

    def on_quick_pick_connection(self):
        dlg = SelectConnectionDialog(self.manager, self)
        if dlg.exec_() == SelectConnectionDialog.Accepted and dlg.selected_connection:
            self.connect_to_session(dlg.selected_connection)

    def on_add_computer_clicked(self):
        new_conn = ConnectionModel()
        dlg = EditConnectionDialog(new_conn, self)
        if dlg.exec_() == EditConnectionDialog.Accepted:
            self.manager.add(new_conn)
            self.refresh_saved_grid()

    def edit_computer(self, conn: ConnectionModel):
        dlg = EditConnectionDialog(conn, self)
        if dlg.exec_() == EditConnectionDialog.Accepted:
            self.manager.update(conn)
            self.refresh_saved_grid()

    def open_gpo_dialog(self):
        dlg = GpoHelperDialog(self)
        dlg.exec_()

    def open_donate_dialog(self):
        dlg = DonateDialog(self)
        dlg.exec_()

    def closeEvent(self, event):
        active_count = len(self.session_panels)
        if active_count > 0:
            reply = QMessageBox.question(
                self,
                "Exit RDP Shadow",
                f"You have {active_count} active remote desktop session(s) open.\nAre you sure you want to disconnect and exit?",
                QMessageBox.Yes | QMessageBox.No
            )
            if reply != QMessageBox.Yes:
                event.ignore()
                return

        for p in self.session_panels.values():
            p.close_session()
        event.accept()

def main():
    app = QApplication(sys.argv)
    app.setApplicationName("RDP Shadow")
    app.setOrganizationName("RDP Shadow Project")
    win = MainWindow()
    win.show()
    sys.exit(app.exec_())

if __name__ == "__main__":
    main()
