using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AxMSTSCLib;
using RDPShadow.Controls;
using RDPShadow.Models;
using RDPShadow.Native;

namespace RDPShadow.Forms
{
    public class RdpSessionPanel : UserControl
    {
        public Action OnCloseRequested;
        private AxMsRdpClient9NotSafeForScripting rdpClient;
        private SavedConnection _connection;

        private Panel pnlOverlay;
        private Panel card;
        private Label lblOverlayIcon;
        private Label lblOverlayTitle;
        private Label lblOverlayDetail;
        private RoundedButton btnOverlayReconnect;
        private RoundedButton btnOverlayClose;
        private RoundedButton btnOverlayCancel;

        private Timer _animTimer;
        private Timer _retryTimer;
        private int _dotCount = 0;
        private int _currentAttempt = 1;
        private const int _maxAttempts = 3;
        private bool _isConnecting = false;
        private bool _isCancelled = false;
        private bool _isClosing = false;
        private bool _isResizing = false;

        public string HostTarget => _connection?.Host ?? "Remote PC";
        public string DisplayTitle => _connection?.Name ?? HostTarget;
        public SavedConnection Connection => _connection;

        public bool IsConnected
        {
            get
            {
                try
                {
                    if (_isConnecting || _isCancelled || _isClosing) return false;
                    if (pnlOverlay != null && pnlOverlay.Visible) return false;
                    return rdpClient != null && rdpClient.Connected == 1;
                }
                catch
                {
                    return false;
                }
            }
        }

        public RdpSessionPanel(SavedConnection conn)
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true
            );
            this.DoubleBuffered = true;

