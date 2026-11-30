using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using RDPShadow.Controls;

namespace RDPShadow.Forms
{
    public class DonateDialog : Form
    {
        // =========================================================================
        // DUMMY DONATION CONFIGURATION - Replace with your real details anytime!
        // =========================================================================
        public static string CryptoUsdtAddress = "TXxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"; // TRC-20
        public static string CryptoBtcAddress = "bc1qxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";  // Bitcoin
        public static string CryptoEthAddress = "0xXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX"; // ERC-20
        public static string CryptoSolAddress = "So1xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";  // Solana

        public static string PayPalUrl = "https://paypal.me/yourusername";
        public static string PayPalEmail = "donate@rdpshadow.internal";

        public static string UpiId = "rdpshadow@upi";

        public static string BuyMeACoffeeUrl = "https://buymeacoffee.com/rdpshadow";
        public static string GitHubSponsorsUrl = "https://github.com/sponsors/rdpshadow";

        public static string BankBeneficiary = "RDP Shadow Developer";
        public static string BankAccountNumber = "123456789012";
        public static string BankIfscCode = "DUMMY000123";
        public static string BankName = "State Bank / International Bank";
        // =========================================================================

        // Realistic scannable Dummy UPI QR Code (base64 embedded PNG, 100% self-contained offline)
        private static readonly string DummyUpiQrBase64 =
            "iVBORw0KGgoAAAANSUhEUgAAASwAAAEsAQMAAABDsxw2AAAABlBMVEX///8AAABVwtN+AAAACXBIWXMAAA7EAAAOxAGVKw4bAAACKElEQVRoge2aPZLCMAyFxVCkzBFylBwtORpH8REoKTKrtX4DOxREYbunymN/pLA00pMM0We2sFlfTvfBFjQ+rn210uSHDVgVu8n+hftiustCrPM/5DviAmB1rF/1dtHLp2ET7DYpJl4wvwA7jy1y+Zt7If0C7EsYzY3oqrHdc0h3ibsD2Dkscgi3kbc4tbB/l2qAHcLYzEJ6u7wu/BBYFdttZn6QXX4/sWh/Y8COYOoFy8xtFKwXPimFEu2yc9VSCKyIyZ3Lmkwem2yzH65zL4WatBuwItYzMw2aKEQMW9NBZIVPSqF9AVgZ4xDDFtuZmZ+KYwNWxXId8nidm/bOouhUcgCrY7J+UFpWQN5ziAoMYCVsUXFmXmCOaA8bVWkQATuBeeHLno5sRxWdJ21gNUxs8NEEGyZ+8RziX2jAitjyPKVMd3AM1v4WSmAVTKzHtum3uYV+80HxSsCKmAV5j22pd/uw3SdsxhOwKpYVMJOJDTCZLXtv9iVgRexGwbNPKaP70LZaX5EasDI2sfUaooo3FxjkLTNFNw2silG8ZcSd+052ecDOYPGOHPJ4jXZv0Vj38SawEpaW9S5PtQ3RsG/AiphtxhhNQpqdzxfPHM4DO47JaQoMu3xL2u6F50IJ7Dg2xd8h2q7fbD6srvDBGrCzWOi3aPckVwP7Hmb6TXpnMRtNxJsRsCLmOWRRgRGDCD3N1w1gZYzNHPO55eBtyOuzPrD/wj6zX8LhRJZ2TAlSAAAAAElFTkSuQmCC";

        private static Image _upiQrImage = null;

        private Panel pnlHeader;
        private Panel pnlTabBar;
        private Panel pnlContent;
        private Panel pnlFooter;

        private RoundedButton btnTabCrypto;
        private RoundedButton btnTabPayPal;
        private RoundedButton btnTabUpi;
        private RoundedButton btnTabOther;

        private Panel pnlCrypto;
        private Panel pnlPayPal;
        private Panel pnlUpi;
        private Panel pnlOther;

        private Label lblFeedback;
        private Timer _feedbackTimer;

        // Crypto state
        private string _selectedCrypto = "USDT";
        private RoundedButton btnCoinUsdt;
        private RoundedButton btnCoinBtc;
        private RoundedButton btnCoinEth;
        private RoundedButton btnCoinSol;
        private Label lblCryptoAddressVal;
        private Label lblCryptoNetwork;

        public DonateDialog()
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
            SelectTab("Crypto");
            SelectCrypto("USDT");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Support & Donate - RDP Shadow";

