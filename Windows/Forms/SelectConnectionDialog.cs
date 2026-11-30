using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RDPShadow.Controls;
using RDPShadow.Models;
using RDPShadow.Services;

namespace RDPShadow.Forms
{
    public partial class SelectConnectionDialog : Form
    {
        private readonly ConnectionStoreService _store;
        private List<SavedConnection> _allConnections = new List<SavedConnection>();
        public SavedConnection SelectedConnection { get; private set; }

        public SelectConnectionDialog(ConnectionStoreService store)
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );
            this.DoubleBuffered = true;

            _store = store;
            InitializeComponent();
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            dgvDevices.CellPainting += DgvDevices_CellPainting;
            dgvDevices.CellMouseDown += DgvDevices_CellMouseDown;

            InitializeDeviceContextMenu();
            LoadConnections();
        }

        private ContextMenuStrip _contextMenuDevices;
        private ToolStripMenuItem _menuItemConnect;
        private ToolStripMenuItem _menuItemCopyPassword;
        private ToolStripMenuItem _menuItemEdit;

        private void InitializeDeviceContextMenu()
        {
            if (this.components == null)
            {
                this.components = new System.ComponentModel.Container();
            }
            _contextMenuDevices = new ContextMenuStrip(this.components);
            _contextMenuDevices.Font = new Font("Segoe UI", 9F);

            _menuItemConnect = new ToolStripMenuItem("🔗 Connect");
            _menuItemConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _menuItemConnect.Click += (s, e) =>
            {
                if (SelectedConnection != null)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };

            _menuItemCopyPassword = new ToolStripMenuItem("📋 Copy Password to Clipboard");
            _menuItemCopyPassword.Click += (s, e) =>
            {
                if (SelectedConnection != null)
                {
                    CredentialEncryptor.CopyPasswordToClipboardWithAutoClear(this, SelectedConnection.Name, SelectedConnection.Password, 20);
                }
            };

            var sep = new ToolStripSeparator();

            _menuItemEdit = new ToolStripMenuItem("✏️ Edit PC...");
            _menuItemEdit.Click += (s, e) =>
            {
                if (SelectedConnection == null) return;
                using (var dlg = new EditConnectionDialog(SelectedConnection))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Connection != null)
                    {
                        _store.AddOrUpdate(dlg.Connection);
                        LoadConnections(dlg.Connection.Id);
                    }
                }
            };

            _contextMenuDevices.Items.Add(_menuItemConnect);
            _contextMenuDevices.Items.Add(_menuItemCopyPassword);
            _contextMenuDevices.Items.Add(sep);
            _contextMenuDevices.Items.Add(_menuItemEdit);
        }

        private void DgvDevices_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDevices.Rows.Count)
            {
                int col = e.ColumnIndex >= 0 ? e.ColumnIndex : 1;
                if (dgvDevices.Columns.Count > col)
                {
                    try { dgvDevices.CurrentCell = dgvDevices.Rows[e.RowIndex].Cells[col]; } catch { }
                }

                dgvDevices.ClearSelection();
                dgvDevices.Rows[e.RowIndex].Selected = true;
                UpdateSelection();

                if (e.Button == MouseButtons.Right)
                {
                    bool hasPwd = SelectedConnection != null && !string.IsNullOrEmpty(SelectedConnection.Password);
                    _menuItemCopyPassword.Enabled = true;
                    _menuItemCopyPassword.Text = hasPwd ? "📋 Copy Password to Clipboard" : "📋 No Password Saved";

                    _contextMenuDevices.Show(dgvDevices, dgvDevices.PointToClient(Cursor.Position));
                }
            }
        }

        private void LoadConnections(string selectId = null)
        {
            try
            {
                _allConnections = _store.Load();
                PopulateGrid(_allConnections, selectId);
            }
            catch { }
        }

        private void PopulateGrid(List<SavedConnection> list, string selectId = null)
        {
            int prevScroll = -1;
            try { prevScroll = dgvDevices.FirstDisplayedScrollingRowIndex; } catch { }

            dgvDevices.SuspendLayout();
            try
            {
                dgvDevices.Rows.Clear();
                int selectedIndex = -1;

                for (int i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    int rowIndex = dgvDevices.Rows.Add(
                        "",
                        item.Name,
                        item.Host,
                        string.IsNullOrWhiteSpace(item.Username) ? "-" : item.Username,
                        item.DisplayQuality,
                        item.DisplayLastConnected
                    );

                    dgvDevices.Rows[rowIndex].Tag = item;

                    if (!string.IsNullOrEmpty(selectId) && item.Id == selectId)
                    {
                        selectedIndex = rowIndex;
                    }
                }

                if (selectedIndex >= 0 && selectedIndex < dgvDevices.Rows.Count)
                {
                    try { dgvDevices.CurrentCell = dgvDevices.Rows[selectedIndex].Cells[1]; } catch { }
                    dgvDevices.ClearSelection();
                    dgvDevices.Rows[selectedIndex].Selected = true;
                }
                else if (dgvDevices.Rows.Count > 0 && prevScroll < 0)
                {
                    try { dgvDevices.CurrentCell = dgvDevices.Rows[0].Cells[1]; } catch { }
                    dgvDevices.ClearSelection();
                    dgvDevices.Rows[0].Selected = true;
                }

                // Restore previous scroll position so the list does not jump to the top
                if (prevScroll >= 0 && prevScroll < dgvDevices.Rows.Count)
                {
                    try { dgvDevices.FirstDisplayedScrollingRowIndex = prevScroll; } catch { }
                }
            }
            finally
            {
                dgvDevices.ResumeLayout();
            }

            UpdateSelection();
        }

        private void UpdateSelection()
        {
            if (dgvDevices.SelectedRows.Count > 0 && dgvDevices.SelectedRows[0].Tag is SavedConnection conn)
            {
                SelectedConnection = conn;
                btnConnect.Enabled = true;
            }
            else
            {
                SelectedConnection = null;
                btnConnect.Enabled = false;
            }
        }

        private void dgvDevices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDevices.Rows.Count)
            {
                if (dgvDevices.Rows[e.RowIndex].Tag is SavedConnection conn)
                {
                    SelectedConnection = conn;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void dgvDevices_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && SelectedConnection != null)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            UpdateSelection();
            if (SelectedConnection != null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnAddPc_Click(object sender, EventArgs e)
        {
            using (var dlg = new EditConnectionDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Connection != null)
                {
                    _store.AddOrUpdate(dlg.Connection);
                    LoadConnections(dlg.Connection.Id);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query) || query == "Search by name or IP...")
            {
                PopulateGrid(_allConnections, SelectedConnection?.Id);
                return;
            }

            var filtered = _allConnections.Where(c =>
                (!string.IsNullOrEmpty(c.Name) && c.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (!string.IsNullOrEmpty(c.Host) && c.Host.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (!string.IsNullOrEmpty(c.Username) && c.Username.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();

            PopulateGrid(filtered, SelectedConnection?.Id);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search by name or IP...")
            {
                txtSearch.Text = string.Empty;
                txtSearch.ForeColor = Color.FromArgb(241, 243, 244);
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search by name or IP...";
                txtSearch.ForeColor = Color.FromArgb(154, 160, 166);
            }
        }

        private void DgvDevices_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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
    }
}
