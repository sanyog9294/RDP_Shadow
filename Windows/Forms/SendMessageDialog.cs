using System;
using System.Windows.Forms;
using RDPShadow.Models;

namespace RDPShadow.Forms
{
    public partial class SendMessageDialog : Form
    {
        public string MessageTitle => txtTitle.Text.Trim();
        public string MessageBody => txtMessage.Text.Trim();
        public int TimeoutSeconds => (int)numTimeout.Value;

        public SendMessageDialog(RemoteSession session)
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
            try { this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            if (session != null)
            {
                lblTargetInfo.Text = $"Target: {session.ServerHost} | Session: #{session.SessionId} ({session.FullUserName})";
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Please enter a message to send.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMessage.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
