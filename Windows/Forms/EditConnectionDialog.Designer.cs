namespace RDPShadow.Forms
{
    partial class EditConnectionDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblQuality = new System.Windows.Forms.Label();
            this.cmbQuality = new System.Windows.Forms.ComboBox();
            this.chkSmartSizing = new System.Windows.Forms.CheckBox();
            this.chkRedirectClipboard = new System.Windows.Forms.CheckBox();
            this.chkRedirectDrives = new System.Windows.Forms.CheckBox();
            this.chkRedirectPrinters = new System.Windows.Forms.CheckBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.panelHeader.Controls.Add(this.lblHeaderSubtitle);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(460, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(16, 11);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(193, 21);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Remote PC Connection";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(175)))), ((int)(((byte)(195)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(17, 34);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(296, 13);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Credentials are encrypted securely using Windows DPAPI";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.lblName.Location = new System.Drawing.Point(22, 75);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(147, 15);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Computer Name / Label:";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtName.Location = new System.Drawing.Point(25, 93);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(410, 24);
            this.txtName.TabIndex = 2;
            // 
            // lblHost
            // 
            this.lblHost.AutoSize = true;
            this.lblHost.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.lblHost.Location = new System.Drawing.Point(22, 128);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(155, 15);
            this.lblHost.TabIndex = 3;
            this.lblHost.Text = "Computer IP / Hostname:";
            // 
            // txtHost
            // 
            this.txtHost.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHost.Location = new System.Drawing.Point(25, 146);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(410, 24);
            this.txtHost.TabIndex = 4;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(75)))), ((int)(((byte)(85)))));
            this.lblUsername.Location = new System.Drawing.Point(22, 180);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(63, 15);
            this.lblUsername.TabIndex = 5;
            this.lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.Location = new System.Drawing.Point(25, 198);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(195, 24);
            this.txtUsername.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(75)))), ((int)(((byte)(85)))));
            this.lblPassword.Location = new System.Drawing.Point(237, 180);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(117, 15);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password (Encrypted):";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(240, 198);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(195, 24);
            this.txtPassword.TabIndex = 8;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblQuality
            // 
            this.lblQuality.AutoSize = true;
            this.lblQuality.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(75)))), ((int)(((byte)(85)))));
            this.lblQuality.Location = new System.Drawing.Point(22, 234);
            this.lblQuality.Name = "lblQuality";
            this.lblQuality.Size = new System.Drawing.Size(107, 15);
            this.lblQuality.TabIndex = 9;
            this.lblQuality.Text = "Streaming Quality:";
            // 
            // cmbQuality
            // 
            this.cmbQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuality.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbQuality.FormattingEnabled = true;
            this.cmbQuality.Items.AddRange(new object[] {
            "Low Quality (Fast, Zero-Hang, 16-bit)",
            "Medium Quality (24-bit)",
            "High Quality (32-bit)"});
            this.cmbQuality.Location = new System.Drawing.Point(25, 252);
            this.cmbQuality.Name = "cmbQuality";
            this.cmbQuality.Size = new System.Drawing.Size(410, 24);
            this.cmbQuality.TabIndex = 10;
            // 
            // chkSmartSizing
            // 
            this.chkSmartSizing.AutoSize = true;
            this.chkSmartSizing.Checked = true;
            this.chkSmartSizing.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSmartSizing.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.chkSmartSizing.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.chkSmartSizing.Location = new System.Drawing.Point(25, 284);
            this.chkSmartSizing.Name = "chkSmartSizing";
            this.chkSmartSizing.Size = new System.Drawing.Size(342, 19);
            this.chkSmartSizing.TabIndex = 11;
            this.chkSmartSizing.Text = "Fit Remote Screen to Window Resolution (Smart Sizing)";
            this.chkSmartSizing.UseVisualStyleBackColor = true;
            // 
            // chkRedirectClipboard
            // 
            this.chkRedirectClipboard.AutoSize = true;
            this.chkRedirectClipboard.Checked = true;
            this.chkRedirectClipboard.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRedirectClipboard.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.chkRedirectClipboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.chkRedirectClipboard.Location = new System.Drawing.Point(25, 306);
            this.chkRedirectClipboard.Name = "chkRedirectClipboard";
            this.chkRedirectClipboard.Size = new System.Drawing.Size(326, 19);
            this.chkRedirectClipboard.TabIndex = 12;
            this.chkRedirectClipboard.Text = "Enable Clipboard Copy-Paste (Text, URLs, Tokens)";
            this.chkRedirectClipboard.UseVisualStyleBackColor = true;
            // 
            // chkRedirectDrives
            // 
            this.chkRedirectDrives.AutoSize = true;
            this.chkRedirectDrives.Checked = false;
            this.chkRedirectDrives.CheckState = System.Windows.Forms.CheckState.Unchecked;
            this.chkRedirectDrives.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkRedirectDrives.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(75)))), ((int)(((byte)(85)))));
            this.chkRedirectDrives.Location = new System.Drawing.Point(25, 328);
            this.chkRedirectDrives.Name = "chkRedirectDrives";
            this.chkRedirectDrives.Size = new System.Drawing.Size(343, 19);
            this.chkRedirectDrives.TabIndex = 13;
            this.chkRedirectDrives.Text = "Redirect Local Drives (Mount C:, D: on Remote Computer)";
            this.chkRedirectDrives.UseVisualStyleBackColor = true;
            // 
            // chkRedirectPrinters
            // 
            this.chkRedirectPrinters.AutoSize = true;
            this.chkRedirectPrinters.Checked = false;
            this.chkRedirectPrinters.CheckState = System.Windows.Forms.CheckState.Unchecked;
            this.chkRedirectPrinters.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkRedirectPrinters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(75)))), ((int)(((byte)(85)))));
            this.chkRedirectPrinters.Location = new System.Drawing.Point(25, 350);
            this.chkRedirectPrinters.Name = "chkRedirectPrinters";
            this.chkRedirectPrinters.Size = new System.Drawing.Size(315, 19);
            this.chkRedirectPrinters.TabIndex = 14;
            this.chkRedirectPrinters.Text = "Redirect Local Printers && Peripheral Devices (COM/Ports)";
            this.chkRedirectPrinters.UseVisualStyleBackColor = true;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(75)))), ((int)(((byte)(85)))));
            this.lblNotes.Location = new System.Drawing.Point(22, 375);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(95, 15);
            this.lblNotes.TabIndex = 15;
            this.lblNotes.Text = "Notes / Remarks:";
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotes.Location = new System.Drawing.Point(25, 393);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(410, 36);
            this.txtNotes.TabIndex = 16;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(245, 442);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 32);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "Save PC";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.btnCancel.Location = new System.Drawing.Point(353, 442);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 32);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // EditConnectionDialog
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(460, 488);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.chkRedirectPrinters);
            this.Controls.Add(this.chkRedirectDrives);
            this.Controls.Add(this.chkRedirectClipboard);
            this.Controls.Add(this.chkSmartSizing);
            this.Controls.Add(this.cmbQuality);
            this.Controls.Add(this.lblQuality);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtHost);
            this.Controls.Add(this.lblHost);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditConnectionDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Remote PC Connection";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.ComboBox cmbQuality;
        private System.Windows.Forms.CheckBox chkSmartSizing;
        private System.Windows.Forms.CheckBox chkRedirectClipboard;
        private System.Windows.Forms.CheckBox chkRedirectDrives;
        private System.Windows.Forms.CheckBox chkRedirectPrinters;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
