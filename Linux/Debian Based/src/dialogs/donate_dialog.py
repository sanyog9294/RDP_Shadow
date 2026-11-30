#!/usr/bin/env python3
"""
RDP Shadow - Support & Donate Dialog for Linux
Provides spacious ~60% screen width layout, static display badges (zero TextBoxes),
single-click copy buttons with green toast feedback, and authentic BHIM UPI QR Standee.
"""

import os
from PyQt5.QtWidgets import (
    QDialog, QVBoxLayout, QHBoxLayout, QLabel, QPushButton, QTabWidget,
    QWidget, QFrame, QApplication, QSizePolicy
)
from PyQt5.QtCore import Qt, QTimer
from PyQt5.QtGui import QPixmap, QColor, QFont, QPainter, QLinearGradient

# Developer Constants
CRYPTO_USDT = "0x71C...dummy_usdt_wallet_address_here...9B2a"
CRYPTO_BTC  = "bc1q...dummy_btc_wallet_address_here...4f9x"
CRYPTO_ETH  = "0x89A...dummy_eth_wallet_address_here...5c1d"
CRYPTO_SOL  = "7xKz...dummy_sol_wallet_address_here...8mNp"
PAYPAL_URL  = "https://paypal.me/rdpshadow"
PAYPAL_EMAIL= "donate@rdpshadow.org"
UPI_ID      = "rdpshadow@upi"
BANK_BENEFICIARY = "RDP Shadow Open Source Project"
BANK_ACCOUNT     = "123456789012"
BANK_IFSC        = "SBIN0001234"

