#!/usr/bin/env python3
"""
RDP Shadow - Chrome-Style Tab Strip for Linux
Provides fixed 145px tabs, pinned Home tab (72px), horizontal scrolling with
chevron buttons (< and >), mouse wheel support, and Google Chrome dark theme.
"""

from PyQt5.QtWidgets import (
    QWidget, QHBoxLayout, QPushButton, QLabel, QScrollArea, QFrame
)
from PyQt5.QtCore import Qt, pyqtSignal, QPoint
from PyQt5.QtGui import QColor, QFont, QPainter, QLinearGradient, QPen

HOME_TAB_WIDTH = 72
SESSION_TAB_WIDTH = 145
TAB_HEIGHT = 36

class TabItem:
    def __init__(self, title: str, tag: any = None, is_home: bool = False):
        self.title = title
        self.tag = tag
        self.is_home = is_home

class ChromeTabStrip(QWidget):
    tab_selected = pyqtSignal(int)
    tab_closed = pyqtSignal(int)
    add_tab_clicked = pyqtSignal()

    def __init__(self, parent=None):
        super().__init__(parent)
        self.tabs = [TabItem("🏠 Home", is_home=True)]
        self.selected_index = 0
        self.hover_index = -1
        self.scroll_offset = 0
        self.setFixedHeight(TAB_HEIGHT + 6)
        self.setMouseTracking(True)
        self.init_ui()

    def init_ui(self):
        self.main_layout = QHBoxLayout(self)
        self.main_layout.setContentsMargins(4, 2, 4, 0)
        self.main_layout.setSpacing(4)

        # Left Scroll Arrow
        self.btn_scroll_left = QPushButton("❮")
        self.btn_scroll_left.setFixedSize(24, 28)
        self.btn_scroll_left.setCursor(Qt.PointingHandCursor)
        self.btn_scroll_left.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #8E929B;
                border: 1px solid #32353E;
                border-radius: 4px;
                font-weight: bold;
                font-size: 11px;
            }
            QPushButton:hover {
                background-color: #2B2D33;
                color: #ECECED;
            }
        """)
        self.btn_scroll_left.clicked.connect(self.scroll_left)
        self.main_layout.addWidget(self.btn_scroll_left)

        # Tab Canvas (custom painted)
        self.canvas = TabCanvas(self)
        self.main_layout.addWidget(self.canvas, 1)

        # Right Scroll Arrow
        self.btn_scroll_right = QPushButton("❯")
        self.btn_scroll_right.setFixedSize(24, 28)
        self.btn_scroll_right.setCursor(Qt.PointingHandCursor)
        self.btn_scroll_right.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #8E929B;
                border: 1px solid #32353E;
                border-radius: 4px;
                font-weight: bold;
                font-size: 11px;
            }
            QPushButton:hover {
                background-color: #2B2D33;
                color: #ECECED;
            }
        """)
        self.btn_scroll_right.clicked.connect(self.scroll_right)
        self.main_layout.addWidget(self.btn_scroll_right)

        # Add Tab Button [+]
        self.btn_add = QPushButton("➕")
        self.btn_add.setFixedSize(28, 28)
        self.btn_add.setToolTip("Add / Connect New Session (Select from Saved PCs)")
        self.btn_add.setCursor(Qt.PointingHandCursor)
        self.btn_add.setStyleSheet("""
            QPushButton {
                background-color: #202227;
                color: #64B5F6;
                border: 1px solid #32353E;
                border-radius: 6px;
                font-weight: bold;
                font-size: 13px;
            }
            QPushButton:hover {
                background-color: #1A73E8;
                color: #FFFFFF;
                border: 1px solid #1A73E8;
            }
        """)
        self.btn_add.clicked.connect(self.add_tab_clicked.emit)
        self.main_layout.addWidget(self.btn_add)

        self.update_arrow_states()

    def add_session_tab(self, title: str, tag: any = None) -> int:
        item = TabItem(title, tag, is_home=False)
        self.tabs.append(item)
        new_index = len(self.tabs) - 1
        self.select_tab(new_index)
        self.ensure_tab_visible(new_index)
        return new_index

    def remove_tab(self, index: int):
        if index <= 0 or index >= len(self.tabs):
            return
        self.tabs.pop(index)
        if self.selected_index >= len(self.tabs):
            self.selected_index = len(self.tabs) - 1
        elif self.selected_index == index:
            self.selected_index = max(0, index - 1)
        self.update_arrow_states()
        self.canvas.update()
        self.tab_selected.emit(self.selected_index)

    def select_tab(self, index: int):
        if 0 <= index < len(self.tabs):
            self.selected_index = index
            self.ensure_tab_visible(index)
            self.canvas.update()
            self.tab_selected.emit(index)

    def ensure_tab_visible(self, index: int):
        if index == 0:
            self.scroll_offset = 0
            self.update_arrow_states()
            self.canvas.update()
            return
        
        # Calculate x bounds of the target tab
        tab_x = HOME_TAB_WIDTH + (index - 1) * SESSION_TAB_WIDTH - self.scroll_offset
        avail_w = self.canvas.width() - HOME_TAB_WIDTH

        if tab_x < HOME_TAB_WIDTH:
            self.scroll_offset = max(0, (index - 1) * SESSION_TAB_WIDTH)
        elif (tab_x + SESSION_TAB_WIDTH) > self.canvas.width():
            needed = (index * SESSION_TAB_WIDTH) - avail_w
            self.scroll_offset = max(0, needed)

        self.update_arrow_states()
        self.canvas.update()

    def scroll_left(self):
        self.scroll_offset = max(0, self.scroll_offset - SESSION_TAB_WIDTH)
        self.update_arrow_states()
        self.canvas.update()

    def scroll_right(self):
        max_scroll = self.get_max_scroll()
        self.scroll_offset = min(max_scroll, self.scroll_offset + SESSION_TAB_WIDTH)
        self.update_arrow_states()
        self.canvas.update()

    def get_max_scroll(self) -> int:
        session_count = max(0, len(self.tabs) - 1)
        total_session_width = session_count * SESSION_TAB_WIDTH
        avail_width = max(10, self.canvas.width() - HOME_TAB_WIDTH)
        return max(0, total_session_width - avail_width)

    def update_arrow_states(self):
        max_scroll = self.get_max_scroll()
        has_overflow = max_scroll > 0
        self.btn_scroll_left.setVisible(has_overflow)
        self.btn_scroll_right.setVisible(has_overflow)
        self.btn_scroll_left.setEnabled(self.scroll_offset > 0)
        self.btn_scroll_right.setEnabled(self.scroll_offset < max_scroll)

