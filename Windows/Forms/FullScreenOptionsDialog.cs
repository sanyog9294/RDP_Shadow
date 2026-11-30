using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RDPShadow.Controls;

namespace RDPShadow.Forms
{
    public enum FullScreenDisplayMode
    {
        WithTabsHideTaskbar,
        WithTabsShowTaskbar,
        HideTabs
    }

    public class FullScreenOptionsDialog : Form
    {
        public FullScreenDisplayMode SelectedMode { get; private set; } = FullScreenDisplayMode.WithTabsHideTaskbar;
        public bool ShowTabs => SelectedMode != FullScreenDisplayMode.HideTabs;
        public bool KeepTaskbar => SelectedMode == FullScreenDisplayMode.WithTabsShowTaskbar;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel cardTabs;
        private Panel cardTabsWithTaskbar;
        private Panel cardNoTabs;
        private Label lblHint;
        private RoundedButton btnCancel;

        public FullScreenOptionsDialog()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );
            this.DoubleBuffered = true;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Full Screen Options";
            this.ClientSize = new Size(480, 395);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(28, 30, 34);
            this.Font = new Font("Segoe UI", 9F);
            this.ForeColor = Color.White;
            this.ShowInTaskbar = false;
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // Header Panel
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(20, 22, 25),
                Padding = new Padding(20, 10, 20, 10)
            };

            lblTitle = new Label
            {
                Text = "⛶ Full Screen Mode",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 10),
                AutoSize = true
            };

            lblSubtitle = new Label
            {
                Text = "Choose how you want to display RDP Shadow on your screen:",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 166, 174),
                Location = new Point(20, 35),
                AutoSize = true
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // Card 1: Full Screen with Tabs (Hide Taskbar)
            cardTabs = CreateModeCard(
                y: 72,
                icon: "🖥️",
                title: "Full Screen with Tabs (Hide Taskbar)",
                desc: "Keep tabs visible at top. Covers entire display including host taskbar for focused multi-tab remote work.",
                onClick: () =>
                {
                    SelectedMode = FullScreenDisplayMode.WithTabsHideTaskbar;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            );

            // Card 2: Full Screen with Tabs (Keep Host Taskbar)
            cardTabsWithTaskbar = CreateModeCard(
                y: 148,
                icon: "🪟",
                title: "Full Screen with Tabs (Keep Host Taskbar)",
                desc: "Keep tabs visible at top, while your host Windows taskbar remains visible at the bottom for easy multi-tasking.",
                onClick: () =>
                {
                    SelectedMode = FullScreenDisplayMode.WithTabsShowTaskbar;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            );

            // Card 3: Full Screen (Hide Tabs & Taskbar)
            cardNoTabs = CreateModeCard(
                y: 224,
                icon: "🗖",
                title: "Full Screen (Hide Tabs & Taskbar)",
                desc: "Hide both the tab bar and taskbar for a 100% immersive, edge-to-edge remote desktop screen.",
                onClick: () =>
                {
                    SelectedMode = FullScreenDisplayMode.HideTabs;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            );

            // Hint label
            lblHint = new Label
            {
                Text = "Shortcut: Press SHIFT + ESC at any time to exit full screen and restore normal window.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 170, 180),
                Location = new Point(20, 306),
                AutoSize = true
            };

            // Cancel button
            btnCancel = new RoundedButton
            {
                Text = "Cancel",
                Size = new Size(78, 28),
                Location = new Point(382, 344),
                BackColor = Color.FromArgb(50, 54, 60),
                ForeColor = Color.White,
                BorderRadius = 4,
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.Add(btnCancel);
            this.Controls.Add(lblHint);
            this.Controls.Add(cardNoTabs);
            this.Controls.Add(cardTabsWithTaskbar);
            this.Controls.Add(cardTabs);
            this.Controls.Add(pnlHeader);

            this.CancelButton = btnCancel;
            this.ResumeLayout(false);
        }

        private Panel CreateModeCard(int y, string icon, string title, string desc, Action onClick)
        {
            var card = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(440, 70),
                BackColor = Color.FromArgb(36, 38, 44),
                Cursor = Cursors.Hand
            };

            bool isHovered = false;

            card.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                Color borderCol = isHovered ? Color.FromArgb(0, 120, 215) : Color.FromArgb(55, 58, 64);
                float penWidth = isHovered ? 1.5f : 1f;

                using (Pen pen = new Pen(borderCol, penWidth))
                {
                    g.DrawRectangle(pen, rect);
                }
            };

            Action enterAction = () =>
            {
                isHovered = true;
                card.BackColor = Color.FromArgb(44, 48, 56);
                card.Invalidate();
            };

            Action leaveAction = () =>
            {
                isHovered = false;
                card.BackColor = Color.FromArgb(36, 38, 44);
                card.Invalidate();
            };

            card.MouseEnter += (s, e) => enterAction();
            card.MouseLeave += (s, e) => leaveAction();
            card.Click += (s, e) => onClick();

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 14F),
                Location = new Point(10, 15),
                Size = new Size(34, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblIcon.Click += (s, e) => onClick();
            lblIcon.MouseEnter += (s, e) => enterAction();
            lblIcon.MouseLeave += (s, e) => leaveAction();

            var lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(48, 10),
                AutoSize = true,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };
            lblT.Click += (s, e) => onClick();
            lblT.MouseEnter += (s, e) => enterAction();
            lblT.MouseLeave += (s, e) => leaveAction();

            var lblD = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(160, 166, 174),
                Location = new Point(48, 30),
                Size = new Size(380, 34),
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };
            lblD.Click += (s, e) => onClick();
            lblD.MouseEnter += (s, e) => enterAction();
            lblD.MouseLeave += (s, e) => leaveAction();

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblT);
            card.Controls.Add(lblD);

            return card;
        }
    }
}