class DonateDialog(QDialog):
    def __init__(self, parent=None):
        super().__init__(parent)
        self.setWindowTitle("Support & Donate - RDP Shadow")
        
        # Responsive 60% screen width
        screen = QApplication.primaryScreen().geometry()
        target_w = max(860, int(screen.width() * 0.60))
        target_h = max(560, int(screen.height() * 0.65))
        self.resize(target_w, target_h)

        self.setStyleSheet("""
            QDialog {
                background-color: #121316;
                color: #ECECED;
            }
            QTabWidget::pane {
                border: 1px solid #2B2D33;
                background-color: #18191D;
                border-radius: 8px;
            }
            QTabBar::tab {
                background-color: #202227;
                color: #8E929B;
                padding: 10px 20px;
                margin-right: 4px;
                border-top-left-radius: 6px;
                border-top-right-radius: 6px;
                font-weight: bold;
                font-size: 13px;
            }
            QTabBar::tab:selected {
                background-color: #18191D;
                color: #64B5F6;
                border-bottom: 2px solid #1A73E8;
            }
        """)
        self.init_ui()

    def init_ui(self):
        layout = QVBoxLayout(self)
        layout.setContentsMargins(28, 22, 28, 20)
        layout.setSpacing(16)

        # Header
        header_layout = QHBoxLayout()
        header_text = QVBoxLayout()
        
        lbl_title = QLabel("❤️ Support Open Source Innovation")
        lbl_title.setStyleSheet("color: #FFFFFF; font-size: 20px; font-weight: bold;")
        header_text.addWidget(lbl_title)

        lbl_subtitle = QLabel("RDP Shadow is 100% free, private, and zero-telemetry. Your donations help sustain development.")
        lbl_subtitle.setStyleSheet("color: #8E929B; font-size: 13px; margin-top: 4px;")
        header_text.addWidget(lbl_subtitle)
        header_layout.addLayout(header_text)
        header_layout.addStretch()

        # Toast notification label
        self.lbl_toast = QLabel("")
        self.lbl_toast.setStyleSheet("color: #00E676; font-size: 13px; font-weight: bold; background: #1C2E20; padding: 6px 14px; border-radius: 6px;")
        self.lbl_toast.setVisible(False)
        header_layout.addWidget(self.lbl_toast)

        layout.addLayout(header_layout)

        # Tab Widget
        self.tabs = QTabWidget()
        self.tabs.addTab(self.create_upi_tab(), "📱 BHIM UPI (India)")
        self.tabs.addTab(self.create_crypto_tab(), "🪙 Cryptocurrency")
        self.tabs.addTab(self.create_paypal_tab(), "💳 PayPal")
        self.tabs.addTab(self.create_other_tab(), "☕ Coffee & Sponsors")
        layout.addWidget(self.tabs, 1)

        # Footer
        footer_layout = QHBoxLayout()
        footer_layout.addStretch()
        btn_close = QPushButton("Close")
        btn_close.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #ECECED;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 10px 28px;
                font-weight: bold;
            }
            QPushButton:hover { background-color: #2B2D33; }
        """)
        btn_close.clicked.connect(self.accept)
        footer_layout.addWidget(btn_close)
        layout.addLayout(footer_layout)

    def show_toast(self, message: str):
        self.lbl_toast.setText(message)
        self.lbl_toast.setVisible(True)
        QTimer.singleShot(2500, self.lbl_toast.hide)

    def copy_to_clipboard(self, text: str, label: str):
        clipboard = QApplication.clipboard()
        clipboard.setText(text)
        self.show_toast(f"✓ {label} copied to clipboard!")

    def create_static_box(self, text: str) -> QLabel:
        lbl = QLabel(text)
        lbl.setStyleSheet("""
            QLabel {
                background-color: #101114;
                color: #FFFFFF;
                border: 1px solid #373C46;
                border-radius: 6px;
                padding: 8px 12px;
                font-family: monospace;
                font-size: 13px;
            }
        """)
        lbl.setTextInteractionFlags(Qt.TextSelectableByMouse)
        return lbl

    def create_copy_btn(self, text: str, label: str) -> QPushButton:
        btn = QPushButton(f"📋 Copy {label}")
        btn.setStyleSheet("""
            QPushButton {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: none;
                border-radius: 6px;
                padding: 8px 16px;
                font-weight: bold;
            }
            QPushButton:hover { background-color: #1557B0; }
        """)
        btn.clicked.connect(lambda: self.copy_to_clipboard(text, label))
        return btn

    def create_upi_tab(self) -> QWidget:
        widget = QWidget()
        layout = QHBoxLayout(widget)
        layout.setContentsMargins(24, 20, 24, 20)
        layout.setSpacing(32)

        # Left Info
        left = QVBoxLayout()
        left.setSpacing(12)

        h1 = QLabel("Scan & Pay with Any UPI App")
        h1.setStyleSheet("color: #FFFFFF; font-size: 16px; font-weight: bold;")
        left.addWidget(h1)

        sub = QLabel("Instant Zero-Fee transfer via Google Pay, PhonePe, Paytm, BHIM, or any banking UPI app.")
        sub.setStyleSheet("color: #8E929B; font-size: 13px;")
        sub.setWordWrap(True)
        left.addWidget(sub)

        left.addWidget(QLabel("UPI VPA ADDRESS:"))
        upi_row = QHBoxLayout()
        upi_box = self.create_static_box(UPI_ID)
        upi_row.addWidget(upi_box, 1)
        upi_btn = self.create_copy_btn(UPI_ID, "UPI ID")
        upi_row.addWidget(upi_btn)
        left.addLayout(upi_row)

        left.addStretch()

        # Security note
        note = QLabel("🔒 Transactions are direct peer-to-peer and verifiable in real-time.")
        note.setStyleSheet("color: #64B5F6; font-size: 12px;")
        left.addWidget(note)

        layout.addLayout(left, 1)

        # Right UPI Standee Card
        standee = QFrame()
        standee.setFixedSize(260, 340)
        standee.setStyleSheet("""
            QFrame {
                background-color: #FFFFFF;
                border-radius: 12px;
                border: 2px solid #E0E0E0;
            }
        """)
        s_layout = QVBoxLayout(standee)
        s_layout.setContentsMargins(12, 10, 12, 12)
        s_layout.setSpacing(6)

        # Tricolor header bar
        tricolor = QLabel()
        tricolor.setFixedHeight(4)
        tricolor.setStyleSheet("background: qlineargradient(x1:0, y1:0, x2:1, y2:0, stop:0 #FF9933, stop:0.5 #FFFFFF, stop:1 #138808); border-radius: 2px;")
        s_layout.addWidget(tricolor)

        # BHIM UPI Banner
        banner = QLabel("BHIM ▶ UPI")
        banner.setStyleSheet("color: #0A2540; font-size: 16px; font-weight: 900; letter-spacing: 1px;")
        banner.setAlignment(Qt.AlignCenter)
        s_layout.addWidget(banner)

        # QR Code Image
        lbl_qr = QLabel()
        lbl_qr.setAlignment(Qt.AlignCenter)
        qr_path = os.path.join(os.path.dirname(__file__), "resources", "upi_qr_dummy.png")
        if os.path.exists(qr_path):
            pix = QPixmap(qr_path).scaled(190, 190, Qt.KeepAspectRatio, Qt.SmoothTransformation)
            lbl_qr.setPixmap(pix)
        else:
            lbl_qr.setText("[ QR Code Image ]")
            lbl_qr.setStyleSheet("color: #000; font-weight: bold;")
        s_layout.addWidget(lbl_qr)

        # Footer badge
        footer_badge = QLabel("Accepted via GPay • PhonePe • Paytm")
        footer_badge.setStyleSheet("color: #555555; font-size: 10px; font-weight: bold;")
        footer_badge.setAlignment(Qt.AlignCenter)
        s_layout.addWidget(footer_badge)

        layout.addWidget(standee)
        return widget

    def create_crypto_tab(self) -> QWidget:
        widget = QWidget()
        layout = QVBoxLayout(widget)
        layout.setContentsMargins(24, 20, 24, 20)
        layout.setSpacing(14)

        title = QLabel("Cryptocurrency Donations (Decentralized & Direct)")
        title.setStyleSheet("color: #FFFFFF; font-size: 16px; font-weight: bold;")
        layout.addWidget(title)

        currencies = [
            ("USDT (Tether - TRC20 / ERC20)", CRYPTO_USDT),
            ("Bitcoin (BTC - SegWit / Taproot)", CRYPTO_BTC),
            ("Ethereum (ETH / ERC20)", CRYPTO_ETH),
            ("Solana (SOL / SPL)", CRYPTO_SOL)
        ]

        for name, addr in currencies:
            layout.addWidget(QLabel(name))
            row = QHBoxLayout()
            box = self.create_static_box(addr)
            row.addWidget(box, 1)
            btn = self.create_copy_btn(addr, name.split()[0])
            row.addWidget(btn)
            layout.addLayout(row)

        layout.addStretch()
        return widget

    def create_paypal_tab(self) -> QWidget:
        widget = QWidget()
        layout = QVBoxLayout(widget)
        layout.setContentsMargins(24, 20, 24, 20)
        layout.setSpacing(16)

        title = QLabel("PayPal Direct & PayPal.Me")
        title.setStyleSheet("color: #FFFFFF; font-size: 16px; font-weight: bold;")
        layout.addWidget(title)

        layout.addWidget(QLabel("PAYPAL.ME LINK:"))
        row1 = QHBoxLayout()
        box1 = self.create_static_box(PAYPAL_URL)
        row1.addWidget(box1, 1)
        btn1 = self.create_copy_btn(PAYPAL_URL, "PayPal Link")
        row1.addWidget(btn1)
        layout.addLayout(row1)

        layout.addWidget(QLabel("PAYPAL EMAIL ADDRESS:"))
        row2 = QHBoxLayout()
        box2 = self.create_static_box(PAYPAL_EMAIL)
        row2.addWidget(box2, 1)
        btn2 = self.create_copy_btn(PAYPAL_EMAIL, "Email")
        row2.addWidget(btn2)
        layout.addLayout(row2)

        layout.addStretch()
        return widget

    def create_other_tab(self) -> QWidget:
        widget = QWidget()
        layout = QVBoxLayout(widget)
        layout.setContentsMargins(24, 20, 24, 20)
        layout.setSpacing(14)

        title = QLabel("Sponsors & Direct Bank Wire")
        title.setStyleSheet("color: #FFFFFF; font-size: 16px; font-weight: bold;")
        layout.addWidget(title)

        layout.addWidget(QLabel("BUY ME A COFFEE:"))
        r1 = QHBoxLayout()
        r1.addWidget(self.create_static_box("https://buymeacoffee.com/rdpshadow"), 1)
        r1.addWidget(self.create_copy_btn("https://buymeacoffee.com/rdpshadow", "Coffee Link"))
        layout.addLayout(r1)

        layout.addWidget(QLabel("DIRECT BANK WIRE DETAILS:"))
        bank_details = f"Beneficiary: {BANK_BENEFICIARY} | Account: {BANK_ACCOUNT} | IFSC: {BANK_IFSC}"
        r2 = QHBoxLayout()
        r2.addWidget(self.create_static_box(bank_details), 1)
        r2.addWidget(self.create_copy_btn(bank_details, "Bank Details"))
        layout.addLayout(r2)

        layout.addStretch()
        return widget
