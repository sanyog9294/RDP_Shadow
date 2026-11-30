using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RDPShadow.Controls;
using RDPShadow.Models;
using RDPShadow.Services;

namespace RDPShadow.Forms
{
    public partial class MainForm : Form
    {
        private readonly ConnectionStoreService _store;
        private List<SavedConnection> _allSaved = new List<SavedConnection>();
        private SavedConnection _selectedSaved;
        private bool _isClosingTab = false;
        private ChromeTabItem _homeTab;
        private ShortcutMessageFilter _shortcutFilter;
        private ContextMenuStrip contextMenuTab;
        private ToolStripMenuItem menuTabTypePassword;
        private ToolStripMenuItem menuTabCopyPassword;
        private ToolStripSeparator toolStripSeparatorTab;
        private ToolStripMenuItem menuTabReconnect;
        private ToolStripMenuItem menuTabClose;
        private ToolTip _tabFeedbackToolTip;
        private ChromeTabItem _contextMenuTargetTab;

        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_ID_PASTE = 0x9001;
        private const int HOTKEY_ID_EXIT_FULLSCREEN = 0x9002;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private bool _hotkeyRegistered = false;
        private bool _hotkeyFsRegistered = false;

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOP = IntPtr.Zero;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const uint SWP_FRAMECHANGED = 0x0020;

        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_RESTORE = 0xF120;
        private const int SC_MAXIMIZE = 0xF030;

        public MainForm()
        {
            // Enable double buffering and all-in-paint styles for ultra-smooth startup and flicker-free rendering
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );
            this.DoubleBuffered = true;

            InitializeComponent();

            _store = new ConnectionStoreService();
            InitializeApp();
        }

        private void InitializeApp()
        {
            // Title strictly "RDP Shadow"
            this.Text = "RDP Shadow";

            // Enable double buffering recursively on all container panels
            EnableDoubleBuffering(this);

            // Set Application Icon
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            // Wire ChromeTabStrip Events
            tabStrip.TabSelected += TabStrip_TabSelected;
            tabStrip.TabCloseRequested += TabStrip_TabCloseRequested;
            tabStrip.NewTabRequested += TabStrip_NewTabRequested;
            tabStrip.TabRightClicked += TabStrip_TabRightClicked;
            tabStrip.FullScreenToggleRequested += TabStrip_FullScreenToggleRequested;
            tabStrip.MinimizeRequested += TabStrip_MinimizeRequested;

            InitializeTabContextMenu();

            // Add Default Chrome Tab: "Home" (Cannot be closed)
            _homeTab = tabStrip.AddTab("Home", "🏠", canClose: false, tag: panelSaved);

            // Wire crisp black-and-white computer icon painting for saved devices
            dgvSaved.CellPainting += DgvSaved_CellPainting;

            try
            {
                lblOmniboxIcon.Text = "";
                lblOmniboxIcon.Image = ComputerIconHelper.CreateComputerBitmap(14, Color.FromArgb(154, 160, 166));
            }
            catch { }

            // Load saved remote PCs
            LoadSavedConnections();

            // Register global shortcut filter for Ctrl+Shift+P
            _shortcutFilter = new ShortcutMessageFilter(this);
            Application.AddMessageFilter(_shortcutFilter);
        }

        private static void EnableDoubleBuffering(Control control)
        {
            if (control == null) return;
            try
            {
                typeof(Control).InvokeMember(
                    "DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null,
                    control,
                    new object[] { true }
                );
            }
            catch { }

            foreach (Control child in control.Controls)
            {
                EnableDoubleBuffering(child);
            }
        }

        #region Tab Management (Chrome-Style with Close [✕] and Add [+])