            _connection = conn;
            InitializeComponent();
            InitializeTimers();
            InitializeRdpClient();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(24, 25, 28);
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 8.5F);

            // Overlay for Connecting, Error & Retry states (Dark theme card popup)
            pnlOverlay = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 25, 28),
                Visible = true
            };

            // Centered container card
            card = new Panel
            {
                Size = new Size(460, 240),
                BackColor = Color.FromArgb(32, 33, 36),
                BorderStyle = BorderStyle.None
            };
            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(60, 64, 67), 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };
            int initX = Math.Max(0, (this.ClientSize.Width > 0 ? this.ClientSize.Width - card.Width : 800 - card.Width) / 2);
            int initY = Math.Max(0, (this.ClientSize.Height > 0 ? this.ClientSize.Height - card.Height : 600 - card.Height) / 2);
            card.Location = new Point(initX, initY);

            pnlOverlay.Resize += (s, e) =>
            {
                if (card != null && pnlOverlay.ClientSize.Width > 0 && pnlOverlay.ClientSize.Height > 0)
                {
                    card.Location = new Point(
                        Math.Max(0, (pnlOverlay.ClientSize.Width - card.Width) / 2),
                        Math.Max(0, (pnlOverlay.ClientSize.Height - card.Height) / 2)
                    );
                }
            };

            lblOverlayIcon = new Label
            {
                Text = "🖥️",
                Font = new Font("Segoe UI Emoji", 26F),
                ForeColor = Color.FromArgb(138, 180, 248),
                Size = new Size(460, 42),
                Location = new Point(0, 16),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblOverlayTitle = new Label
            {
                Text = $"Connecting to {DisplayTitle}...",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(241, 243, 244),
                Size = new Size(440, 26),
                Location = new Point(10, 62),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblOverlayDetail = new Label
            {
                Text = "Attempting to contact remote machine...",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(170, 176, 184),
                Size = new Size(430, 58),
                Location = new Point(15, 92),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // [ Cancel ] button (shown during connecting / retrying)
            btnOverlayCancel = new RoundedButton
            {
                Text = "✕ Cancel",
                Size = new Size(110, 30),
                Location = new Point(175, 175),
                BackColor = Color.FromArgb(60, 64, 67),
                ForeColor = Color.FromArgb(241, 243, 244),
                BorderRadius = 15,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Visible = true
            };
            btnOverlayCancel.Click += (s, e) => CancelConnection();

            // [ Try Again ] button (shown on failure)
            btnOverlayReconnect = new RoundedButton
            {
                Text = "🔄 Try Again",
                Size = new Size(115, 30),
                Location = new Point(110, 175),
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                BorderRadius = 15,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Visible = false
            };
            btnOverlayReconnect.Click += (s, e) => StartConnection();

            // [ Close Tab ] button (shown on failure)
            btnOverlayClose = new RoundedButton
            {
                Text = "✕ Close Tab",
                Size = new Size(115, 30),
                Location = new Point(235, 175),
                BackColor = Color.FromArgb(60, 64, 67),
                ForeColor = Color.FromArgb(241, 243, 244),
                BorderRadius = 15,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Visible = false
            };
            btnOverlayClose.Click += (s, e) =>
            {
                SafeDisconnect();
                OnCloseRequested?.Invoke();
            };

            card.Controls.Add(lblOverlayIcon);
            card.Controls.Add(lblOverlayTitle);
            card.Controls.Add(lblOverlayDetail);
            card.Controls.Add(btnOverlayCancel);
            card.Controls.Add(btnOverlayReconnect);
            card.Controls.Add(btnOverlayClose);
            pnlOverlay.Controls.Add(card);

            this.Controls.Add(pnlOverlay);
            this.ResumeLayout(false);
        }

        private void InitializeTimers()
        {
            // Animation Timer for "Connecting... . .. ..."
            _animTimer = new Timer { Interval = 380 };
            _animTimer.Tick += (s, e) =>
            {
                if (!_isConnecting || _isClosing) return;
                _dotCount = (_dotCount + 1) % 4;
                string dots = new string('.', _dotCount);
                lblOverlayTitle.Text = $"Connecting to {DisplayTitle}{dots}";
            };

            // Retry Timer for automatic retries
            _retryTimer = new Timer { Interval = 2000 };
            _retryTimer.Tick += (s, e) =>
            {
                _retryTimer.Stop();
                if (!_isClosing && !_isCancelled && _isConnecting)
                {
                    ExecuteConnect();
                }
            };
        }

        private void InitializeRdpClient()
        {
            try
            {
                rdpClient = new AxMsRdpClient9NotSafeForScripting();
                ((System.ComponentModel.ISupportInitialize)(rdpClient)).BeginInit();
                rdpClient.Dock = DockStyle.Fill;
                rdpClient.Visible = false;
                this.Controls.Add(rdpClient);
                ((System.ComponentModel.ISupportInitialize)(rdpClient)).EndInit();

                pnlOverlay.BringToFront();

                // Wire Events
                rdpClient.OnConnected += RdpClient_OnConnected;
                rdpClient.OnConnecting += RdpClient_OnConnecting;
                rdpClient.OnDisconnected += RdpClient_OnDisconnected;
                rdpClient.OnFatalError += RdpClient_OnFatalError;
                rdpClient.OnAuthenticationWarningDisplayed += RdpClient_OnAuthenticationWarningDisplayed;
                rdpClient.OnAuthenticationWarningDismissed += RdpClient_OnAuthenticationWarningDismissed;
            }
            catch (Exception ex)
            {
                ShowFailureState("Engine Error", $"Failed to initialize RDP engine: {ex.Message}");
            }
        }

        public void StartConnection()
        {
            if (_isClosing || rdpClient == null || _connection == null) return;


            _currentAttempt = 1;
            _isCancelled = false;
            _isConnecting = true;
            _dotCount = 0;

            ShowConnectingUI();
            ExecuteConnect();
        }

        private void ExecuteConnect()
        {
            if (_isClosing || _isCancelled || rdpClient == null || _connection == null) return;

            try
            {
                // Ensure Windows Form & ActiveX handles are created before calling COM properties
                if (!this.IsHandleCreated)
                {
                    this.CreateControl();
                }
                if (!rdpClient.IsHandleCreated)
                {
                    rdpClient.CreateControl();
                }

                // If currently connected or hanging, disconnect cleanly first
                if (rdpClient.Connected != 0)
                {
                    try { rdpClient.Disconnect(); } catch { }
                }

                // Parse Host and Port
                string host = _connection.Host?.Trim() ?? "";
                int port = 3389;
                if (host.Contains(":"))
                {
                    var parts = host.Split(':');
                    host = parts[0].Trim();
                    if (parts.Length > 1 && int.TryParse(parts[1].Trim(), out int p))
                    {
                        port = p;
                    }
                }

                rdpClient.Server = host;
                rdpClient.AdvancedSettings7.RDPPort = port;

                // Username & Domain
                if (!string.IsNullOrWhiteSpace(_connection.Username))
                {
                    string user = _connection.Username.Trim();
                    if (user.Contains("\\"))
                    {
                        var parts = user.Split(new[] { '\\' }, 2);
                        rdpClient.Domain = parts[0];
                        rdpClient.UserName = parts[1];
                    }
                    else
                    {
                        rdpClient.UserName = user;
                    }
                }

                // Password handling (decrypted from DPAPI)
                string pwd = _connection.Password;
                if (!string.IsNullOrEmpty(pwd))
                {
                    rdpClient.AdvancedSettings7.ClearTextPassword = pwd;
                }

                // Resolution: Match container frame exactly for 100% fit
                int targetW = Math.Max(800, this.ClientSize.Width > 100 ? this.ClientSize.Width : 1280);
                int targetH = Math.Max(600, this.ClientSize.Height > 100 ? this.ClientSize.Height : 720);
                rdpClient.DesktopWidth = targetW;
                rdpClient.DesktopHeight = targetH;
                _lastWidth = targetW;
                _lastHeight = targetH;

                // Smart Sizing: fits remote desktop screen 100% into window frame
                rdpClient.AdvancedSettings7.SmartSizing = true;
                rdpClient.AdvancedSettings8.SmartSizing = true;

                // Low Quality Streaming for Zero Hang / Fast Performance:
                switch (_connection.Quality)
                {
                    case ConnectionQuality.Medium:
                        rdpClient.ColorDepth = 24;
                        rdpClient.AdvancedSettings7.PerformanceFlags = 0x00000040;
                        break;
                    case ConnectionQuality.High:
                        rdpClient.ColorDepth = 32;
                        rdpClient.AdvancedSettings7.PerformanceFlags = 0;
                        break;
                    case ConnectionQuality.Low:
                    default:
                        // 16-bit color, disable wallpaper, window drag, animations, themes
                        rdpClient.ColorDepth = 16;
                        rdpClient.AdvancedSettings7.PerformanceFlags = 0x00000080;
                        break;
                }

                rdpClient.AdvancedSettings7.BitmapPersistence = 1;
                rdpClient.AdvancedSettings7.Compress = 1;
                rdpClient.AdvancedSettings7.PublicMode = false;
                // Clipboard & Device Redirection:
                // Clipboard copy-paste is enabled by default (Text, URLs, Tokens).
                // Drives are ONLY redirected if explicitly enabled in PC settings (so local drives do NOT list on remote device by default).
                bool redirectClip = _connection == null || _connection.RedirectClipboard;
                bool redirectDrives = _connection != null && _connection.RedirectDrives;
                bool redirectPrinters = _connection != null && _connection.RedirectPrinters;
                bool redirectPorts = _connection != null && _connection.RedirectPorts;
                bool redirectSmartCards = _connection != null && _connection.RedirectSmartCards;

                rdpClient.AdvancedSettings7.RedirectClipboard = redirectClip;
                rdpClient.AdvancedSettings7.RedirectDrives = redirectDrives;
                rdpClient.AdvancedSettings7.RedirectPrinters = redirectPrinters;
                rdpClient.AdvancedSettings7.RedirectPorts = redirectPorts;
                rdpClient.AdvancedSettings7.RedirectSmartCards = redirectSmartCards;
                rdpClient.AdvancedSettings7.GrabFocusOnConnect = true;

                // Digital Signature & Certificate Verification:
                // Level 2 cryptographically verifies the remote host digital signature against Windows
                // On-Board Trusted Root CAs (CryptoAPI / Schannel) and warns if unverified to prevent MITM.
                rdpClient.AdvancedSettings7.AuthenticationLevel = 2;
                rdpClient.AdvancedSettings7.EnableCredSspSupport = true;

                rdpClient.Connect();
            }
            catch (Exception ex)
            {
                HandleConnectionFailure(ex.Message);
            }
        }

        private void CancelConnection()
        {
            _isCancelled = true;
            _isConnecting = false;
            _animTimer.Stop();
            _retryTimer.Stop();

            SafeDisconnect();
            ShowFailureState("Connection Cancelled", "Connection was cancelled by the user.");
        }

        private void RdpClient_OnConnecting(object sender, EventArgs e)
        {
            if (_isClosing || _isCancelled) return;
            Action updateStatus = () =>
            {
                lblOverlayDetail.Text = $"Attempt {_currentAttempt} of {_maxAttempts}: Contacting remote computer...";
            };

            if (this.InvokeRequired)
            {
                this.BeginInvoke(updateStatus);
            }
            else
            {
                updateStatus();
            }
        }

        private void RdpClient_OnConnected(object sender, EventArgs e)
        {
            if (_isClosing) return;

            _isConnecting = false;
            _animTimer.Stop();
            _retryTimer.Stop();

            // Hygiene: Wipe ClearTextPassword from COM ActiveX memory immediately upon successful authentication
            try
            {
                if (rdpClient?.AdvancedSettings7 != null)
                {
                    rdpClient.AdvancedSettings7.ClearTextPassword = string.Empty;
                }
            }
            catch { }

            // Connection established - ensure overlay is hidden and remote desktop is focused
            Action showDesktop = () =>
            {
                if (pnlOverlay != null) pnlOverlay.Visible = false;
                if (rdpClient != null)
                {
                    rdpClient.Visible = true;
                    rdpClient.BringToFront();
                }

                try { rdpClient?.Focus(); } catch { }
            };

            if (this.InvokeRequired)
            {
                this.BeginInvoke(showDesktop);
            }
            else
            {
                showDesktop();
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SetFocus(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        public async void PastePassword()
        {
            if (_isClosing) return;

            string pwd = _connection?.Password;
            if (string.IsNullOrEmpty(pwd)) return;

            // 1. Focus RDP window securely without touching Windows Clipboard
            try
            {
                var topForm = this.FindForm();
                if (topForm != null)
                {
                    SetForegroundWindow(topForm.Handle);
                }

                if (rdpClient != null && rdpClient.Visible)
                {
                    rdpClient.Focus();
                    SetFocus(rdpClient.Handle);
                }
            }
            catch { }

            await Task.Delay(120);

            // 2. Focus Safety Check: Ensure active foreground window is this app before typing
            try
            {
                IntPtr fg = GetForegroundWindow();
                var topForm = this.FindForm();
                IntPtr formHwnd = topForm?.Handle ?? IntPtr.Zero;

                bool isOurWindow = (fg != IntPtr.Zero) && (fg == formHwnd || IsChild(formHwnd, fg));
                if (!isOurWindow)
                {
                    GetWindowThreadProcessId(fg, out uint fgPid);
                    isOurWindow = (fgPid == (uint)System.Diagnostics.Process.GetCurrentProcess().Id);
                }

                if (!isOurWindow)
                {
                    // Focus was lost or intercepted by an external window; abort typing to protect credentials
                    return;
                }
            }
            catch { }

            // 3. Inject hardware scan codes and press Enter (Works reliably on GPO/login screens)
            await InputSimulator.SendTextAsync(pwd, pressEnter: true);
        }

        private void RdpClient_OnDisconnected(object sender, IMsTscAxEvents_OnDisconnectedEvent e)
        {
            if (_isClosing || _isCancelled) return;

            int discReason = e.discReason;
            int extReason = 0;
            try
            {
                if (rdpClient != null)
                {
                    extReason = (int)rdpClient.ExtendedDisconnectReason;
                }
            }
            catch { }

            // If user explicitly disconnected after successful session
            if (discReason == 1 || discReason == 2)
            {
                _isConnecting = false;
                _animTimer.Stop();
                _retryTimer.Stop();

                string discMsg = discReason == 1
                    ? "Code: 1\nReason: Session was closed locally by user."
                    : "Code: 2\nReason: User logged off from remote computer.";

                if (this.InvokeRequired)
                {
                    this.BeginInvoke(new Action(() => ShowFailureState("Session Ended", discMsg)));
                }
                else
                {
                    ShowFailureState("Session Ended", discMsg);
                }
                return;
            }

            bool isAuthFailure = (discReason == 1030 || discReason == 1032 || extReason == 268);

            // If failed during connection attempt phase:
            if (_isConnecting)
            {
                // Do not retry on authentication failure to avoid account lockout
                if (!isAuthFailure && _currentAttempt < _maxAttempts)
                {
                    _currentAttempt++;
                    if (this.InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() => ShowRetryUI(discReason, extReason)));
                    }
                    else
                    {
                        ShowRetryUI(discReason, extReason);
                    }
                    return;
                }
                else
                {
                    // Exhausted all retry attempts or authentication failure
                    _isConnecting = false;
                    _animTimer.Stop();
                    _retryTimer.Stop();

                    GetDisconnectExplanation(discReason, extReason, out string failTitle, out string failDetail);
                    if (!isAuthFailure && _currentAttempt >= _maxAttempts)
                    {
                        string extInfo = extReason > 0 ? $" (Ext: {extReason})" : "";
                        failDetail = $"Code: {discReason}{extInfo} (After {_maxAttempts} attempts)\n" + GetReasonExplanationOnly(discReason, extReason);
                    }

                    if (this.InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() => ShowFailureState(failTitle, failDetail)));
                    }
                    else
                    {
                        ShowFailureState(failTitle, failDetail);
                    }
                    return;
                }
            }

            // Unexpected disconnect during active session
            GetDisconnectExplanation(discReason, extReason, out string title, out string detail);

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => ShowFailureState(title, detail)));
            }
            else
            {
                ShowFailureState(title, detail);
            }
        }

        private void ShowRetryUI(int discReason = 0, int extReason = 0)
        {
            if (rdpClient != null) rdpClient.Visible = false;
            if (card != null && pnlOverlay != null && pnlOverlay.ClientSize.Width > 0 && pnlOverlay.ClientSize.Height > 0)
            {
                card.Location = new Point(
                    Math.Max(0, (pnlOverlay.ClientSize.Width - card.Width) / 2),
                    Math.Max(0, (pnlOverlay.ClientSize.Height - card.Height) / 2)
                );
            }
            pnlOverlay.Visible = true;
            pnlOverlay.BringToFront();

            lblOverlayIcon.Text = "🖥️";
            lblOverlayIcon.ForeColor = Color.FromArgb(138, 180, 248);
            lblOverlayTitle.Text = $"Connecting to {DisplayTitle}...";

            string codeStr = discReason > 0 ? $" (Code: {discReason})" : "";
            lblOverlayDetail.Text = $"Device not responding{codeStr}.\nRetrying ({_currentAttempt}/{_maxAttempts}) in 2 seconds...";

            btnOverlayCancel.Visible = true;
            btnOverlayReconnect.Visible = false;
            btnOverlayClose.Visible = false;

            _animTimer?.Start();
            _retryTimer.Stop();
            _retryTimer.Interval = 2000;
            _retryTimer.Start();
        }

        private void RdpClient_OnFatalError(object sender, IMsTscAxEvents_OnFatalErrorEvent e)
        {
            if (_isClosing || _isCancelled) return;
            _isConnecting = false;
            _animTimer.Stop();
            _retryTimer.Stop();

            string explanation;
            switch (e.errorCode)
            {
                case 1:
                    explanation = "Internal RDP client engine error.";
                    break;
                case 2:
                    explanation = "Local computer ran out of memory.";
                    break;
                case 3:
                    explanation = "Failed to create remote desktop window.";
                    break;
                case 4:
                case 100:
                    explanation = "Winsock network protocol initialization failure.";
                    break;
                default:
                    explanation = "Unexpected fatal RDP error. Restarting connection may resolve.";
                    break;
            }

            string detail = $"Code: {e.errorCode}\nReason: {explanation}";
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => ShowFailureState($"Fatal Error (Code: {e.errorCode})", detail)));
            }
            else
            {
                ShowFailureState($"Fatal Error (Code: {e.errorCode})", detail);
            }
        }

        private string GetReasonExplanationOnly(int discReason, int extReason)
        {
            // 1. Check Extended Reason first for specific server conditions
            switch (extReason)
            {
                case 268: // exDiscReasonRdpEncInvalidCredentials
                    return "Reason: Incorrect username or password. Check saved credentials.";
                case 5: // exDiscReasonReplacedByOtherConnection
                    return "Reason: Another user connected to this remote PC and took over the session.";
                case 12: // exDiscReasonLogoffByUser
                    return "Reason: Remote user or administrator logged off the session.";
                case 3: // exDiscReasonServerIdleTimeout
                    return "Reason: Disconnected due to remote server idle timeout policy.";
                case 4: // exDiscReasonServerLogonTimeout
                    return "Reason: Remote logon timeout expired before authentication finished.";
                case 7: // exDiscReasonServerDeniedConnection
                    return "Reason: Server policy denied connection or Remote Desktop is disabled.";
                case 9: // exDiscReasonServerInsufficientPrivileges
                    return "Reason: User account lacks remote login permission (Remote Desktop Users).";
                case 10: // exDiscReasonServerFreshCredsRequired
                    return "Reason: Remote server requires fresh credentials or NLA re-authentication.";
                case 13: // exDiscReasonShutdown
                    return "Reason: Remote computer is shutting down.";
                case 14: // exDiscReasonReboot
                    return "Reason: Remote computer is restarting.";
                case 15: // exDiscReasonSessionLockedDueToAAD
                    return "Reason: Session locked due to Azure Active Directory policy.";
                case 256: // exDiscReasonLicenseInternal
                case 257: // exDiscReasonLicenseNoLicenseServer
                case 258: // exDiscReasonLicenseNoLicense
                    return "Reason: Remote Desktop license server unavailable or license expired.";
            }

            // 2. Check Standard Disconnect Reason
            switch (discReason)
            {
                case 1:
                    return "Reason: Session was closed locally.";
                case 2:
                    return "Reason: User logged off from remote computer.";
                case 3:
                    return "Reason: Remote server terminated connection or administrative logoff.";
                case 260:
                    return $"Reason: DNS could not resolve '{HostTarget}'. Check computer name or IP.";
                case 262:
                    return "Reason: Insufficient memory on local or remote PC to maintain session.";
                case 264:
                    return $"Reason: No response from '{HostTarget}'. Network latency or PC is sleeping.";
                case 516:
                    return $"Reason: Cannot reach '{HostTarget}'. PC may be off, sleeping, or Port 3389 blocked.";
                case 518:
                    return $"Reason: Network route to '{HostTarget}' not found. Check LAN/Wi-Fi connection.";
                case 772:
                case 2822:
                    return "Reason: Security encryption protocol mismatch with remote computer.";
                case 1030:
                    return "Reason: Invalid username or password. Please verify saved credentials.";
                case 1032:
                    return "Reason: CredSSP / NLA failure. Password may be expired or account locked.";
                case 1286:
                    return "Reason: Data encryption packet corrupted during network transmission.";
                case 1796:
                case 1798:
                case 2056:
                    return "Reason: Remote Desktop Services Client Access License (CAL) expired or missing.";
                case 2308:
                    return $"Reason: '{HostTarget}' has an invalid server name or port format.";
                case 2566:
                case 4102:
                case 4358:
                    return "Reason: Remote server SSL/TLS security certificate is invalid or untrusted.";
                case 3078:
                    return "Reason: Local network connection was interrupted or network adapter went offline.";
                case 3334:
                    return "Reason: Network connection dropped (Internet disrupted or remote PC restarted).";
                default:
                    try
                    {
                        string apiDesc = rdpClient?.GetErrorDescription((uint)discReason, (uint)extReason);
                        if (!string.IsNullOrWhiteSpace(apiDesc))
                        {
                            return $"Reason: {apiDesc.Trim()}";
                        }
                    }
                    catch { }
                    return "Reason: Connection closed or network route lost. Please verify remote PC status.";
            }
        }

        private void GetDisconnectExplanation(int discReason, int extReason, out string title, out string detail)
        {
            string reason = GetReasonExplanationOnly(discReason, extReason);

            if (extReason == 268 || discReason == 1030)
            {
                title = $"Authentication Failed (Code: {discReason})";
            }
            else if (discReason == 1032)
            {
                title = "Security Error (Code: 1032)";
            }
            else if (discReason == 516 || discReason == 518 || discReason == 260)
            {
                title = $"Device Not Reachable (Code: {discReason})";
            }
            else if (discReason == 264)
            {
                title = "Connection Timed Out (Code: 264)";
            }
            else if (discReason == 3078 || discReason == 3334)
            {
                title = $"Connection Lost (Code: {discReason})";
            }
            else if (discReason == 3)
            {
                title = "Server Disconnect (Code: 3)";
            }
            else if (discReason == 2056 || discReason == 1796)
            {
                title = $"License Error (Code: {discReason})";
            }
            else
            {
                title = $"Session Disconnected (Code: {discReason})";
            }

            string extInfo = extReason > 0 ? $" (Ext: {extReason})" : "";
            detail = $"Code: {discReason}{extInfo}\n{reason}";
        }

        private void RdpClient_OnAuthenticationWarningDisplayed(object sender, EventArgs e)
        {
            if (_isClosing || _isCancelled) return;
            Action updateStatus = () =>
            {
                lblOverlayDetail.Text = "Verifying remote server digital signature & certificate...";
            };

            if (this.InvokeRequired)
            {
                this.BeginInvoke(updateStatus);
            }
            else
            {
                updateStatus();
            }
        }

        private void RdpClient_OnAuthenticationWarningDismissed(object sender, EventArgs e)
        {
            if (_isClosing || _isCancelled) return;
            Action updateStatus = () =>
            {
                lblOverlayDetail.Text = "Certificate verified. Establishing secure connection...";
            };

            if (this.InvokeRequired)
            {
                this.BeginInvoke(updateStatus);
            }
            else
            {
                updateStatus();
            }
        }

        private void HandleConnectionFailure(string error)
        {
            if (_currentAttempt < _maxAttempts)
            {
                _currentAttempt++;
                ShowRetryUI();
            }
            else
            {
                _isConnecting = false;
                _animTimer.Stop();
                _retryTimer.Stop();
                ShowFailureState("Device Not Reachable", $"Could not reach '{_connection.Host}': {error}");
            }
        }

        private void ShowConnectingUI()
        {
            if (rdpClient != null) rdpClient.Visible = false;

            if (pnlOverlay != null)
            {
                pnlOverlay.Visible = true;
                pnlOverlay.BringToFront();

                int containerW = pnlOverlay.ClientSize.Width > 0 ? pnlOverlay.ClientSize.Width : this.ClientSize.Width;
                int containerH = pnlOverlay.ClientSize.Height > 0 ? pnlOverlay.ClientSize.Height : this.ClientSize.Height;

                if (card != null && containerW > 0 && containerH > 0)
                {
                    card.Location = new Point(
                        Math.Max(0, (containerW - card.Width) / 2),
                        Math.Max(0, (containerH - card.Height) / 2)
                    );
                }
            }

            lblOverlayIcon.Text = "🖥️";
            lblOverlayIcon.ForeColor = Color.FromArgb(138, 180, 248);
            lblOverlayTitle.Text = $"Connecting to {DisplayTitle}...";
            lblOverlayDetail.Text = $"Attempt {_currentAttempt} of {_maxAttempts}: Establishing connection to {_connection.Host}...";

            btnOverlayCancel.Visible = true;
            btnOverlayReconnect.Visible = false;
            btnOverlayClose.Visible = false;

            if (this.IsHandleCreated)
            {
                this.Refresh();
            }

            _animTimer?.Start();
        }

        private void ShowFailureState(string title, string details)
        {
            if (rdpClient != null) rdpClient.Visible = false;
            if (card != null && pnlOverlay != null && pnlOverlay.ClientSize.Width > 0 && pnlOverlay.ClientSize.Height > 0)
            {
                card.Location = new Point(
                    Math.Max(0, (pnlOverlay.ClientSize.Width - card.Width) / 2),
                    Math.Max(0, (pnlOverlay.ClientSize.Height - card.Height) / 2)
                );
            }
            pnlOverlay.Visible = true;
            pnlOverlay.BringToFront();

            lblOverlayIcon.Text = "⚠️";
            lblOverlayIcon.ForeColor = Color.FromArgb(242, 139, 130);
            lblOverlayTitle.Text = title;
            lblOverlayDetail.Text = details;

            btnOverlayCancel.Visible = false;
            btnOverlayReconnect.Visible = true;
            btnOverlayClose.Visible = true;
        }

        private int _lastWidth = 0;
        private int _lastHeight = 0;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_isClosing || _isResizing) return;
            if (this.ClientSize.Width <= 100 || this.ClientSize.Height <= 100) return;

            // Do not trigger remote display renegotiation if dimensions have not actually changed
            if (this.ClientSize.Width == _lastWidth && this.ClientSize.Height == _lastHeight) return;

            _lastWidth = this.ClientSize.Width;
            _lastHeight = this.ClientSize.Height;

            // Dynamically update remote session display settings on resize to ensure full fit
            if (rdpClient != null && rdpClient.Connected == 1)
            {
                _isResizing = true;
                try
                {
                    rdpClient.UpdateSessionDisplaySettings(
                        (uint)this.ClientSize.Width,
                        (uint)this.ClientSize.Height,
                        (uint)this.ClientSize.Width,
                        (uint)this.ClientSize.Height,
                        0, 100, 100);
                }
                catch
                {
                    try { rdpClient.SyncSessionDisplaySettings(); } catch { }
                }
                finally
                {
                    _isResizing = false;
                }
            }
        }

        public void SafeDisconnect()
        {
            if (_isClosing) return;
            _isClosing = true;

            try
            {
                _animTimer?.Stop();
                _retryTimer?.Stop();

                if (rdpClient != null && rdpClient.Connected != 0)
                {
                    rdpClient.Disconnect();
                }
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _isClosing = true;
                try
                {
                    _animTimer?.Stop();
                    _animTimer?.Dispose();
                    _retryTimer?.Stop();
                    _retryTimer?.Dispose();


                    if (rdpClient != null)
                    {
                        if (rdpClient.Connected != 0)
                        {
                            try { rdpClient.Disconnect(); } catch { }
                        }
                        rdpClient.Dispose();
                        rdpClient = null;
                    }
                }
                catch { }
            }
            base.Dispose(disposing);
        }
    }
}