            // Sizing: Set ~60% of screen width UPFRONT before any child controls are measured
            int screenW = Screen.PrimaryScreen?.WorkingArea.Width ?? 1920;
            int targetWidth = (int)(screenW * 0.60);
            targetWidth = Math.Max(950, Math.Min(1180, targetWidth));
            int targetHeight = 560;

            this.ClientSize = new Size(targetWidth, targetHeight);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(24, 25, 28);
            this.Font = new Font("Segoe UI", 9F);
            this.ForeColor = Color.White;
            this.ShowInTaskbar = false;
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // 1. Top Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.FromArgb(18, 19, 22),
                Padding = new Padding(24, 12, 24, 12)
            };

            var lblIcon = new Label
            {
                Text = "💛",
                Font = new Font("Segoe UI Emoji", 15F),
                Location = new Point(20, 12),
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Support RDP Shadow Development",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 185, 40),
                Location = new Point(56, 12),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblSubtitle = new Label
            {
                Text = "RDP Shadow is 100% free & open source. Your contributions power future releases, security audits, and continuous maintenance!",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(170, 175, 185),
                Location = new Point(24, 42),
                AutoSize = true,
                UseMnemonic = false
            };

            pnlHeader.Controls.Add(lblIcon);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // 2. Navigation Tab Bar (Wide, styled tabs)
            pnlTabBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.FromArgb(28, 30, 34),
                Padding = new Padding(20, 6, 20, 6)
            };

            btnTabCrypto = CreateNavTabButton("🪙  Crypto", 20, 140);
            btnTabCrypto.Click += (s, e) => SelectTab("Crypto");

            btnTabPayPal = CreateNavTabButton("💳  PayPal", 168, 140);
            btnTabPayPal.Click += (s, e) => SelectTab("PayPal");

            btnTabUpi = CreateNavTabButton("📱  UPI & QR (India)", 316, 170);
            btnTabUpi.Click += (s, e) => SelectTab("UPI");

            btnTabOther = CreateNavTabButton("☕  Coffee & Sponsors", 494, 185);
            btnTabOther.Click += (s, e) => SelectTab("Other");

            pnlTabBar.Controls.Add(btnTabCrypto);
            pnlTabBar.Controls.Add(btnTabPayPal);
            pnlTabBar.Controls.Add(btnTabUpi);
            pnlTabBar.Controls.Add(btnTabOther);