class TabCanvas(QWidget):
    def __init__(self, strip: ChromeTabStrip):
        super().__init__(strip)
        self.strip = strip
        self.setMouseTracking(True)
        self.hover_tab = -1
        self.hover_close = -1

    def resizeEvent(self, event):
        super().resizeEvent(event)
        self.strip.update_arrow_states()

    def wheelEvent(self, event):
        if event.angleDelta().y() > 0:
            self.strip.scroll_left()
        else:
            self.strip.scroll_right()

    def mouseMoveEvent(self, event):
        pos = event.pos()
        old_tab = self.hover_tab
        old_close = self.hover_close
        self.hover_tab = -1
        self.hover_close = -1

        # Check Home tab
        if 0 <= pos.x() < HOME_TAB_WIDTH and 0 <= pos.y() <= TAB_HEIGHT:
            self.hover_tab = 0
        else:
            # Check Session tabs
            offset = self.strip.scroll_offset
            for i in range(1, len(self.strip.tabs)):
                tx = HOME_TAB_WIDTH + (i - 1) * SESSION_TAB_WIDTH - offset
                if tx <= pos.x() <= tx + SESSION_TAB_WIDTH and 0 <= pos.y() <= TAB_HEIGHT:
                    self.hover_tab = i
                    # Check close button (rightmost 24px)
                    if tx + SESSION_TAB_WIDTH - 24 <= pos.x() <= tx + SESSION_TAB_WIDTH - 6:
                        self.hover_close = i
                    break

        if old_tab != self.hover_tab or old_close != self.hover_close:
            self.update()

    def mousePressEvent(self, event):
        if event.button() == Qt.LeftButton:
            pos = event.pos()
            if self.hover_close > 0:
                self.strip.tab_closed.emit(self.hover_close)
                return
            if self.hover_tab >= 0:
                self.strip.select_tab(self.hover_tab)

    def paintEvent(self, event):
        painter = QPainter(self)
        painter.setRenderHint(QPainter.Antialiasing)

        # Background line
        painter.fillRect(self.rect(), QColor("#18191D"))

        # 1. Paint Session Tabs (with clipping to canvas width)
        painter.save()
        painter.setClipRect(HOME_TAB_WIDTH, 0, self.width() - HOME_TAB_WIDTH, TAB_HEIGHT + 4)
        offset = self.strip.scroll_offset

        for i in range(1, len(self.strip.tabs)):
            tab = self.strip.tabs[i]
            tx = HOME_TAB_WIDTH + (i - 1) * SESSION_TAB_WIDTH - offset
            is_active = (i == self.strip.selected_index)
            is_hover = (i == self.hover_tab)

            self.draw_tab(painter, tx, tab.title, is_active, is_hover, False, i == self.hover_close)

        painter.restore()

        # 2. Paint Pinned Home Tab (Always visible on top of scroll)
        if len(self.strip.tabs) > 0:
            home = self.strip.tabs[0]
            is_active = (self.strip.selected_index == 0)
            is_hover = (self.hover_tab == 0)
            self.draw_home_tab(painter, 0, home.title, is_active, is_hover)

    def draw_home_tab(self, painter: QPainter, x: int, title: str, active: bool, hover: bool):
        w = HOME_TAB_WIDTH
        h = TAB_HEIGHT

        if active:
            grad = QLinearGradient(x, 0, x, h)
            grad.setColorAt(0, QColor("#1A73E8"))
            grad.setColorAt(1, QColor("#1557B0"))
            painter.setBrush(grad)
            painter.setPen(QColor("#4285F4"))
        elif hover:
            painter.setBrush(QColor("#2B2D33"))
            painter.setPen(QColor("#3E414A"))
        else:
            painter.setBrush(QColor("#202227"))
            painter.setPen(QColor("#2F3138"))

        painter.drawRoundedRect(x + 2, 2, w - 4, h - 2, 6, 6)

        painter.setFont(QFont("Ubuntu", 10, QFont.Bold if active else QFont.Normal))
        painter.setPen(QColor("#FFFFFF") if active else QColor("#C2C5CC"))
        painter.drawText(x + 2, 2, w - 4, h - 2, Qt.AlignCenter, title)

    def draw_tab(self, painter: QPainter, x: int, title: str, active: bool, hover: bool, is_home: bool, close_hover: bool):
        w = SESSION_TAB_WIDTH
        h = TAB_HEIGHT

        if active:
            grad = QLinearGradient(x, 0, x, h)
            grad.setColorAt(0, QColor("#1A73E8"))
            grad.setColorAt(1, QColor("#1557B0"))
            painter.setBrush(grad)
            painter.setPen(QColor("#4285F4"))
        elif hover:
            painter.setBrush(QColor("#2B2D33"))
            painter.setPen(QColor("#3E414A"))
        else:
            painter.setBrush(QColor("#202227"))
            painter.setPen(QColor("#2F3138"))

        painter.drawRoundedRect(x + 2, 2, w - 4, h - 2, 6, 6)

        # Tab Title Text
        painter.setFont(QFont("Ubuntu", 9, QFont.Bold if active else QFont.Normal))
        painter.setPen(QColor("#FFFFFF") if active else QColor("#B2B5BC"))
        text_rect = painter.fontMetrics().elidedText(title, Qt.ElideRight, w - 38)
        painter.drawText(x + 10, 2, w - 38, h - 2, Qt.AlignVCenter | Qt.AlignLeft, text_rect)

        # Close Button ✕
        cx = x + w - 24
        cy = 10
        if close_hover:
            painter.setBrush(QColor("#E53935"))
            painter.setPen(Qt.NoPen)
            painter.drawEllipse(cx, cy, 16, 16)
            painter.setPen(QColor("#FFFFFF"))
        else:
            painter.setPen(QColor("#FFFFFF" if active else "#8E929B"))
        
        painter.setFont(QFont("Ubuntu", 8, QFont.Bold))
        painter.drawText(cx, cy, 16, 16, Qt.AlignCenter, "✕")