        private void InitializeTabContextMenu()
        {
            _tabFeedbackToolTip = new ToolTip
            {
                BackColor = Color.FromArgb(32, 33, 36),
                ForeColor = Color.White,
                IsBalloon = false,
                UseAnimation = true,
                UseFading = true
            };

            contextMenuTab = new ContextMenuStrip();
            contextMenuTab.Font = new Font("Segoe UI", 9F);

            menuTabTypePassword = new ToolStripMenuItem("⚡ Type Password into Screen (Ctrl+Shift+P)");
            menuTabTypePassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            menuTabTypePassword.Click += (s, e) =>
            {
                if (_contextMenuTargetTab?.Tag is RdpSessionPanel session)
                {
                    session.PastePassword();
                }
            };

            menuTabCopyPassword = new ToolStripMenuItem("📋 Copy Password to Clipboard");
            menuTabCopyPassword.Click += (s, e) =>
            {
                if (_contextMenuTargetTab?.Tag is RdpSessionPanel session)
                {
                    string name = session.DisplayTitle ?? "Remote PC";
                    string pwd = session.Connection?.Password;
                    CredentialEncryptor.CopyPasswordToClipboardWithAutoClear(this, name, pwd, 20);
                }
            };

            toolStripSeparatorTab = new ToolStripSeparator();

            menuTabReconnect = new ToolStripMenuItem("🔄 Reconnect");
            menuTabReconnect.Click += (s, e) =>
            {
                if (_contextMenuTargetTab?.Tag is RdpSessionPanel session)
                {
                    session.StartConnection();
                }
            };

            menuTabClose = new ToolStripMenuItem("✕ Close Tab");
            menuTabClose.Click += (s, e) =>
            {
                if (_contextMenuTargetTab != null && _contextMenuTargetTab.CanClose)
                {
                    TabStrip_TabCloseRequested(_contextMenuTargetTab);
                }
            };

            contextMenuTab.Items.Add(menuTabTypePassword);
            contextMenuTab.Items.Add(menuTabCopyPassword);
            contextMenuTab.Items.Add(toolStripSeparatorTab);
            contextMenuTab.Items.Add(menuTabReconnect);
            contextMenuTab.Items.Add(menuTabClose);
        }

        private void TabStrip_TabRightClicked(ChromeTabItem tab, Point screenPoint)
        {
            if (tab == null || !(tab.Tag is RdpSessionPanel session))
            {
                return; // Do not show context menu for Home tab
            }

            _contextMenuTargetTab = tab;
            bool hasPwd = !string.IsNullOrEmpty(session.Connection?.Password);
            menuTabTypePassword.Enabled = hasPwd;
            menuTabTypePassword.Text = hasPwd ? "⚡ Type Password into Screen (Ctrl+Shift+P)" : "⚡ No Password Saved";

            menuTabCopyPassword.Enabled = true;
            menuTabCopyPassword.Text = hasPwd ? "📋 Copy Password to Clipboard" : "📋 No Password Saved";

            contextMenuTab.Show(screenPoint);
        }

        private void TabStrip_TabSelected(ChromeTabItem tab)
        {
            if (tab == null) return;

            if (tab.Tag == panelSaved)
            {
                // Switch to "RDP Shadow" Home view (Toolbar + Saved PCs)
                foreach (Control ctrl in panelContentContainer.Controls)
                {
                    if (ctrl is RdpSessionPanel session)
                    {
                        session.Visible = false;
                    }
                }

                panelSaved.Visible = true;
                panelSaved.BringToFront();

                if (txtQuickConnect.Text != "Enter Computer Name or IP to connect...")
                {
                    txtQuickConnect.Text = "Enter Computer Name or IP to connect...";
                    txtQuickConnect.ForeColor = Color.FromArgb(154, 160, 166);
                }
            }
            else if (tab.Tag is RdpSessionPanel sessionPanel)
            {
                // Switch to Remote Desktop Session view: HIDE Home view, session fills container 100%
                panelSaved.Visible = false;

                foreach (Control ctrl in panelContentContainer.Controls)
                {
                    if (ctrl is RdpSessionPanel other && other != sessionPanel)
                    {
                        other.Visible = false;
                    }
                }

                sessionPanel.Visible = true;
                sessionPanel.BringToFront();
            }
        }

        private void TabStrip_TabCloseRequested(ChromeTabItem tab)
        {
            if (tab == null || !tab.CanClose) return;

            bool isEstablished = false;
            if (tab.Tag is RdpSessionPanel panel)
            {
                isEstablished = panel.IsConnected;
            }

            // Only prompt confirmation if the connection is currently actively established!
            if (isEstablished)
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to disconnect and close '{tab.Title}'?",
                    "Confirm Disconnect",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            CloseSessionTab(tab);
        }