            // 3. Bottom Footer
            pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.FromArgb(18, 19, 22),
                Padding = new Padding(24, 10, 24, 10)
            };

            lblFeedback = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 199, 89),
                Location = new Point(24, 15),
                AutoSize = true,
                UseMnemonic = false
            };

            var btnClose = new RoundedButton
            {
                Text = "Close",
                Size = new Size(90, 30),
                Location = new Point(pnlFooter.ClientSize.Width - 104, 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(50, 54, 60),
                ForeColor = Color.White,
                BorderRadius = 6,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();

            _feedbackTimer = new Timer { Interval = 3000 };
            _feedbackTimer.Tick += (s, e) =>
            {
                lblFeedback.Text = "";
                _feedbackTimer.Stop();
            };

            pnlFooter.Controls.Add(lblFeedback);
            pnlFooter.Controls.Add(btnClose);

            // 4. Central Content Container
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28),
                Padding = new Padding(20, 12, 20, 12)
            };

            InitializeCryptoTab();
            InitializePayPalTab();
            InitializeUpiTab();
            InitializeOtherTab();

            pnlContent.Controls.Add(pnlCrypto);
            pnlContent.Controls.Add(pnlPayPal);
            pnlContent.Controls.Add(pnlUpi);
            pnlContent.Controls.Add(pnlOther);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlTabBar);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlFooter);

            this.CancelButton = btnClose;
            this.ResumeLayout(false);
        }

        #region Helper: Static Display Box (No input, strictly static text + border)

        private Panel CreateStaticDisplayBox(string text, int x, int y, int width, int height, out Label outLabel, Font font = null)
        {
            var box = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(Math.Max(10, width), height),
                BackColor = Color.FromArgb(16, 17, 20),
                Padding = new Padding(12, 0, 12, 0)
            };
            box.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(55, 60, 70), 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, box.Width - 1, box.Height - 1);
                }
            };

            outLabel = new Label
            {
                Text = text,
                Font = font ?? new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(240, 243, 246),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            box.Controls.Add(outLabel);
            return box;
        }

        #endregion

        #region Tab Construction

        private RoundedButton CreateNavTabButton(string text, int x, int width)
        {
            var btn = new RoundedButton
            {
                Text = text,
                Size = new Size(width, 34),
                Location = new Point(x, 6),
                BackColor = Color.FromArgb(36, 38, 44),
                ForeColor = Color.FromArgb(170, 175, 185),
                BorderRadius = 6,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            return btn;
        }

        public void SelectTab(string tabName)
        {
            UpdateTabStyle(btnTabCrypto, tabName == "Crypto");
            UpdateTabStyle(btnTabPayPal, tabName == "PayPal");
            UpdateTabStyle(btnTabUpi, tabName == "UPI");
            UpdateTabStyle(btnTabOther, tabName == "Other");

            pnlCrypto.Visible = (tabName == "Crypto");
            pnlPayPal.Visible = (tabName == "PayPal");
            pnlUpi.Visible = (tabName == "UPI");
            pnlOther.Visible = (tabName == "Other");
        }

        private void UpdateTabStyle(RoundedButton btn, bool active)
        {
            if (active)
            {
                btn.BackColor = Color.FromArgb(26, 115, 232);
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.FromArgb(36, 38, 44);
                btn.ForeColor = Color.FromArgb(170, 175, 185);
            }
        }

        private void ShowFeedback(string msg)
        {
            lblFeedback.Text = msg;
            _feedbackTimer.Stop();
            _feedbackTimer.Start();
        }

        private static Image GetUpiQrImage()
        {
            if (_upiQrImage != null) return _upiQrImage;
            try
            {
                string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "upi_qr.png");
                if (File.Exists(localPath))
                {
                    _upiQrImage = Image.FromFile(localPath);
                    return _upiQrImage;
                }

                byte[] bytes = Convert.FromBase64String(DummyUpiQrBase64);
                using (var ms = new MemoryStream(bytes))
                {
                    _upiQrImage = new Bitmap(ms);
                }
            }
            catch
            {
                _upiQrImage = null;
            }
            return _upiQrImage;
        }

        #endregion

        #region Tab 1: Crypto

        private void InitializeCryptoTab()
        {
            pnlCrypto = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28)
            };

            var lblHelp = new Label
            {
                Text = "Select your preferred cryptocurrency below to view the official deposit wallet address:",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(200, 205, 215),
                Location = new Point(4, 4),
                AutoSize = true,
                UseMnemonic = false
            };

            // Coin selector buttons - wide format
            btnCoinUsdt = CreateCoinButton("💵 USDT (TRC-20)", 4, 160);
            btnCoinUsdt.Click += (s, e) => SelectCrypto("USDT");

            btnCoinBtc = CreateCoinButton("₿ Bitcoin (BTC)", 172, 160);
            btnCoinBtc.Click += (s, e) => SelectCrypto("BTC");

            btnCoinEth = CreateCoinButton("Ξ Ethereum (ETH)", 340, 160);
            btnCoinEth.Click += (s, e) => SelectCrypto("ETH");

            btnCoinSol = CreateCoinButton("◎ Solana (SOL)", 508, 160);
            btnCoinSol.Click += (s, e) => SelectCrypto("SOL");

            // Card Panel for Address - full width responsive
            var pnlAddressCard = new Panel
            {
                Location = new Point(4, 76),
                Size = new Size(pnlCrypto.ClientSize.Width - 8, 240),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(32, 34, 40),
                Padding = new Padding(18)
            };
            pnlAddressCard.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 54, 62), 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnlAddressCard.Width - 1, pnlAddressCard.Height - 1);
                }
            };

            lblCryptoNetwork = new Label
            {
                Text = "Network: TRC-20 (Tron)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(138, 180, 248),
                Location = new Point(16, 16),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblAddrHeader = new Label
            {
                Text = "Deposit Wallet Address (Static - Click button to copy):",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(160, 166, 174),
                Location = new Point(16, 44),
                AutoSize = true,
                UseMnemonic = false
            };

            int copyBtnW = 195;
            int boxW = pnlAddressCard.ClientSize.Width - 32 - copyBtnW - 12;

            var boxAddress = CreateStaticDisplayBox(
                CryptoUsdtAddress,
                16, 68,
                boxW, 34,
                out lblCryptoAddressVal,
                new Font("Consolas", 10.5F)
            );
            boxAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var btnCopyAddress = new RoundedButton
            {
                Text = "📋 Copy Wallet Address",
                Size = new Size(copyBtnW, 34),
                Location = new Point(pnlAddressCard.ClientSize.Width - 16 - copyBtnW, 68),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopyAddress.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText(lblCryptoAddressVal.Text);
                    ShowFeedback($"✓ Copied {_selectedCrypto} wallet address to clipboard!");
                }
                catch { }
            };

            var lblNote1 = new Label
            {
                Text = "• Important: Send only through the specified blockchain network. Cross-chain transfers without bridge may cause loss.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 165, 175),
                Location = new Point(16, 122),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblNote2 = new Label
            {
                Text = "• Network Speeds: USDT (TRC-20: ~1-2 mins) • BTC (2 Confirmations) • ETH (ERC-20 Mainnet) • SOL (Sub-second finality)",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(140, 145, 155),
                Location = new Point(16, 148),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblCustomizationTip = new Label
            {
                Text = "• You can update these wallet addresses anytime inside 'Forms\\DonateDialog.cs'.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(120, 126, 136),
                Location = new Point(16, 178),
                AutoSize = true,
                UseMnemonic = false
            };

            pnlAddressCard.Controls.Add(lblCryptoNetwork);
            pnlAddressCard.Controls.Add(lblAddrHeader);
            pnlAddressCard.Controls.Add(boxAddress);
            pnlAddressCard.Controls.Add(btnCopyAddress);
            pnlAddressCard.Controls.Add(lblNote1);
            pnlAddressCard.Controls.Add(lblNote2);
            pnlAddressCard.Controls.Add(lblCustomizationTip);

            pnlCrypto.Controls.Add(lblHelp);
            pnlCrypto.Controls.Add(btnCoinUsdt);
            pnlCrypto.Controls.Add(btnCoinBtc);
            pnlCrypto.Controls.Add(btnCoinEth);
            pnlCrypto.Controls.Add(btnCoinSol);
            pnlCrypto.Controls.Add(pnlAddressCard);
        }

        private RoundedButton CreateCoinButton(string text, int x, int width)
        {
            return new RoundedButton
            {
                Text = text,
                Size = new Size(width, 34),
                Location = new Point(x, 32),
                BackColor = Color.FromArgb(36, 38, 44),
                ForeColor = Color.FromArgb(180, 185, 195),
                BorderRadius = 6,
                Font = new Font("Segoe UI Emoji", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        public void SelectCrypto(string coin)
        {
            _selectedCrypto = coin;
            UpdateCoinButtonStyle(btnCoinUsdt, coin == "USDT");
            UpdateCoinButtonStyle(btnCoinBtc, coin == "BTC");
            UpdateCoinButtonStyle(btnCoinEth, coin == "ETH");
            UpdateCoinButtonStyle(btnCoinSol, coin == "SOL");

            if (lblCryptoAddressVal == null) return;

            switch (coin)
            {
                case "USDT":
                    lblCryptoNetwork.Text = "Network: TRC-20 (Tron Network)";
                    lblCryptoAddressVal.Text = CryptoUsdtAddress;
                    break;
                case "BTC":
                    lblCryptoNetwork.Text = "Network: Bitcoin Mainnet";
                    lblCryptoAddressVal.Text = CryptoBtcAddress;
                    break;
                case "ETH":
                    lblCryptoNetwork.Text = "Network: Ethereum (ERC-20)";
                    lblCryptoAddressVal.Text = CryptoEthAddress;
                    break;
                case "SOL":
                    lblCryptoNetwork.Text = "Network: Solana Mainnet";
                    lblCryptoAddressVal.Text = CryptoSolAddress;
                    break;
            }
        }

        private void UpdateCoinButtonStyle(RoundedButton btn, bool selected)
        {
            if (btn == null) return;
            btn.BackColor = selected ? Color.FromArgb(245, 158, 11) : Color.FromArgb(36, 38, 44);
            btn.ForeColor = selected ? Color.FromArgb(20, 20, 20) : Color.FromArgb(180, 185, 195);
        }

        #endregion

        #region Tab 2: PayPal

        private void InitializePayPalTab()
        {
            pnlPayPal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28),
                Visible = false
            };

            var card = new Panel
            {
                Location = new Point(4, 10),
                Size = new Size(pnlPayPal.ClientSize.Width - 8, 310),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(32, 34, 40),
                Padding = new Padding(20)
            };
            card.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 54, 62), 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            var lblPpIcon = new Label
            {
                Text = "💳",
                Font = new Font("Segoe UI Emoji", 13F),
                Location = new Point(16, 14),
                Size = new Size(26, 26),
                BackColor = Color.Transparent
            };

            var lblPpTitle = new Label
            {
                Text = "Donate via PayPal / International Cards",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 156, 222),
                Location = new Point(46, 16),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblPpDesc = new Label
            {
                Text = "Send any contribution securely using your PayPal balance or International Credit / Debit Cards:",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(170, 175, 185),
                Location = new Point(16, 46),
                AutoSize = true,
                UseMnemonic = false
            };

            // Row 1: PayPal Link Box (Static Label Box + Action Buttons)
            var lblLinkHeader = new Label
            {
                Text = "PayPal.Me Direct Link (International & Domestic):",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(16, 80),
                AutoSize = true,
                UseMnemonic = false
            };

            int openBtnW = 115;
            int copyBtnW = 65;
            int totalLinkBtnsW = openBtnW + 8 + copyBtnW; // 188
            int linkBoxW = card.ClientSize.Width - 32 - totalLinkBtnsW - 12;

            Label lblPpLinkVal;
            var boxPpLink = CreateStaticDisplayBox(
                PayPalUrl,
                16, 104,
                linkBoxW, 32,
                out lblPpLinkVal,
                new Font("Segoe UI", 9.5F)
            );
            boxPpLink.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var btnOpenPp = new RoundedButton
            {
                Text = "🌐 Open PayPal",
                Size = new Size(openBtnW, 32),
                Location = new Point(card.ClientSize.Width - 16 - totalLinkBtnsW, 104),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(0, 112, 186),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOpenPp.Click += (s, e) => OpenUrl(PayPalUrl);

            var btnCopyPp = new RoundedButton
            {
                Text = "📋 Copy",
                Size = new Size(copyBtnW, 32),
                Location = new Point(card.ClientSize.Width - 16 - copyBtnW, 104),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(50, 54, 60),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopyPp.Click += (s, e) =>
            {
                Clipboard.SetText(PayPalUrl);
                ShowFeedback("✓ Copied PayPal link to clipboard!");
            };

            // Row 2: PayPal Email Box (Static Label Box + Copy Button)
            var lblEmailHeader = new Label
            {
                Text = "PayPal Registered Email ID:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(16, 150),
                AutoSize = true,
                UseMnemonic = false
            };

            int emailBtnW = 125;
            int emailBoxW = card.ClientSize.Width - 32 - emailBtnW - 12;

            Label lblPpEmailVal;
            var boxPpEmail = CreateStaticDisplayBox(
                PayPalEmail,
                16, 174,
                emailBoxW, 32,
                out lblPpEmailVal,
                new Font("Segoe UI", 9.5F)
            );
            boxPpEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var btnCopyEmail = new RoundedButton
            {
                Text = "📋 Copy Email",
                Size = new Size(emailBtnW, 32),
                Location = new Point(card.ClientSize.Width - 16 - emailBtnW, 174),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(50, 54, 60),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopyEmail.Click += (s, e) =>
            {
                Clipboard.SetText(PayPalEmail);
                ShowFeedback("✓ Copied PayPal email to clipboard!");
            };

            var lblPpNote = new Label
            {
                Text = "• Fast, global, and highly reliable. Supports Visa, Mastercard, American Express, Discover, and PayPal Wallet balances.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(140, 145, 155),
                Location = new Point(16, 234),
                AutoSize = true,
                UseMnemonic = false
            };

            card.Controls.Add(lblPpIcon);
            card.Controls.Add(lblPpTitle);
            card.Controls.Add(lblPpDesc);
            card.Controls.Add(lblLinkHeader);
            card.Controls.Add(boxPpLink);
            card.Controls.Add(btnOpenPp);
            card.Controls.Add(btnCopyPp);
            card.Controls.Add(lblEmailHeader);
            card.Controls.Add(boxPpEmail);
            card.Controls.Add(btnCopyEmail);
            card.Controls.Add(lblPpNote);

            pnlPayPal.Controls.Add(card);
        }

        #endregion

        #region Tab 3: UPI & QR Code (India)

        private void InitializeUpiTab()
        {
            pnlUpi = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28),
                Visible = false
            };

            var card = new Panel
            {
                Location = new Point(4, 10),
                Size = new Size(pnlUpi.ClientSize.Width - 8, 340),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(32, 34, 40),
                Padding = new Padding(20)
            };
            card.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 54, 62), 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            // Dedicated Right Side QR Standee Card (Fixed 250px width, anchored Top-Right)
            int qrCardW = 250;
            int qrCardH = 300;
            var pnlQr = new Panel
            {
                Location = new Point(card.ClientSize.Width - 20 - qrCardW, 20),
                Size = new Size(qrCardW, qrCardH),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White
            };

            pnlQr.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, pnlQr.Width - 1, pnlQr.Height - 1);
                using (SolidBrush bg = new SolidBrush(Color.White))
                {
                    g.FillRectangle(bg, rect);
                }
                using (Pen borderPen = new Pen(Color.FromArgb(205, 210, 220), 1.5f))
                {
                    g.DrawRectangle(borderPen, rect);
                }

                // Indian Tricolor top accent
                using (SolidBrush sOrange = new SolidBrush(Color.FromArgb(255, 153, 51)))
                using (SolidBrush sWhite = new SolidBrush(Color.FromArgb(240, 240, 240)))
                using (SolidBrush sGreen = new SolidBrush(Color.FromArgb(19, 136, 8)))
                {
                    int sw = pnlQr.Width / 3;
                    g.FillRectangle(sOrange, 0, 0, sw, 4);
                    g.FillRectangle(sWhite, sw, 0, sw, 4);
                    g.FillRectangle(sGreen, sw * 2, 0, pnlQr.Width - (sw * 2), 4);
                }

                // Top BHIM UPI Banner
                Rectangle topBanner = new Rectangle(0, 4, pnlQr.Width, 34);
                using (SolidBrush bannerBg = new SolidBrush(Color.FromArgb(246, 248, 252)))
                {
                    g.FillRectangle(bannerBg, topBanner);
                }
                using (Font fHead = new Font("Segoe UI", 11F, FontStyle.Bold))
                using (SolidBrush bNavy = new SolidBrush(Color.FromArgb(26, 35, 126)))
                using (SolidBrush bOrange = new SolidBrush(Color.FromArgb(230, 81, 0)))
                {
                    g.DrawString("BHIM", fHead, bNavy, new PointF(18, 10));
                    g.DrawString("▶", new Font("Segoe UI", 8F, FontStyle.Bold), bOrange, new PointF(66, 12));
                    g.DrawString("UPI", fHead, bOrange, new PointF(82, 10));
                }
                using (Pen linePen = new Pen(Color.FromArgb(220, 226, 235), 1f))
                {
                    g.DrawLine(linePen, 0, 38, pnlQr.Width, 38);
                }

                // Crisp, Real Dummy UPI QR Code Image
                Image qr = GetUpiQrImage();
                if (qr != null)
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    int qrSize = 175;
                    int qrX = (pnlQr.Width - qrSize) / 2;
                    int qrY = 48;
                    g.DrawImage(qr, new Rectangle(qrX, qrY, qrSize, qrSize));

                    // Center stylish UPI badge
                    int badgeW = 44, badgeH = 24;
                    Rectangle badgeRect = new Rectangle(qrX + (qrSize - badgeW) / 2, qrY + (qrSize - badgeH) / 2, badgeW, badgeH);
                    using (SolidBrush whiteB = new SolidBrush(Color.White))
                    using (Pen badgeBorder = new Pen(Color.FromArgb(230, 81, 0), 1.5f))
                    {
                        g.FillRectangle(whiteB, badgeRect);
                        g.DrawRectangle(badgeBorder, badgeRect);
                    }
                    using (Font fBadge = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                    using (SolidBrush bNavy = new SolidBrush(Color.FromArgb(26, 35, 126)))
                    {
                        StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("UPI", fBadge, bNavy, badgeRect, sf);
                    }
                }

                // Bottom Footer: "Scan & Pay with Any UPI App"
                using (SolidBrush footBg = new SolidBrush(Color.FromArgb(244, 246, 250)))
                {
                    g.FillRectangle(footBg, new Rectangle(1, pnlQr.Height - 50, pnlQr.Width - 2, 49));
                }
                using (Pen linePen = new Pen(Color.FromArgb(220, 226, 235), 1f))
                {
                    g.DrawLine(linePen, 0, pnlQr.Height - 50, pnlQr.Width, pnlQr.Height - 50);
                }
                using (Font fFoot = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (SolidBrush bDark = new SolidBrush(Color.FromArgb(32, 36, 44)))
                using (Font fSub = new Font("Segoe UI", 7.5F))
                using (SolidBrush bSub = new SolidBrush(Color.FromArgb(100, 108, 120)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString("Scan and Pay with Any UPI App", fFoot, bDark, new Rectangle(0, pnlQr.Height - 44, pnlQr.Width, 18), sf);
                    g.DrawString("GPay • PhonePe • Paytm • BHIM", fSub, bSub, new Rectangle(0, pnlQr.Height - 25, pnlQr.Width, 18), sf);
                }
            };

            // Dedicated Left Area Container (stays completely clear of the QR standee!)
            int leftInfoW = Math.Max(300, card.ClientSize.Width - qrCardW - 55);
            var pnlLeftInfo = new Panel
            {
                Location = new Point(20, 16),
                Size = new Size(leftInfoW, card.ClientSize.Height - 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom,
                BackColor = Color.Transparent
            };
            card.Resize += (s, e) =>
            {
                pnlLeftInfo.Width = Math.Max(300, card.ClientSize.Width - qrCardW - 55);
            };

            var lblUpiIcon = new Label
            {
                Text = "📱",
                Font = new Font("Segoe UI Emoji", 13F),
                Location = new Point(0, 0),
                Size = new Size(26, 26),
                BackColor = Color.Transparent
            };

            var lblUpiTitle = new Label
            {
                Text = "Instant UPI & QR Code (India)",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 199, 89),
                Location = new Point(30, 2),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblUpiDesc = new Label
            {
                Text = "Pay directly with zero transaction fees using any Indian UPI application (GPay, PhonePe, Paytm, BHIM, Cred):",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(170, 175, 185),
                Location = new Point(0, 32),
                AutoSize = true,
                UseMnemonic = false
            };

            var lblUpiIdHeader = new Label
            {
                Text = "UPI ID / VPA (Static - Click button to copy):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 66),
                AutoSize = true,
                UseMnemonic = false
            };

            // Static UPI ID Display Box + Copy Button (Fixed side-by-side positioning with huge safety buffer from QR)
            int upiBoxW = 340;
            int upiCopyBtnW = 150;

            Label lblUpiIdVal;
            var boxUpiId = CreateStaticDisplayBox(
                UpiId,
                0, 92,
                upiBoxW, 34,
                out lblUpiIdVal,
                new Font("Consolas", 11F, FontStyle.Bold)
            );

            var btnCopyUpi = new RoundedButton
            {
                Text = "📋 Copy UPI ID",
                Size = new Size(upiCopyBtnW, 34),
                Location = new Point(upiBoxW + 12, 92),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopyUpi.Click += (s, e) =>
            {
                Clipboard.SetText(UpiId);
                ShowFeedback("✓ Copied UPI ID to clipboard!");
            };

            var lblSteps = new Label
            {
                Text = "Quick Steps to Pay via QR Code:\n" +
                       "1. Open Google Pay, PhonePe, Paytm, BHIM, or Cred on your phone.\n" +
                       "2. Scan the official QR code shown on the right side.\n" +
                       "3. Or copy the UPI ID above and paste it directly into your payment app.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 166, 176),
                Location = new Point(0, 144),
                Size = new Size(540, 65),
                UseMnemonic = false
            };

            var lblApps = new Label
            {
                Text = "Supported: Google Pay • PhonePe • Paytm • BHIM • Cred • Amazon Pay • WhatsApp Pay",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(130, 138, 150),
                Location = new Point(0, 226),
                AutoSize = true,
                UseMnemonic = false
            };

            pnlLeftInfo.Controls.Add(lblUpiIcon);
            pnlLeftInfo.Controls.Add(lblUpiTitle);
            pnlLeftInfo.Controls.Add(lblUpiDesc);
            pnlLeftInfo.Controls.Add(lblUpiIdHeader);
            pnlLeftInfo.Controls.Add(boxUpiId);
            pnlLeftInfo.Controls.Add(btnCopyUpi);
            pnlLeftInfo.Controls.Add(lblSteps);
            pnlLeftInfo.Controls.Add(lblApps);

            card.Controls.Add(pnlLeftInfo);
            card.Controls.Add(pnlQr);

            pnlUpi.Controls.Add(card);
        }

        #endregion

        #region Tab 4: Coffee, Sponsors & Bank Transfer

        private void InitializeOtherTab()
        {
            pnlOther = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28),
                Visible = false,
                AutoScroll = true
            };

            // Option 1: Buy Me a Coffee
            var cardCoffee = CreateLinkCard(
                y: 10,
                icon: "☕",
                title: "Buy Me a Coffee",
                desc: "Buy a single or recurring coffee to support ongoing development and bug fixes.",
                url: BuyMeACoffeeUrl,
                btnColor: Color.FromArgb(255, 129, 63)
            );

            // Option 2: GitHub Sponsors
            var cardGitHub = CreateLinkCard(
                y: 98,
                icon: "💖",
                title: "GitHub Sponsors",
                desc: "Become an official project sponsor on GitHub with monthly or one-time sponsorship tiers.",
                url: GitHubSponsorsUrl,
                btnColor: Color.FromArgb(234, 76, 137)
            );

            // Option 3: Direct Bank Wire (NEFT / IMPS)
            var cardBank = new Panel
            {
                Location = new Point(4, 186),
                Size = new Size(pnlOther.ClientSize.Width - 8, 96),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(32, 34, 40),
                Padding = new Padding(14)
            };
            cardBank.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 54, 62), 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, cardBank.Width - 1, cardBank.Height - 1);
                }
            };

            var lblBankIcon = new Label
            {
                Text = "🏦",
                Font = new Font("Segoe UI Emoji", 14F),
                Location = new Point(14, 16),
                Size = new Size(32, 32),
                BackColor = Color.Transparent
            };

            var lblBankTitle = new Label
            {
                Text = "Direct Bank Transfer (NEFT / IMPS / Wire)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(52, 14),
                AutoSize = true,
                UseMnemonic = false
            };

            int bankCopyBtnW = 170;
            int bankDetailsW = cardBank.ClientSize.Width - 52 - bankCopyBtnW - 16;

            var lblBankDetails = new Label
            {
                Text = $"Beneficiary: {BankBeneficiary}  |  A/C: {BankAccountNumber}\nIFSC Code: {BankIfscCode}  |  Bank: {BankName}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(170, 175, 185),
                Location = new Point(52, 40),
                Size = new Size(bankDetailsW, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseMnemonic = false
            };

            var btnCopyBank = new RoundedButton
            {
                Text = "📋 Copy Bank Details",
                Size = new Size(bankCopyBtnW, 32),
                Location = new Point(cardBank.ClientSize.Width - 16 - bankCopyBtnW, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(50, 54, 60),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopyBank.Click += (s, e) =>
            {
                string bankInfo = $"Beneficiary: {BankBeneficiary}\nAccount: {BankAccountNumber}\nIFSC: {BankIfscCode}\nBank: {BankName}";
                Clipboard.SetText(bankInfo);
                ShowFeedback("✓ Copied Bank transfer details to clipboard!");
            };

            cardBank.Controls.Add(lblBankIcon);
            cardBank.Controls.Add(lblBankTitle);
            cardBank.Controls.Add(lblBankDetails);
            cardBank.Controls.Add(btnCopyBank);

            pnlOther.Controls.Add(cardCoffee);
            pnlOther.Controls.Add(cardGitHub);
            pnlOther.Controls.Add(cardBank);
        }

        private Panel CreateLinkCard(int y, string icon, string title, string desc, string url, Color btnColor)
        {
            var card = new Panel
            {
                Location = new Point(4, y),
                Size = new Size(pnlOther.ClientSize.Width - 8, 78),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(32, 34, 40),
                Padding = new Padding(12)
            };
            card.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 54, 62), 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 14F),
                Location = new Point(12, 16),
                Size = new Size(34, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(52, 14),
                AutoSize = true,
                UseMnemonic = false
            };

            int openBtnW = 85;
            int copyBtnW = 72;
            int totalBtnsW = openBtnW + 8 + copyBtnW; // 165
            int descW = card.ClientSize.Width - 52 - totalBtnsW - 16;

            var lblD = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 166, 174),
                Location = new Point(52, 38),
                Size = new Size(descW, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseMnemonic = false
            };

            var btnOpen = new RoundedButton
            {
                Text = "🌐 Open",
                Size = new Size(openBtnW, 30),
                Location = new Point(card.ClientSize.Width - 16 - totalBtnsW, 23),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = btnColor,
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOpen.Click += (s, e) => OpenUrl(url);

            var btnCopy = new RoundedButton
            {
                Text = "📋 Copy",
                Size = new Size(copyBtnW, 30),
                Location = new Point(card.ClientSize.Width - 16 - copyBtnW, 23),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(50, 54, 60),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(url);
                ShowFeedback($"✓ Copied {title} link to clipboard!");
            };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblT);
            card.Controls.Add(lblD);
            card.Controls.Add(btnOpen);
            card.Controls.Add(btnCopy);

            return card;
        }

        private void OpenUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            // Defensive hardening: Ensure scheme is strictly https to prevent file/protocol injection
            if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open link in browser: {ex.Message}", "Open Link", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion
    }
}
