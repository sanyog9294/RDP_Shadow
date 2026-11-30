using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RDPShadow.Controls
{
    public class ChromeTabItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Icon { get; set; } = "🖥️";
        public bool IsActive { get; set; }
        public bool CanClose { get; set; } = true;
        public Rectangle Bounds { get; set; }
        public Rectangle CloseButtonBounds { get; set; }
        public object Tag { get; set; }
    }

    public class ChromeTabStrip : UserControl
    {
        public event Action<ChromeTabItem> TabSelected;
        public event Action<ChromeTabItem> TabCloseRequested;
        public event Action NewTabRequested;
        public event Action FullScreenToggleRequested;
        public event Action MinimizeRequested;
        public event Action TabOrderChanged;
        public event Action<ChromeTabItem, Point> TabRightClicked;

        public bool IsFullScreen { get; set; } = false;

        private readonly List<ChromeTabItem> _tabs = new List<ChromeTabItem>();
        private ChromeTabItem _hoveredTab;
        private bool _isHoveringClose;
        private bool _isHoveringNewTab;
        private bool _isHoveringFullScreen;
        private bool _isHoveringMinimize;
        private Rectangle _newTabButtonBounds;
        private Rectangle _fullScreenButtonBounds;
        private Rectangle _minimizeButtonBounds;
        private ToolTip _stripToolTip;
        private string _lastToolTipText;

        // Fixed Width & Horizontal Scroll state
        private const int HomeTabWidth = 76;
        private const int SessionTabWidth = 145;
        private int _scrollOffset = 0;
        private Rectangle _leftArrowBounds = Rectangle.Empty;
        private Rectangle _rightArrowBounds = Rectangle.Empty;
        private Rectangle _viewportBounds = Rectangle.Empty;
        private bool _isHoveringLeftArrow;
        private bool _isHoveringRightArrow;
        private bool _canScrollLeft;
        private bool _canScrollRight;

        // Chrome-style drag-to-reorder tab sequence state
        private ChromeTabItem _potentialDragTab;
        private ChromeTabItem _draggedTab;
        private Point _dragStartPoint;
        private int _dragMouseOffsetInTab;
        private int _dragCurrentX;
        private bool _isDragging;

        // Modern Blue Active Tab Palette
        private static readonly Color ColorStripBg = Color.FromArgb(31, 31, 31);          // #1F1F1F Header Strip
        private static readonly Color ColorActiveTabTop = Color.FromArgb(16, 130, 230);   // #1082E6 Vibrant Active Blue (Top)
        private static readonly Color ColorActiveTabBottom = Color.FromArgb(0, 108, 204); // #006CCC Rich Active Blue (Bottom)
        private static readonly Color ColorActiveBorder = Color.FromArgb(66, 165, 255);   // #42A5FF Crisp Blue Outline
        private static readonly Color ColorHoverTab = Color.FromArgb(48, 52, 58);          // #30343A Subtle Hover for Inactive Tabs
        private static readonly Color ColorTextActive = Color.FromArgb(255, 255, 255);    // #FFFFFF Pure White
        private static readonly Color ColorTextInactive = Color.FromArgb(170, 176, 184);  // #AAB0B8 Light Gray (Crisp & Readable)
        private static readonly Color ColorCloseHover = Color.FromArgb(60, 64, 67);        // #3C4043
        private static readonly Color ColorCloseHoverRed = Color.FromArgb(232, 17, 35);    // #E81123
        private static readonly Color ColorSeparator = Color.FromArgb(55, 58, 62);         // #373A3E

        public IReadOnlyList<ChromeTabItem> Tabs => _tabs.AsReadOnly();
        public ChromeTabItem ActiveTab => _tabs.Find(t => t.IsActive);

        public ChromeTabStrip()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true
            );

            // Slim compact vertical height
            this.Height = 28;
            this.Dock = DockStyle.Top;
            this.BackColor = ColorStripBg;
            this.Font = new Font("Segoe UI", 8F);
            this.Cursor = Cursors.Default;
            _stripToolTip = new ToolTip();
        }

        public ChromeTabItem AddTab(string title, string icon, bool canClose, object tag)
        {
            var tab = new ChromeTabItem
            {
                Title = title,
                Icon = icon,
                CanClose = canClose,
                Tag = tag,
                IsActive = false
            };

            _tabs.Add(tab);
            SelectTab(tab);
            EnsureTabVisible(tab);
            Invalidate();
            return tab;
        }

        public void SelectTab(ChromeTabItem tab)
        {
            if (tab == null || !_tabs.Contains(tab)) return;

            foreach (var t in _tabs)
            {
                t.IsActive = (t == tab);
            }

            EnsureTabVisible(tab);
            Invalidate();
            TabSelected?.Invoke(tab);
        }

        public void SelectTabByTag(object tag)
        {
            var tab = _tabs.Find(t => t.Tag == tag);
            if (tab != null)
            {
                SelectTab(tab);
            }
        }

        public void RemoveTab(ChromeTabItem tab)
        {
            if (tab == null || !_tabs.Contains(tab)) return;

            int index = _tabs.IndexOf(tab);
            bool wasActive = tab.IsActive;

            _tabs.Remove(tab);

            if (wasActive && _tabs.Count > 0)
            {
                int newIndex = Math.Min(index, _tabs.Count - 1);
                SelectTab(_tabs[newIndex]);
            }
            else
            {
                Invalidate();
            }
        }

        public void UpdateTabTitle(object tag, string newTitle)
        {
            var tab = _tabs.Find(t => t.Tag == tag);
            if (tab != null)
            {
                tab.Title = newTitle;
                Invalidate();
            }
        }

        public void EnsureTabVisible(ChromeTabItem tab)
        {
            if (tab == null || _tabs.Count == 0) return;
            int index = _tabs.IndexOf(tab);
            if (index < 0) return;

            // Home tab (index 0) is always visible at the start
            if (index == 0)
            {
                _scrollOffset = 0;
                Invalidate();
                return;
            }

            // Calculate un-scrolled X for session tabs (index >= 1)
            int tabX = 0;
            for (int i = 1; i < index; i++)
            {
                tabX += SessionTabWidth + 1;
            }
            int tabW = SessionTabWidth;

            int rightActionWidth = IsFullScreen ? 54 : 32;
            int arrowW = 20;
            int vpW = Math.Max(20, this.Width - (HomeTabWidth + 4) - rightActionWidth - (arrowW * 2) - 16);

            if (tabX < _scrollOffset)
            {
                _scrollOffset = tabX;
                Invalidate();
            }
            else if (tabX + tabW > _scrollOffset + vpW)
            {
                _scrollOffset = Math.Max(0, (tabX + tabW) - vpW);
                Invalidate();
            }
        }

        public void ScrollLeft(int amount = SessionTabWidth)
        {
            if (_canScrollLeft)
            {
                _scrollOffset = Math.Max(0, _scrollOffset - amount);
                Invalidate();
            }
        }

        public void ScrollRight(int amount = SessionTabWidth)
        {
            if (_canScrollRight)
            {
                _scrollOffset += amount;
                Invalidate();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (e.Delta > 0)
            {
                ScrollLeft(SessionTabWidth);
            }
            else
            {
                ScrollRight(SessionTabWidth);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Fill header strip background
            using (SolidBrush bgBrush = new SolidBrush(ColorStripBg))
            {
                g.FillRectangle(bgBrush, this.ClientRectangle);
            }

            int tabHeight = 24;
            int tabY = this.Height - tabHeight; // tabs touch bottom of strip to merge into toolbar below

            // 1. Right Action Buttons: Full Screen [⛶] and Minimize [-]
            int fsSize = 20;
            int fsX = this.Width - fsSize - 8;
            int fsY = tabY + 2;
            _fullScreenButtonBounds = new Rectangle(fsX, fsY, fsSize, fsSize);

            if (_isHoveringFullScreen)
            {
                using (SolidBrush hoverBrush = new SolidBrush(ColorCloseHover))
                {
                    g.FillEllipse(hoverBrush, _fullScreenButtonBounds);
                }
            }

            int boxSize = 11;
            int bx = _fullScreenButtonBounds.X + (_fullScreenButtonBounds.Width - boxSize) / 2;
            int by = _fullScreenButtonBounds.Y + (_fullScreenButtonBounds.Height - boxSize) / 2;
            Rectangle boxRect = new Rectangle(bx, by, boxSize, boxSize);
            Color boxCol = _isHoveringFullScreen ? ColorTextActive : ColorTextInactive;

            using (Pen boxPen = new Pen(boxCol, 1.3f))
            {
                if (IsFullScreen)
                {
                    // Restore icon: two overlapping small squares
                    g.DrawRectangle(boxPen, bx + 2, by, boxSize - 2, boxSize - 2);
                    using (SolidBrush bgBrush = new SolidBrush(ColorStripBg))
                    {
                        g.FillRectangle(bgBrush, bx, by + 2, boxSize - 2, boxSize - 2);
                    }
                    g.DrawRectangle(boxPen, bx, by + 2, boxSize - 2, boxSize - 2);
                }
                else
                {
                    g.DrawRectangle(boxPen, boxRect);
                }
            }

            if (IsFullScreen)
            {
                int minX = fsX - fsSize - 4;
                _minimizeButtonBounds = new Rectangle(minX, fsY, fsSize, fsSize);

                if (_isHoveringMinimize)
                {
                    using (SolidBrush hoverBrush = new SolidBrush(ColorCloseHover))
                    {
                        g.FillEllipse(hoverBrush, _minimizeButtonBounds);
                    }
                }

                int lineWidth = 10;
                int lx = _minimizeButtonBounds.X + (_minimizeButtonBounds.Width - lineWidth) / 2;
                int ly = _minimizeButtonBounds.Y + 13;
                Color minCol = _isHoveringMinimize ? ColorTextActive : ColorTextInactive;

                using (Pen minPen = new Pen(minCol, 1.6f))
                {
                    g.DrawLine(minPen, lx, ly, lx + lineWidth, ly);
                }
            }
            else
            {
                _minimizeButtonBounds = Rectangle.Empty;
            }

            if (_tabs.Count == 0) return;

            // 2. Measure Tabs and Scroll Requirements
            int rightActionWidth = IsFullScreen ? (fsSize * 2 + 16) : (fsSize + 12);
            var homeTab = _tabs[0];
            homeTab.Bounds = new Rectangle(4, tabY, HomeTabWidth, tabHeight);
            homeTab.CloseButtonBounds = Rectangle.Empty;

            int sessionTabCount = Math.Max(0, _tabs.Count - 1);
            int totalSessionWidth = (sessionTabCount * (SessionTabWidth + 1)) + 26; // tabs + [+] button

            int areaStartX = homeTab.Bounds.Right + 3;
            int maxAvailableForSessions = Math.Max(20, this.Width - rightActionWidth - areaStartX - 4);
            bool isOverflow = totalSessionWidth > maxAvailableForSessions;

            int arrowW = 18;
            int viewportX;
            int viewportWidth;

            if (isOverflow)
            {
                _leftArrowBounds = new Rectangle(areaStartX, tabY + 2, arrowW, tabHeight - 4);
                int rightArrowX = this.Width - rightActionWidth - arrowW - 4;
                _rightArrowBounds = new Rectangle(rightArrowX, tabY + 2, arrowW, tabHeight - 4);

                viewportX = _leftArrowBounds.Right + 3;
                viewportWidth = Math.Max(10, _rightArrowBounds.Left - 3 - viewportX);

                int maxScroll = Math.Max(0, totalSessionWidth - viewportWidth);
                _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, maxScroll));

                _canScrollLeft = (_scrollOffset > 0);
                _canScrollRight = (_scrollOffset < maxScroll);
            }
            else
            {
                _leftArrowBounds = Rectangle.Empty;
                _rightArrowBounds = Rectangle.Empty;
                _canScrollLeft = false;
                _canScrollRight = false;
                _scrollOffset = 0;

                viewportX = areaStartX;
                viewportWidth = maxAvailableForSessions;
            }

            _viewportBounds = new Rectangle(viewportX, 0, viewportWidth, this.Height);

            // 4. Draw Session Tabs and [+] New Tab Button inside clipped Viewport
            Region oldClip = g.Clip;
            g.SetClip(_viewportBounds);

            int curX = viewportX - _scrollOffset;

            // Pass A: Draw inactive session tabs
            for (int i = 1; i < _tabs.Count; i++)
            {
                var tab = _tabs[i];
                tab.Bounds = new Rectangle(curX, tabY, SessionTabWidth, tabHeight);
                tab.CloseButtonBounds = tab.CanClose
                    ? new Rectangle(tab.Bounds.Right - 18, tab.Bounds.Y + 5, 14, 14)
                    : Rectangle.Empty;

                if (!tab.IsActive)
                {
                    if (!_isDragging || tab != _draggedTab)
                    {
                        if (tab.Bounds.Right >= viewportX && tab.Bounds.Left <= _viewportBounds.Right)
                        {
                            DrawTab(g, tab, isHovered: (tab == _hoveredTab));
                        }

                        // Separator between inactive tabs
                        if (i < _tabs.Count - 1 && !_tabs[i + 1].IsActive)
                        {
                            using (Pen sepPen = new Pen(ColorSeparator, 1f))
                            {
                                g.DrawLine(sepPen, tab.Bounds.Right + 1, tab.Bounds.Y + 6, tab.Bounds.Right + 1, tab.Bounds.Bottom - 6);
                            }
                        }
                    }
                }
                curX += SessionTabWidth + 1;
            }

            // Pass B: Draw active session tab on top so its blue edges render smoothly
            var active = ActiveTab;
            if (active != null && active != homeTab)
            {
                if (_isDragging && active == _draggedTab && _tabs.Count > 1)
                {
                    int minX = homeTab.Bounds.Right + 1;
                    int maxX = Math.Max(minX, curX - SessionTabWidth);
                    int draggedX = Math.Max(minX, Math.Min(maxX, _dragCurrentX - _dragMouseOffsetInTab));
                    Rectangle draggedRect = new Rectangle(draggedX, tabY, SessionTabWidth, tabHeight);
                    DrawTab(g, active, isHovered: false, overrideBounds: draggedRect);
                }
                else
                {
                    if (active.Bounds.Right >= viewportX && active.Bounds.Left <= _viewportBounds.Right)
                    {
                        DrawTab(g, active, isHovered: false);
                    }
                }
            }

            // Pass C: Draw [+] New Tab Button right after the last session tab
            int plusX = curX + 3;
            int plusY = tabY + 2;
            int plusSize = 20;
            _newTabButtonBounds = new Rectangle(plusX, plusY, plusSize, plusSize);

            if (_newTabButtonBounds.Right >= viewportX && _newTabButtonBounds.Left <= _viewportBounds.Right)
            {
                if (_isHoveringNewTab)
                {
                    using (SolidBrush hoverBrush = new SolidBrush(ColorCloseHover))
                    {
                        g.FillEllipse(hoverBrush, _newTabButtonBounds);
                    }
                }

                using (Font plusFont = new Font("Segoe UI", 9.5F, FontStyle.Regular))
                using (SolidBrush plusBrush = new SolidBrush(_isHoveringNewTab ? ColorTextActive : ColorTextInactive))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("+", plusFont, plusBrush, _newTabButtonBounds, sf);
                }
            }

            g.Clip = oldClip;

            // 5. Draw Home Tab (always pinned on the left for instant 1-click access)
            DrawTab(g, homeTab, isHovered: (homeTab == _hoveredTab));

            // 6. Draw Left and Right Scroll Arrow Buttons (if overflow)
            if (isOverflow)
            {
                DrawArrowButton(g, _leftArrowBounds, isLeft: true, isEnabled: _canScrollLeft, isHovered: _isHoveringLeftArrow);
                DrawArrowButton(g, _rightArrowBounds, isLeft: false, isEnabled: _canScrollRight, isHovered: _isHoveringRightArrow);
            }
        }

        private void DrawArrowButton(Graphics g, Rectangle bounds, bool isLeft, bool isEnabled, bool isHovered)
        {
            if (bounds.IsEmpty) return;

            // Solid background to shield against any adjacent lines
            using (SolidBrush bgBrush = new SolidBrush(isEnabled && isHovered ? ColorCloseHover : ColorStripBg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            Color arrowCol = isEnabled
                ? (isHovered ? ColorTextActive : ColorTextInactive)
                : Color.FromArgb(70, 75, 82);

            using (Pen arrowPen = new Pen(arrowCol, 1.8f))
            {
                arrowPen.StartCap = LineCap.Round;
                arrowPen.EndCap = LineCap.Round;

                int midX = bounds.X + bounds.Width / 2;
                int midY = bounds.Y + bounds.Height / 2;

                if (isLeft)
                {
                    // Draw '<' chevron
                    g.DrawLine(arrowPen, midX + 2, midY - 5, midX - 3, midY);
                    g.DrawLine(arrowPen, midX - 3, midY, midX + 2, midY + 5);
                }
                else
                {
                    // Draw '>' chevron
                    g.DrawLine(arrowPen, midX - 2, midY - 5, midX + 3, midY);
                    g.DrawLine(arrowPen, midX + 3, midY, midX - 2, midY + 5);
                }
            }
        }

        private void DrawTab(Graphics g, ChromeTabItem tab, bool isHovered, Rectangle? overrideBounds = null)
        {
            Rectangle rect = overrideBounds ?? tab.Bounds;
            int radius = 4;

            // Build Chrome-style smooth rounded tab path
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
                path.AddLine(rect.X + radius, rect.Y, rect.Right - radius, rect.Y);
                path.AddArc(rect.Right - (radius * 2), rect.Y, radius * 2, radius * 2, 270, 90);
                path.AddLine(rect.Right, rect.Y + radius, rect.Right, rect.Bottom);
                path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
                path.AddLine(rect.X, rect.Bottom, rect.X, rect.Y + radius);
                path.CloseFigure();

                if (tab.IsActive)
                {
                    // Active Tab: Beautiful vertical gradient in Windows / Remote Desktop Blue
                    using (LinearGradientBrush activeBrush = new LinearGradientBrush(
                        new Rectangle(rect.X, rect.Y, Math.Max(1, rect.Width), Math.Max(1, rect.Height)),
                        ColorActiveTabTop,
                        ColorActiveTabBottom,
                        LinearGradientMode.Vertical))
                    {
                        g.FillPath(activeBrush, path);
                    }

                    Color borderCol = (_isDragging && tab == _draggedTab)
                        ? Color.FromArgb(130, 205, 255)
                        : ColorActiveBorder;
                    float penWidth = (_isDragging && tab == _draggedTab) ? 1.5f : 1.0f;

                    using (Pen borderPen = new Pen(borderCol, penWidth))
                    {
                        g.DrawPath(borderPen, path);
                    }
                }
                else
                {
                    Color fillCol = isHovered ? ColorHoverTab : ColorStripBg;
                    using (SolidBrush brush = new SolidBrush(fillCol))
                    {
                        g.FillPath(brush, path);
                    }

                    if (isHovered)
                    {
                        using (Pen hoverPen = new Pen(Color.FromArgb(70, 75, 85), 1f))
                        {
                            g.DrawPath(hoverPen, path);
                        }
                    }
                }
            }

            // Draw Icon
            int iconSize = 14;
            int iconX = rect.X + 8;
            int iconY = rect.Y + (rect.Height - iconSize) / 2 - 1; // -1px optical alignment with Segoe UI text center
            Rectangle iconBounds = new Rectangle(iconX, iconY, iconSize, iconSize);

            Color iconCol = tab.IsActive ? ColorTextActive : ColorTextInactive;

            if (tab.Icon == "🏠" || tab.Title == "Home" || tab.Icon == "home")
            {
                ComputerIconHelper.DrawHomeIcon(g, iconBounds, iconCol);
            }
            else if (tab.Icon == "🖥️" || string.IsNullOrEmpty(tab.Icon))
            {
                ComputerIconHelper.DrawComputerIcon(g, iconBounds, iconCol);
            }
            else
            {
                // General emoji / glyph fallback with vertical center alignment
                using (Font iconFont = new Font("Segoe UI Emoji", 8F))
                using (SolidBrush iconBrush = new SolidBrush(iconCol))
                {
                    Rectangle emojiRect = new Rectangle(iconX, rect.Y - 1, iconSize + 2, rect.Height);
                    StringFormat iconSf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(tab.Icon, iconFont, iconBrush, emojiRect, iconSf);
                }
            }

            // Calculate text and close button areas
            Rectangle cRect = overrideBounds.HasValue
                ? new Rectangle(rect.Right - 18, rect.Y + 5, 14, 14)
                : tab.CloseButtonBounds;

            int textX = iconX + iconSize + 5;
            int textMaxRight = tab.CanClose ? (cRect.X - 2) : (rect.Right - 4);
            int textWidth = Math.Max(6, textMaxRight - textX);
            Rectangle textRect = new Rectangle(textX, rect.Y, textWidth, rect.Height);

            // Draw Title Text (Bold pure white for active tab, regular crisp gray for inactive)
            Color textCol = tab.IsActive ? ColorTextActive : ColorTextInactive;
            using (Font font = new Font("Segoe UI", 8.25F, tab.IsActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(textCol))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };
                g.DrawString(tab.Title ?? "Session", font, textBrush, textRect, sf);
            }

            // Draw Close [✕] Button (only if closable and tab left edge is not scrolled out of view)
            if (tab.CanClose && (overrideBounds.HasValue || tab.Bounds.Left >= _viewportBounds.Left - 15))
            {
                bool isCloseHover = (tab == _hoveredTab && _isHoveringClose);

                if (isCloseHover)
                {
                    using (SolidBrush cbBrush = new SolidBrush(ColorCloseHoverRed))
                    {
                        g.FillEllipse(cbBrush, cRect);
                    }
                }
                else if (tab.IsActive)
                {
                    using (SolidBrush cbBrush = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
                    {
                        g.FillEllipse(cbBrush, cRect);
                    }
                }

                Color xColor = isCloseHover ? Color.White : (tab.IsActive ? ColorTextActive : ColorTextInactive);
                using (Font xFont = new Font("Segoe UI", 6.5F, FontStyle.Bold))
                using (SolidBrush xBrush = new SolidBrush(xColor))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("✕", xFont, xBrush, cRect, sf);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // 1. Handle Tab Dragging & Real-Time Sequence Reordering (Chrome-style)
            if (e.Button == MouseButtons.Left && _potentialDragTab != null)
            {
                if (!_isDragging)
                {
                    if (Math.Abs(e.X - _dragStartPoint.X) > 4)
                    {
                        _isDragging = true;
                        _draggedTab = _potentialDragTab;
                        this.Capture = true;
                        this.Cursor = Cursors.Hand;
                    }
                }

                if (_isDragging && _draggedTab != null)
                {
                    _dragCurrentX = e.X;

                    int currentIndex = _tabs.IndexOf(_draggedTab);
                    if (currentIndex > 0)
                    {
                        int draggedX = _dragCurrentX - _dragMouseOffsetInTab;
                        int draggedCenter = draggedX + _draggedTab.Bounds.Width / 2;

                        while (currentIndex < _tabs.Count - 1)
                        {
                            var nextTab = _tabs[currentIndex + 1];
                            int nextMid = nextTab.Bounds.X + nextTab.Bounds.Width / 2;
                            if (draggedCenter > nextMid)
                            {
                                _tabs.RemoveAt(currentIndex);
                                _tabs.Insert(currentIndex + 1, _draggedTab);
                                currentIndex++;
                                TabOrderChanged?.Invoke();
                            }
                            else
                            {
                                break;
                            }
                        }

                        // Index 0 is Home: strictly protected at position 0!
                        while (currentIndex > 1)
                        {
                            var prevTab = _tabs[currentIndex - 1];
                            int prevMid = prevTab.Bounds.X + prevTab.Bounds.Width / 2;
                            if (draggedCenter < prevMid)
                            {
                                _tabs.RemoveAt(currentIndex);
                                _tabs.Insert(currentIndex - 1, _draggedTab);
                                currentIndex--;
                                TabOrderChanged?.Invoke();
                            }
                            else
                            {
                                break;
                            }
                        }
                    }

                    Invalidate();
                    return;
                }
            }

            // 2. Standard Hover handling when not dragging
            ChromeTabItem oldHover = _hoveredTab;
            bool oldCloseHover = _isHoveringClose;
            bool oldNewTabHover = _isHoveringNewTab;
            bool oldFsHover = _isHoveringFullScreen;
            bool oldMinHover = _isHoveringMinimize;
            bool oldLeftHover = _isHoveringLeftArrow;
            bool oldRightHover = _isHoveringRightArrow;

            _hoveredTab = null;
            _isHoveringClose = false;
            _isHoveringNewTab = _newTabButtonBounds.Contains(e.Location);
            _isHoveringFullScreen = _fullScreenButtonBounds.Contains(e.Location);
            _isHoveringMinimize = IsFullScreen && _minimizeButtonBounds.Contains(e.Location);
            _isHoveringLeftArrow = !_leftArrowBounds.IsEmpty && _leftArrowBounds.Contains(e.Location);
            _isHoveringRightArrow = !_rightArrowBounds.IsEmpty && _rightArrowBounds.Contains(e.Location);

            string neededToolTip = null;
            if (_isHoveringFullScreen)
            {
                neededToolTip = IsFullScreen ? "Exit Full Screen (Shift+Esc)" : "Full Screen (Shift+Esc)";
            }
            else if (_isHoveringMinimize)
            {
                neededToolTip = "Minimize to Taskbar";
            }
            else if (_isHoveringNewTab)
            {
                neededToolTip = "New Tab (Connect Saved PC)";
            }
            else if (_isHoveringLeftArrow)
            {
                neededToolTip = "Scroll tabs left";
            }
            else if (_isHoveringRightArrow)
            {
                neededToolTip = "Scroll tabs right";
            }

            if (neededToolTip != _lastToolTipText)
            {
                _lastToolTipText = neededToolTip;
                if (!string.IsNullOrEmpty(neededToolTip))
                {
                    _stripToolTip?.Show(neededToolTip, this, e.X, e.Y + 22, 2500);
                }
                else
                {
                    _stripToolTip?.Hide(this);
                }
            }

            // Check Home tab (always on the left)
            if (_tabs.Count > 0 && _tabs[0].Bounds.Contains(e.Location))
            {
                _hoveredTab = _tabs[0];
            }
            // Check session tabs inside viewport
            else if (_viewportBounds.Contains(e.Location))
            {
                for (int i = 1; i < _tabs.Count; i++)
                {
                    var tab = _tabs[i];
                    if (tab.Bounds.Contains(e.Location))
                    {
                        _hoveredTab = tab;
                        if (tab.CanClose && (tab.Bounds.Left >= _viewportBounds.Left - 15) && tab.CloseButtonBounds.Contains(e.Location))
                        {
                            _isHoveringClose = true;
                        }
                        break;
                    }
                }
            }

            if (_hoveredTab != oldHover || _isHoveringClose != oldCloseHover ||
                _isHoveringNewTab != oldNewTabHover || _isHoveringFullScreen != oldFsHover ||
                _isHoveringMinimize != oldMinHover || _isHoveringLeftArrow != oldLeftHover ||
                _isHoveringRightArrow != oldRightHover)
            {
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            if (!_isDragging)
            {
                _hoveredTab = null;
                _isHoveringClose = false;
                _isHoveringNewTab = false;
                _isHoveringFullScreen = false;
                _isHoveringMinimize = false;
                _isHoveringLeftArrow = false;
                _isHoveringRightArrow = false;
                _lastToolTipText = null;
                _stripToolTip?.Hide(this);
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            // Check Left Arrow Scroll Button
            if (e.Button == MouseButtons.Left && !_leftArrowBounds.IsEmpty && _leftArrowBounds.Contains(e.Location))
            {
                ScrollLeft();
                return;
            }

            // Check Right Arrow Scroll Button
            if (e.Button == MouseButtons.Left && !_rightArrowBounds.IsEmpty && _rightArrowBounds.Contains(e.Location))
            {
                ScrollRight();
                return;
            }

            // Check Minimize Button Click (in Full Screen mode)
            if (e.Button == MouseButtons.Left && IsFullScreen && _minimizeButtonBounds.Contains(e.Location))
            {
                MinimizeRequested?.Invoke();
                return;
            }

            // Check Full Screen Button Click
            if (e.Button == MouseButtons.Left && _fullScreenButtonBounds.Contains(e.Location))
            {
                FullScreenToggleRequested?.Invoke();
                return;
            }

            // Check [+] New Tab Click
            if (e.Button == MouseButtons.Left && _newTabButtonBounds.Contains(e.Location))
            {
                NewTabRequested?.Invoke();
                return;
            }

            // Check Home Tab Click (always at index 0)
            if (_tabs.Count > 0 && _tabs[0].Bounds.Contains(e.Location))
            {
                if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
                {
                    SelectTab(_tabs[0]);
                    if (e.Button == MouseButtons.Right)
                    {
                        TabRightClicked?.Invoke(_tabs[0], this.PointToScreen(e.Location));
                    }
                    return;
                }
            }

            // Check Session Tabs Click (inside viewport)
            if (_viewportBounds.Contains(e.Location))
            {
                for (int i = 1; i < _tabs.Count; i++)
                {
                    var tab = _tabs[i];
                    if (tab.Bounds.Contains(e.Location))
                    {
                        // Left click on [✕] close button
                        if (e.Button == MouseButtons.Left && tab.CanClose && (tab.Bounds.Left >= _viewportBounds.Left - 15) && tab.CloseButtonBounds.Contains(e.Location))
                        {
                            TabCloseRequested?.Invoke(tab);
                            return;
                        }

                        // Middle click on tab closes it
                        if (e.Button == MouseButtons.Middle && tab.CanClose)
                        {
                            TabCloseRequested?.Invoke(tab);
                            return;
                        }

                        // Right click on tab selects it and triggers context menu
                        if (e.Button == MouseButtons.Right)
                        {
                            SelectTab(tab);
                            TabRightClicked?.Invoke(tab, this.PointToScreen(e.Location));
                            return;
                        }

                        // Left click on tab selects it and prepares for drag reordering
                        if (e.Button == MouseButtons.Left)
                        {
                            SelectTab(tab);

                            if (tab.CanClose)
                            {
                                _potentialDragTab = tab;
                                _dragStartPoint = e.Location;
                                _dragMouseOffsetInTab = e.X - tab.Bounds.X;
                                _isDragging = false;
                                this.Capture = true;
                            }
                            return;
                        }
                    }
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            this.Capture = false;
            this.Cursor = Cursors.Default;

            if (_isDragging)
            {
                _isDragging = false;
                _draggedTab = null;
                _potentialDragTab = null;
                Invalidate();
                TabOrderChanged?.Invoke();
            }
            else
            {
                _potentialDragTab = null;
            }
        }
    }
}
