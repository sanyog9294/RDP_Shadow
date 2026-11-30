using System;
using System.Drawing;
using System.Windows.Forms;
using RDPShadow.Models;

namespace RDPShadow.Forms
{
    public partial class EditConnectionDialog : Form
    {
        public SavedConnection Connection { get; private set; }

        public EditConnectionDialog(SavedConnection existing = null)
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
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            if (existing != null)
            {
                Connection = new SavedConnection
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    Host = existing.Host,
                    Username = existing.Username,
                    EncryptedPassword = existing.EncryptedPassword,
                    Mode = existing.Mode,
                    Quality = existing.Quality,
                    SmartSizing = existing.SmartSizing,
                    AlwaysTrustCertificate = existing.AlwaysTrustCertificate,
                    RedirectClipboard = existing.RedirectClipboard,
                    RedirectDrives = existing.RedirectDrives,
                    RedirectPrinters = existing.RedirectPrinters,
                    LastConnected = existing.LastConnected,
                    Notes = existing.Notes
                };

                lblHeaderTitle.Text = "Edit Remote PC Connection";
                txtName.Text = existing.Name;
                txtHost.Text = existing.Host;
                txtUsername.Text = existing.Username;
                txtPassword.Text = existing.Password; // Decrypted for display/edit
                chkSmartSizing.Checked = existing.SmartSizing;
                chkRedirectClipboard.Checked = existing.RedirectClipboard;
                chkRedirectDrives.Checked = existing.RedirectDrives;
                chkRedirectPrinters.Checked = existing.RedirectPrinters;
                txtNotes.Text = existing.Notes;

                switch (existing.Quality)
                {
                    case ConnectionQuality.Low:
                        cmbQuality.SelectedIndex = 0;
                        break;
                    case ConnectionQuality.Medium:
                        cmbQuality.SelectedIndex = 1;
                        break;
                    case ConnectionQuality.High:
                        cmbQuality.SelectedIndex = 2;
                        break;
                    default:
                        cmbQuality.SelectedIndex = 0;
                        break;
                }
            }
            else
            {
                Connection = new SavedConnection();
                lblHeaderTitle.Text = "Add New Remote PC";
                cmbQuality.SelectedIndex = 0; // Default to Low Quality for fast/smooth performance
                chkSmartSizing.Checked = true;
                chkRedirectClipboard.Checked = true;  // Default: Clipboard enabled
                chkRedirectDrives.Checked = false;    // Default: Drives disabled (NO drives listed on remote PC)
                chkRedirectPrinters.Checked = false;  // Default: Disabled
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            if (string.IsNullOrWhiteSpace(host))
            {
                MessageBox.Show("Please enter a valid Computer Name or IP Address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return;
            }

            if (host.IndexOfAny(new[] { ' ', ';', '&', '|', '"', '\'', '`', '<', '>', '^' }) >= 0)
            {
                MessageBox.Show("Computer Name or IP Address cannot contain spaces or special characters (;, &, |, quotes).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return;
            }

            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                name = host;
            }

            Connection.Name = name;
            Connection.Host = host;
            Connection.Username = txtUsername.Text.Trim();

            // Encrypt and save password
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                Connection.Password = txtPassword.Text;
            }
            else
            {
                Connection.EncryptedPassword = string.Empty;
            }

            Connection.SmartSizing = chkSmartSizing.Checked;
            Connection.RedirectClipboard = chkRedirectClipboard.Checked;
            Connection.RedirectDrives = chkRedirectDrives.Checked;
            Connection.RedirectPrinters = chkRedirectPrinters.Checked;
            Connection.Notes = txtNotes.Text.Trim();

            switch (cmbQuality.SelectedIndex)
            {
                case 0:
                    Connection.Quality = ConnectionQuality.Low;
                    break;
                case 1:
                    Connection.Quality = ConnectionQuality.Medium;
                    break;
                case 2:
                    Connection.Quality = ConnectionQuality.High;
                    break;
                default:
                    Connection.Quality = ConnectionQuality.Low;
                    break;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
