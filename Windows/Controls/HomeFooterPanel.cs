using System;
using System.Drawing;
using System.Windows.Forms;

namespace RDPShadow.Controls
{
    public class HomeFooterPanel : UserControl
    {
        private Panel panelTabBar;
        private RoundedButton btnTabAbout;
        private RoundedButton btnTabHelp;
        private RoundedButton btnTabContact;
        private RoundedButton btnDonate;

        private Panel panelContentCard;
        private Label lblContentTitle;
        private Label lblContentLine1;
        private Label lblContentLine2;
        private Label lblContentLine3;
        private Label lblContentLine4;
        private Label lblContentLine5;

        private string _activeTab = "About";

        private static readonly Color ColorActiveBg = Color.FromArgb(46, 47, 50);
        private static readonly Color ColorInactiveBg = Color.FromArgb(24, 25, 28);
        private static readonly Color ColorActiveText = Color.FromArgb(241, 243, 244);
        private static readonly Color ColorInactiveText = Color.FromArgb(154, 160, 166);
        private static readonly Color ColorCardBg = Color.FromArgb(32, 33, 36);
        private static readonly Color ColorBorder = Color.FromArgb(46, 47, 50);

        public HomeFooterPanel()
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
            SelectTab("About");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(24, 25, 28);
            this.Dock = DockStyle.Bottom;
            this.Height = 168;
            this.Font = new Font("Segoe UI", 9F);

            // Tab Bar
            panelTabBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.FromArgb(24, 25, 28),
                Padding = new Padding(12, 4, 12, 0)
            };

            btnTabAbout = CreateTabButton("ℹ️  About", 12);
            btnTabAbout.Click += (s, e) => SelectTab("About");

            btnTabHelp = CreateTabButton("❓  Help", 112);
            btnTabHelp.Click += (s, e) => SelectTab("Help");

            btnTabContact = CreateTabButton("📞  Contact", 212);
            btnTabContact.Click += (s, e) => SelectTab("Contact");

            btnDonate = new RoundedButton
            {
                Text = "💛  Donate",
                Size = new Size(100, 26),
                Location = new Point(panelTabBar.ClientSize.Width - 100 - 14, 3),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(245, 166, 35),
                ForeColor = Color.FromArgb(20, 20, 20),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDonate.MouseEnter += (s, e) => btnDonate.BackColor = Color.FromArgb(255, 185, 55);
            btnDonate.MouseLeave += (s, e) => btnDonate.BackColor = Color.FromArgb(245, 166, 35);
            btnDonate.Click += (s, e) =>
            {
                using (var dlg = new Forms.DonateDialog())
                {
                    dlg.ShowDialog(this.FindForm());
                }
            };

            panelTabBar.Controls.Add(btnTabAbout);
            panelTabBar.Controls.Add(btnTabHelp);
            panelTabBar.Controls.Add(btnTabContact);
            panelTabBar.Controls.Add(btnDonate);

            // Card Container
            panelContentCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorCardBg,
                Margin = new Padding(12, 0, 12, 8),
                Padding = new Padding(16, 8, 16, 8)
            };
            panelContentCard.Paint += PanelContentCard_Paint;

            lblContentTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(138, 180, 248),
                Location = new Point(14, 8),
                Text = "About RDP Shadow"
            };

            lblContentLine1 = new Label
            {
                AutoSize = false,
                Size = new Size(900, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(220, 224, 230),
                Location = new Point(14, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblContentLine2 = new Label
            {
                AutoSize = false,
                Size = new Size(900, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(180, 184, 190),
                Location = new Point(14, 50),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblContentLine3 = new Label
            {
                AutoSize = false,
                Size = new Size(900, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(180, 184, 190),
                Location = new Point(14, 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblContentLine4 = new Label
            {
                AutoSize = false,
                Size = new Size(900, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(154, 160, 166),
                Location = new Point(14, 90),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblContentLine5 = new Label
            {
                AutoSize = false,
                Size = new Size(900, 18),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(154, 160, 166),
                Location = new Point(14, 110),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            panelContentCard.Controls.Add(lblContentTitle);
            panelContentCard.Controls.Add(lblContentLine1);
            panelContentCard.Controls.Add(lblContentLine2);
            panelContentCard.Controls.Add(lblContentLine3);
            panelContentCard.Controls.Add(lblContentLine4);
            panelContentCard.Controls.Add(lblContentLine5);

            // Container Wrapper with margin
            Panel cardWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28),
                Padding = new Padding(12, 2, 12, 8)
            };
            cardWrapper.Controls.Add(panelContentCard);

            this.Controls.Add(cardWrapper);
            this.Controls.Add(panelTabBar);
            this.ResumeLayout(false);
        }

        private RoundedButton CreateTabButton(string text, int x)
        {
            var btn = new RoundedButton
            {
                Text = text,
                Size = new Size(92, 26),
                Location = new Point(x, 3),
                BackColor = ColorInactiveBg,
                ForeColor = ColorInactiveText,
                BorderRadius = 8,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            return btn;
        }

        private void PanelContentCard_Paint(object sender, PaintEventArgs e)
        {
            using (Pen borderPen = new Pen(ColorBorder, 1f))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, panelContentCard.Width - 1, panelContentCard.Height - 1);
            }
        }

        public void SelectTab(string tabName)
        {
            _activeTab = tabName;

            // Update button styles
            UpdateButtonState(btnTabAbout, tabName == "About");
            UpdateButtonState(btnTabHelp, tabName == "Help");
            UpdateButtonState(btnTabContact, tabName == "Contact");

            // Update content
            switch (tabName)
            {
                case "Help":
                    lblContentTitle.Text = "Help & Quick Usage Guide";
                    lblContentLine1.Text = "• Launch Remote PC: Double-click any saved device in the table above, or select it and hit [Enter].";
                    lblContentLine2.Text = "• Connect All Devices: Click [⚡ Connect All] on the top bar to open all saved computers simultaneously in tabs.";
                    lblContentLine3.Text = "• Saved Devices Modal: Click [+] next to the tabs to open the modal search dialog and select any remote computer.";
                    lblContentLine4.Text = "• Manage Profiles: Right-click any row to Edit, Duplicate, or Delete. Active sessions prompt confirmation on close.";
                    lblContentLine5.Text = "• Tab Switching: Click any tab to switch instantly between active full-screen remote desktop sessions and Home.";
                    break;

                case "Contact":
                    lblContentTitle.Text = "Support & Contact Information";
                    lblContentLine1.Text = "• Technical Support: IT Operations & Systems Administration Division";
                    lblContentLine2.Text = "• Helpdesk Contact: support.it@rdpshadow.internal | Ext: 4421 / IT Support Desk";
                    lblContentLine3.Text = "• Network Operations: NOC Infrastructure & Remote Monitoring Team";
                    lblContentLine4.Text = "• Security & Auditing: Cyber Security & Certificate Authority Infrastructure Team";
                    lblContentLine5.Text = "• Note: Custom department details, contact numbers, and links can be updated anytime.";
                    break;

                case "About":
                default:
                    lblContentTitle.Text = "About RDP Shadow & Security Architecture";
                    lblContentLine1.Text = "• Application: RDP Shadow v2.0 - Chrome & Remmina Style Tabbed Remote Desktop Client.";
                    lblContentLine2.Text = "• Core Protocol: Native Microsoft ActiveX RDP Engine with zero-lag low bandwidth streaming.";
                    lblContentLine3.Text = "• Credential Protection: Passwords encrypted with Windows DPAPI per-user hardware keys (%APPDATA%\\RDPShadow).";
                    lblContentLine4.Text = "• Digital Signature Verification: Remote host X.509 certificates and RSA/ECDSA signatures are verified via Windows CryptoAPI against on-board Trusted Root CAs (Microsoft, DigiCert, Sectigo, GlobalSign).";
                    lblContentLine5.Text = "• Certificate Trust Policy: RDP Authentication Level 2 enforced - recognized CA signatures connect seamlessly; untrusted/self-signed certs require user confirmation to prevent MITM attacks.";
                    break;
            }
        }

        private void UpdateButtonState(RoundedButton btn, bool isActive)
        {
            if (isActive)
            {
                btn.BackColor = ColorActiveBg;
                btn.ForeColor = ColorActiveText;
            }
            else
            {
                btn.BackColor = ColorInactiveBg;
                btn.ForeColor = ColorInactiveText;
            }
        }
    }
}