        private void TabStrip_NewTabRequested()
        {
            // [+] button opens Saved Devices modal to pick and connect to any saved PC
            SavedConnection targetConn = null;
            using (var dlg = new SelectConnectionDialog(_store))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedConnection != null)
                {
                    targetConn = dlg.SelectedConnection;
                }
            }

            // Modal dialog is completely closed and unmapped; flush repaint on MainForm
            this.Refresh();

            if (targetConn != null)
            {
                OpenConnectionInTab(targetConn);
            }
            else
            {
                LoadSavedConnections();
            }
        }

        public ChromeTabItem OpenConnectionInTab(SavedConnection conn, bool selectTab = true, bool refreshGrid = true)
        {
            if (conn == null || string.IsNullOrWhiteSpace(conn.Host)) return null;

            // Check if tab already open for this host
            foreach (var existingTab in tabStrip.Tabs)
            {
                if (existingTab.Tag is RdpSessionPanel existingPanel &&
                    existingPanel.HostTarget.Equals(conn.Host.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    if (selectTab)
                    {
                        tabStrip.SelectTab(existingTab);
                    }
                    return existingTab;
                }
            }

            panelContentContainer.SuspendLayout();

            // Create new embedded RDP Session Panel with full container dimensions
            var sessionPanel = new RdpSessionPanel(conn)
            {
                Size = panelContentContainer.ClientSize,
                Dock = DockStyle.Fill,
                Visible = selectTab
            };

            panelContentContainer.Controls.Add(sessionPanel);
            if (selectTab)
            {
                panelSaved.Visible = false;
                foreach (Control ctrl in panelContentContainer.Controls)
                {
                    if (ctrl is RdpSessionPanel other && other != sessionPanel)
                    {
                        other.Visible = false;
                    }
                }
                sessionPanel.BringToFront();
            }

            // Add Tab in Chrome Tab Strip (Title is PC Name if set, otherwise IP)
            string displayName = !string.IsNullOrWhiteSpace(conn.Name) ? conn.Name.Trim() : conn.Host.Trim();
            var tabItem = tabStrip.AddTab(displayName, "🖥️", canClose: true, tag: sessionPanel);

            // Wire Close Request from inside the session panel (e.g. from in-tab close button)
            sessionPanel.OnCloseRequested += () =>
            {
                if (this.InvokeRequired)
                {
                    this.BeginInvoke(new Action(() => CloseSessionTab(tabItem)));
                }
                else
                {
                    CloseSessionTab(tabItem);
                }
            };

            // Select this new tab if requested
            if (selectTab)
            {
                tabStrip.SelectTab(tabItem);
            }

            panelContentContainer.ResumeLayout(true);

            // Force immediate paint of the new tab and clean dark session panel so no cropped remnants exist
            panelContentContainer.Refresh();
            this.Update();

            // Asynchronously start connection so that the UI transition finishes 100% cleanly first
            this.BeginInvoke(new Action(() =>
            {
                sessionPanel.StartConnection();
                _store.UpdateLastConnected(conn.Id);
                if (refreshGrid)
                {
                    LoadSavedConnections();
                }
            }));

            return tabItem;
        }

        private void CloseSessionTab(ChromeTabItem tab)
        {
            if (tab == null || !tab.CanClose) return;
            if (_isClosingTab) return;
            _isClosingTab = true;

            try
            {
                if (tab.Tag is RdpSessionPanel panel)
                {
                    // Unhook close callback first to prevent any recursion
                    panel.OnCloseRequested = null;
                    panel.SafeDisconnect();

                    panelContentContainer.Controls.Remove(panel);
                    panel.Dispose();
                    tab.Tag = null;
                }

                tabStrip.RemoveTab(tab);

                // Make sure remaining active tab or home is visible
                var currentActive = tabStrip.ActiveTab;
                if (currentActive != null && currentActive.Tag is RdpSessionPanel activePanel)
                {
                    panelSaved.Visible = false;
                    activePanel.Visible = true;
                    activePanel.BringToFront();
                }
                else
                {
                    panelSaved.Visible = true;
                    panelSaved.BringToFront();
                }
            }
            catch { }
            finally
            {
                _isClosingTab = false;
            }
        }

        #endregion

        #region Saved PCs Management

        private void LoadSavedConnections()
        {
            try
            {
                _allSaved = _store.Load();
                PopulateSavedGrid();
            }
            catch { }
        }

        private void PopulateSavedGrid()
        {
            string prevSelectedId = _selectedSaved?.Id;
            int prevScroll = -1;
            try { prevScroll = dgvSaved.FirstDisplayedScrollingRowIndex; } catch { }

            dgvSaved.SuspendLayout();
            try
            {
                dgvSaved.Rows.Clear();
                int rowToSelect = -1;

                for (int i = 0; i < _allSaved.Count; i++)
                {
                    var item = _allSaved[i];
                    int rowIndex = dgvSaved.Rows.Add(
                        "",
                        item.Name,
                        item.Host,
                        string.IsNullOrWhiteSpace(item.Username) ? "-" : item.Username,
                        item.DisplayQuality,
                        item.DisplayLastConnected
                    );

                    dgvSaved.Rows[rowIndex].Tag = item;

                    if (!string.IsNullOrEmpty(prevSelectedId) && item.Id == prevSelectedId)
                    {
                        rowToSelect = rowIndex;
                    }
                }

                if (rowToSelect >= 0 && rowToSelect < dgvSaved.Rows.Count)
                {
                    try { dgvSaved.CurrentCell = dgvSaved.Rows[rowToSelect].Cells[1]; } catch { }
                    dgvSaved.ClearSelection();
                    dgvSaved.Rows[rowToSelect].Selected = true;
                }

                // Restore previous scroll position so list does not jump to the top
                if (prevScroll >= 0 && prevScroll < dgvSaved.Rows.Count)
                {
                    try { dgvSaved.FirstDisplayedScrollingRowIndex = prevScroll; } catch { }
                }
            }
            finally
            {
                dgvSaved.ResumeLayout();
            }

            UpdateSelectionState();
        }

        private void UpdateSelectionState()
        {
            if (dgvSaved.SelectedRows.Count > 0 && dgvSaved.SelectedRows[0].Tag is SavedConnection conn)
            {
                _selectedSaved = conn;
            }
            else
            {
                _selectedSaved = null;
            }
        }

        private void dgvSaved_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSaved.Rows.Count)
            {
                int col = e.ColumnIndex >= 0 ? e.ColumnIndex : 1;
                if (dgvSaved.Columns.Count > col)
                {
                    try { dgvSaved.CurrentCell = dgvSaved.Rows[e.RowIndex].Cells[col]; } catch { }
                }

                dgvSaved.ClearSelection();
                dgvSaved.Rows[e.RowIndex].Selected = true;
                UpdateSelectionState();

                if (e.Button == MouseButtons.Right)
                {
                    contextMenuSaved.Show(dgvSaved, dgvSaved.PointToClient(Cursor.Position));
                }
            }
        }

        private void dgvSaved_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSaved.Rows.Count)
            {
                if (dgvSaved.Rows[e.RowIndex].Tag is SavedConnection conn)
                {
                    _selectedSaved = conn;
                    OpenConnectionInTab(conn);
                }
            }
        }

        private void dgvSaved_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectionState();
        }

        private void dgvSaved_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && _selectedSaved != null)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                OpenConnectionInTab(_selectedSaved);
            }
        }

        private void DgvSaved_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                e.PaintBackground(e.CellBounds, true);

                int iconSize = 16;
                int iconX = e.CellBounds.X + (e.CellBounds.Width - iconSize) / 2;
                int iconY = e.CellBounds.Y + (e.CellBounds.Height - iconSize) / 2;
                Rectangle iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);

                bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
                Color iconColor = isSelected ? Color.White : Color.FromArgb(210, 214, 220);

                ComputerIconHelper.DrawComputerIcon(e.Graphics, iconRect, iconColor);
                e.Handled = true;
            }
        }

        #endregion

        #region Actions & Omnibox Connect

        private void btnNavHome_Click(object sender, EventArgs e)
        {
            if (_homeTab != null)
            {
                tabStrip.SelectTab(_homeTab);
            }
        }

        private void btnNavRefresh_Click(object sender, EventArgs e)
        {
            LoadSavedConnections();
        }

        private void panelOmnibox_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (SolidBrush bgBrush = new SolidBrush(panelChromeToolbar.BackColor))
            {
                e.Graphics.FillRectangle(bgBrush, panelOmnibox.ClientRectangle);
            }

            Rectangle rect = new Rectangle(0, 0, panelOmnibox.Width - 1, panelOmnibox.Height - 1);
            int radius = 11;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
                path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
                path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();

                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(31, 31, 31)))
                {
                    e.Graphics.FillPath(fillBrush, path);
                }

                using (Pen borderPen = new Pen(Color.FromArgb(60, 64, 67), 1f))
                {
                    e.Graphics.DrawPath(borderPen, path);
                }
            }
        }

        private void btnConnectAll_Click(object sender, EventArgs e)
        {
            if (_allSaved == null || _allSaved.Count == 0)
            {
                MessageBox.Show("No saved remote computers found to connect.", "Connect All", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ChromeTabItem firstTab = null;

            // Connect all saved devices in separate tabs
            foreach (var conn in _allSaved)
            {
                var tab = OpenConnectionInTab(conn, selectTab: false, refreshGrid: false);
                if (firstTab == null && tab != null)
                {
                    firstTab = tab;
                }
            }

            LoadSavedConnections();

            // Select the first connected tab so user can monitor progress
            if (firstTab != null)
            {
                tabStrip.SelectTab(firstTab);
            }
        }

        private void btnNewConnection_Click(object sender, EventArgs e)
        {
            SavedConnection newConn = null;
            using (var dlg = new EditConnectionDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Connection != null)
                {
                    _store.AddOrUpdate(dlg.Connection);
                    newConn = dlg.Connection;
                }
            }

            this.Refresh();
            if (newConn != null)
            {
                LoadSavedConnections();
            }
        }

        private void btnQuickConnect_Click(object sender, EventArgs e)
        {
            string host = txtQuickConnect.Text.Trim();
            if (string.IsNullOrWhiteSpace(host) || host.Equals("Enter Computer Name or IP to connect...", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please enter a Computer Name or IP address to connect.", "Connect", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQuickConnect.Focus();
                return;
            }

            if (host.IndexOfAny(new[] { ' ', ';', '&', '|', '"', '\'', '`', '<', '>', '^' }) >= 0)
            {
                MessageBox.Show("Target Computer Name or IP contains invalid characters.", "Connect Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuickConnect.Focus();
                return;
            }

            var tempConn = new SavedConnection
            {
                Name = host,
                Host = host,
                Quality = ConnectionQuality.Low,
                SmartSizing = true
            };

            OpenConnectionInTab(tempConn);
        }

        private void txtQuickConnect_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnQuickConnect_Click(sender, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void txtQuickConnect_Enter(object sender, EventArgs e)
        {
            if (txtQuickConnect.Text == "Enter Computer Name or IP to connect...")
            {
                txtQuickConnect.Text = string.Empty;
                txtQuickConnect.ForeColor = Color.FromArgb(241, 243, 244);
            }
        }

        private void txtQuickConnect_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuickConnect.Text))
            {
                txtQuickConnect.Text = "Enter Computer Name or IP to connect...";
                txtQuickConnect.ForeColor = Color.FromArgb(154, 160, 166);
            }
        }

        private void menuItemConnect_Click(object sender, EventArgs e)
        {
            if (_selectedSaved != null)
            {
                OpenConnectionInTab(_selectedSaved);
            }
        }

        private void menuItemEdit_Click(object sender, EventArgs e)
        {
            if (_selectedSaved == null) return;

            using (var dlg = new EditConnectionDialog(_selectedSaved))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Connection != null)
                {
                    _store.AddOrUpdate(dlg.Connection);
                    LoadSavedConnections();
                }
            }
        }

        private void menuItemDuplicate_Click(object sender, EventArgs e)
        {
            if (_selectedSaved == null) return;

            var copy = new SavedConnection
            {
                Name = $"Copy of {_selectedSaved.Name}",
                Host = _selectedSaved.Host,
                Username = _selectedSaved.Username,
                EncryptedPassword = _selectedSaved.EncryptedPassword,
                Mode = _selectedSaved.Mode,
                Quality = _selectedSaved.Quality,
                SmartSizing = _selectedSaved.SmartSizing,
                RedirectClipboard = _selectedSaved.RedirectClipboard,
                RedirectDrives = _selectedSaved.RedirectDrives,
                RedirectPrinters = _selectedSaved.RedirectPrinters,
                RedirectPorts = _selectedSaved.RedirectPorts,
                RedirectSmartCards = _selectedSaved.RedirectSmartCards,
                Notes = _selectedSaved.Notes
            };

            _store.AddOrUpdate(copy);
            LoadSavedConnections();
        }

        private void menuItemDelete_Click(object sender, EventArgs e)
        {
            if (_selectedSaved == null) return;

            var confirm = MessageBox.Show(
                $"Delete saved PC '{_selectedSaved.Name}' ({_selectedSaved.Host})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                _store.Delete(_selectedSaved.Id);
                _selectedSaved = null;
                LoadSavedConnections();
            }
        }

        private void menuItemCopyPassword_Click(object sender, EventArgs e)
        {
            if (_selectedSaved == null) return;
            CredentialEncryptor.CopyPasswordToClipboardWithAutoClear(this, _selectedSaved.Name, _selectedSaved.Password, 20);
        }

        #region Full Screen Management (Shift + Escape to exit)

        private bool _isFullScreen = false;
        private bool _fullScreenShowTabs = true;
        private bool _fullScreenKeepTaskbar = false;
        private FormBorderStyle _prevBorderStyle;
        private FormWindowState _prevWindowState;
        private Rectangle _prevBounds;

        public bool IsFullScreen => _isFullScreen;

        private void TabStrip_FullScreenToggleRequested()
        {
            ToggleFullScreen();
        }

        private void TabStrip_MinimizeRequested()
        {
            this.WindowState = FormWindowState.Minimized;
        }

        public void ToggleFullScreen()
        {
            if (_isFullScreen)
            {
                ExitFullScreen();
            }
            else
            {
                using (var dlg = new FullScreenOptionsDialog())
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        EnterFullScreen(dlg.ShowTabs, dlg.KeepTaskbar);
                    }
                }
            }
        }

        public void EnterFullScreen(bool showTabs = true, bool keepTaskbar = false)
        {
            if (_isFullScreen) return;

            _prevBorderStyle = this.FormBorderStyle;
            _prevWindowState = this.WindowState;
            _prevBounds = this.Bounds;
            _fullScreenShowTabs = showTabs;
            _fullScreenKeepTaskbar = keepTaskbar;

            this.SuspendLayout();
            try
            {
                _isFullScreen = true;
                tabStrip.IsFullScreen = true;
                tabStrip.Visible = showTabs;

                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Normal;

                var targetScreen = Screen.FromControl(this) ?? Screen.PrimaryScreen;
                Rectangle targetBounds = keepTaskbar ? targetScreen.WorkingArea : targetScreen.Bounds;
                this.Bounds = targetBounds;

                RegisterFsHotkey();
            }
            finally
            {
                this.ResumeLayout(true);
                tabStrip.Invalidate();
            }
        }

        public void ExitFullScreen()
        {
            if (!_isFullScreen) return;

            this.SuspendLayout();
            try
            {
                _isFullScreen = false;
                _fullScreenKeepTaskbar = false;
                tabStrip.IsFullScreen = false;
                tabStrip.Visible = true;

                this.FormBorderStyle = _prevBorderStyle != FormBorderStyle.None ? _prevBorderStyle : FormBorderStyle.Sizable;
                this.WindowState = _prevWindowState;
                if (_prevWindowState == FormWindowState.Normal)
                {
                    this.Bounds = _prevBounds;
                }

                UnregisterFsHotkey();
            }
            finally
            {
                this.ResumeLayout(true);
                tabStrip.Invalidate();
            }
        }

        public void EnsureFullScreenBounds()
        {
            if (!_isFullScreen || this.WindowState == FormWindowState.Minimized) return;

            this.SuspendLayout();
            try
            {
                if (this.FormBorderStyle != FormBorderStyle.None)
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                }

                if (this.WindowState != FormWindowState.Normal)
                {
                    this.WindowState = FormWindowState.Normal;
                }

                tabStrip.IsFullScreen = true;
                tabStrip.Visible = _fullScreenShowTabs;

                var targetScreen = Screen.FromControl(this) ?? Screen.PrimaryScreen;
                Rectangle targetBounds = _fullScreenKeepTaskbar ? targetScreen.WorkingArea : targetScreen.Bounds;

                if (this.Bounds != targetBounds)
                {
                    this.Bounds = targetBounds;
                }

                SetWindowPos(this.Handle, HWND_TOP, targetBounds.X, targetBounds.Y, targetBounds.Width, targetBounds.Height, SWP_SHOWWINDOW | SWP_FRAMECHANGED);

                this.BringToFront();
            }
            catch { }
            finally
            {
                this.ResumeLayout(true);
                tabStrip?.Invalidate();
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (_isFullScreen && this.WindowState != FormWindowState.Minimized)
            {
                EnsureFullScreenBounds();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_isFullScreen && this.WindowState != FormWindowState.Minimized)
            {
                EnsureFullScreenBounds();
            }
        }

        #endregion

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_isFullScreen && (keyData == (Keys.Shift | Keys.Escape) || keyData == Keys.Escape))
            {
                ExitFullScreen();
                return true;
            }

            if (keyData == (Keys.Control | Keys.Shift | Keys.P))
            {
                if (HandleCtrlShiftP())
                {
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterGlobalShortcut();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnregisterFsHotkey();
            UnregisterGlobalShortcut();
            base.OnHandleDestroyed(e);
        }

        private void RegisterGlobalShortcut()
        {
            if (!_hotkeyRegistered && this.IsHandleCreated)
            {
                try
                {
                    _hotkeyRegistered = RegisterHotKey(this.Handle, HOTKEY_ID_PASTE, MOD_CONTROL | MOD_SHIFT, (uint)Keys.P);
                }
                catch { }
            }
        }

        private void UnregisterGlobalShortcut()
        {
            if (_hotkeyRegistered)
            {
                try
                {
                    UnregisterHotKey(this.Handle, HOTKEY_ID_PASTE);
                }
                catch { }
                _hotkeyRegistered = false;
            }
        }

        private void RegisterFsHotkey()
        {
            if (!_hotkeyFsRegistered && this.IsHandleCreated)
            {
                try
                {
                    _hotkeyFsRegistered = RegisterHotKey(this.Handle, HOTKEY_ID_EXIT_FULLSCREEN, MOD_SHIFT, (uint)Keys.Escape);
                }
                catch { }
            }
        }

        private void UnregisterFsHotkey()
        {
            if (_hotkeyFsRegistered)
            {
                try
                {
                    UnregisterHotKey(this.Handle, HOTKEY_ID_EXIT_FULLSCREEN);
                }
                catch { }
                _hotkeyFsRegistered = false;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND)
            {
                int cmd = (int)m.WParam & 0xFFF0;
                if (_isFullScreen && (cmd == SC_RESTORE || cmd == SC_MAXIMIZE))
                {
                    base.WndProc(ref m);
                    this.BeginInvoke(new Action(() =>
                    {
                        EnsureFullScreenBounds();
                    }));
                    return;
                }
            }

            if (m.Msg == WM_HOTKEY)
            {
                int hotkeyId = (int)m.WParam;
                if (hotkeyId == HOTKEY_ID_PASTE)
                {
                    if (IsForegroundOurs())
                    {
                        HandleCtrlShiftP();
                        return;
                    }
                }
                else if (hotkeyId == HOTKEY_ID_EXIT_FULLSCREEN)
                {
                    if (_isFullScreen)
                    {
                        ExitFullScreen();
                        return;
                    }
                }
            }
            base.WndProc(ref m);
        }

        private bool IsForegroundOurs()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero) return false;
            if (fg == this.Handle || IsChild(this.Handle, fg)) return true;
            try
            {
                GetWindowThreadProcessId(fg, out uint pid);
                return pid == (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            }
            catch
            {
                return false;
            }
        }

        public bool HandleCtrlShiftP()
        {
            var activeTab = tabStrip?.ActiveTab;
            if (activeTab != null && activeTab.Tag is RdpSessionPanel sessionPanel)
            {
                sessionPanel.PastePassword();
                return true;
            }
            return false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                int activeCount = 0;
                int totalSessions = 0;
                foreach (Control ctrl in panelContentContainer.Controls)
                {
                    if (ctrl is RdpSessionPanel panel)
                    {
                        totalSessions++;
                        if (panel.IsConnected)
                        {
                            activeCount++;
                        }
                    }
                }

                string message;
                if (activeCount > 0)
                {
                    message = activeCount == 1
                        ? "A remote PC is currently connected.\n\nAre you sure you want to disconnect and exit RDP Shadow?"
                        : $"There are {activeCount} remote PCs currently connected.\n\nAre you sure you want to disconnect all sessions and exit RDP Shadow?";
                }
                else if (totalSessions > 0)
                {
                    message = "There are open remote session tabs.\n\nAre you sure you want to exit RDP Shadow?";
                }
                else
                {
                    message = "Are you sure you want to exit RDP Shadow?";
                }

                var confirm = MessageBox.Show(
                    this,
                    message,
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2
                );

                if (confirm != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            try
            {
                UnregisterGlobalShortcut();
                _tabFeedbackToolTip?.Dispose();
                contextMenuTab?.Dispose();

                if (_shortcutFilter != null)
                {
                    Application.RemoveMessageFilter(_shortcutFilter);
                    _shortcutFilter = null;
                }

                foreach (Control ctrl in panelContentContainer.Controls)
                {
                    if (ctrl is RdpSessionPanel panel)
                    {
                        panel.SafeDisconnect();
                    }
                }
            }
            catch { }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            try
            {
                foreach (Control ctrl in panelContentContainer.Controls)
                {
                    if (ctrl is RdpSessionPanel panel)
                    {
                        try { panel.Dispose(); } catch { }
                    }
                }
            }
            catch { }

            // Ensure complete and clean process exit so no background COM threads linger in RAM
            Environment.Exit(0);
        }

        #endregion
    }

    /// <summary>
    /// Global message filter to capture Ctrl+Shift+P even when the native ActiveX RDP control has active focus.
    /// </summary>
    public class ShortcutMessageFilter : IMessageFilter
    {
        private readonly MainForm _form;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        public ShortcutMessageFilter(MainForm form)
        {
            _form = form;
        }

        public bool PreFilterMessage(ref Message m)
        {
            const int WM_KEYDOWN = 0x0100;
            const int WM_SYSKEYDOWN = 0x0104;

            if (m.Msg == WM_KEYDOWN || m.Msg == WM_SYSKEYDOWN)
            {
                Keys key = (Keys)(int)m.WParam & Keys.KeyCode;
                if (key == Keys.Escape && _form.IsFullScreen)
                {
                    _form.ExitFullScreen();
                    return true;
                }

                if (key == Keys.P)
                {
                    bool ctrlDown = (Control.ModifierKeys & Keys.Control) == Keys.Control || GetAsyncKeyState(0x11) < 0;
                    bool shiftDown = (Control.ModifierKeys & Keys.Shift) == Keys.Shift || GetAsyncKeyState(0x10) < 0;
                    if (ctrlDown && shiftDown)
                    {
                        if (_form.HandleCtrlShiftP())
                        {
                            return true; // Key combination handled
                        }
                    }
                }
            }
            return false;
        }
    }
}
