namespace RDPShadow.Forms
{
    partial class GpoHelperDialog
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.groupLocalMachine = new System.Windows.Forms.GroupBox();
            this.lblLocalStatus = new System.Windows.Forms.Label();
            this.btnSetFullControlNoConsent = new System.Windows.Forms.Button();
            this.btnSetFullControlWithConsent = new System.Windows.Forms.Button();
            this.groupRemoteTargets = new System.Windows.Forms.GroupBox();
            this.lblRemoteScriptDesc = new System.Windows.Forms.Label();
            this.txtScriptPreview = new System.Windows.Forms.TextBox();
            this.btnCopyScript = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupLocalMachine.SuspendLayout();
            this.groupRemoteTargets.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 54);
            this.lblHeaderTitle.Location = new System.Drawing.Point(16, 16);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(325, 21);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "RDP Shadowing Group Policy & Setup Guide";
            // 
            // lblExplanation
            // 
            this.lblExplanation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblExplanation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExplanation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(79)))), ((int)(((byte)(96)))));
            this.lblExplanation.Location = new System.Drawing.Point(17, 45);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(560, 48);
            this.lblExplanation.TabIndex = 1;
            this.lblExplanation.Text = "In Windows 10/11 and Windows Server, RDP Session Shadowing requires the \"Set rules for remote control of Remote Desktop Services user sessions\" policy to be configured on the host machine.";
            // 
            // groupLocalMachine
            // 
            this.groupLocalMachine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupLocalMachine.Controls.Add(this.btnSetFullControlWithConsent);
            this.groupLocalMachine.Controls.Add(this.btnSetFullControlNoConsent);
            this.groupLocalMachine.Controls.Add(this.lblLocalStatus);
            this.groupLocalMachine.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupLocalMachine.Location = new System.Drawing.Point(20, 100);
            this.groupLocalMachine.Name = "groupLocalMachine";
            this.groupLocalMachine.Size = new System.Drawing.Size(557, 120);
            this.groupLocalMachine.TabIndex = 2;
            this.groupLocalMachine.TabStop = false;
            this.groupLocalMachine.Text = "Local Machine Configuration";
            // 
            // lblLocalStatus
            // 
            this.lblLocalStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLocalStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLocalStatus.Location = new System.Drawing.Point(15, 25);
            this.lblLocalStatus.Name = "lblLocalStatus";
            this.lblLocalStatus.Size = new System.Drawing.Size(526, 38);
            this.lblLocalStatus.TabIndex = 0;
            this.lblLocalStatus.Text = "Checking local shadow policy...";
            // 
            // btnSetFullControlNoConsent
            // 
            this.btnSetFullControlNoConsent.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSetFullControlNoConsent.FlatAppearance.BorderSize = 0;
            this.btnSetFullControlNoConsent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetFullControlNoConsent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnSetFullControlNoConsent.ForeColor = System.Drawing.Color.White;
            this.btnSetFullControlNoConsent.Location = new System.Drawing.Point(18, 72);
            this.btnSetFullControlNoConsent.Name = "btnSetFullControlNoConsent";
            this.btnSetFullControlNoConsent.Size = new System.Drawing.Size(240, 32);
            this.btnSetFullControlNoConsent.TabIndex = 1;
            this.btnSetFullControlNoConsent.Text = "Enable Full Control (Without Prompt)";
            this.btnSetFullControlNoConsent.UseVisualStyleBackColor = false;
            this.btnSetFullControlNoConsent.Click += new System.EventHandler(this.btnSetFullControlNoConsent_Click);
            // 
            // btnSetFullControlWithConsent
            // 
            this.btnSetFullControlWithConsent.BackColor = System.Drawing.Color.FromArgb(238, 242, 246);
            this.btnSetFullControlWithConsent.FlatAppearance.BorderSize = 0;
            this.btnSetFullControlWithConsent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetFullControlWithConsent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnSetFullControlWithConsent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(54)))));
            this.btnSetFullControlWithConsent.Location = new System.Drawing.Point(270, 72);
            this.btnSetFullControlWithConsent.Name = "btnSetFullControlWithConsent";
            this.btnSetFullControlWithConsent.Size = new System.Drawing.Size(240, 32);
            this.btnSetFullControlWithConsent.TabIndex = 2;
            this.btnSetFullControlWithConsent.Text = "Enable Full Control (With User Prompt)";
            this.btnSetFullControlWithConsent.UseVisualStyleBackColor = false;
            this.btnSetFullControlWithConsent.Click += new System.EventHandler(this.btnSetFullControlWithConsent_Click);
            // 
            // groupRemoteTargets
            // 
            this.groupRemoteTargets.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupRemoteTargets.Controls.Add(this.btnCopyScript);
            this.groupRemoteTargets.Controls.Add(this.txtScriptPreview);
            this.groupRemoteTargets.Controls.Add(this.lblRemoteScriptDesc);
            this.groupRemoteTargets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupRemoteTargets.Location = new System.Drawing.Point(20, 230);
            this.groupRemoteTargets.Name = "groupRemoteTargets";
            this.groupRemoteTargets.Size = new System.Drawing.Size(557, 185);
            this.groupRemoteTargets.TabIndex = 3;
            this.groupRemoteTargets.TabStop = false;
            this.groupRemoteTargets.Text = "Remote Servers / Target Machines Setup";
            // 
            // lblRemoteScriptDesc
            // 
            this.lblRemoteScriptDesc.AutoSize = true;
            this.lblRemoteScriptDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRemoteScriptDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(79)))), ((int)(((byte)(96)))));
            this.lblRemoteScriptDesc.Location = new System.Drawing.Point(15, 24);
            this.lblRemoteScriptDesc.Name = "lblRemoteScriptDesc";
            this.lblRemoteScriptDesc.Size = new System.Drawing.Size(434, 15);
            this.lblRemoteScriptDesc.TabIndex = 0;
            this.lblRemoteScriptDesc.Text = "To allow this app to query and shadow remote machines, run this in PowerShell:";
            // 
            // txtScriptPreview
            // 
            this.txtScriptPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScriptPreview.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.txtScriptPreview.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtScriptPreview.Location = new System.Drawing.Point(18, 48);
            this.txtScriptPreview.Multiline = true;
            this.txtScriptPreview.Name = "txtScriptPreview";
            this.txtScriptPreview.ReadOnly = true;
            this.txtScriptPreview.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtScriptPreview.Size = new System.Drawing.Size(523, 85);
            this.txtScriptPreview.TabIndex = 1;
            this.txtScriptPreview.Text = "Set-ItemProperty -Path \'HKLM:\\SOFTWARE\\Policies\\Microsoft\\Windows NT\\Terminal Services\' -Name \'Shadow\' -Value 2 -Type DWord\r\nSet-ItemProperty -Path \'HKLM:\\SYSTEM\\CurrentControlSet\\Control\\Terminal Server\' -Name \'AllowRemoteRPC\' -Value 1 -Type DWord\r\nEnable-NetFirewallRule -DisplayGroup \'Remote Desktop\'";
            // 
            // btnCopyScript
            // 
            this.btnCopyScript.BackColor = System.Drawing.Color.FromArgb(16, 124, 65);
            this.btnCopyScript.FlatAppearance.BorderSize = 0;
            this.btnCopyScript.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyScript.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCopyScript.ForeColor = System.Drawing.Color.White;
            this.btnCopyScript.Location = new System.Drawing.Point(18, 142);
            this.btnCopyScript.Name = "btnCopyScript";
            this.btnCopyScript.Size = new System.Drawing.Size(200, 30);
            this.btnCopyScript.TabIndex = 2;
            this.btnCopyScript.Text = "📋 Copy Script to Clipboard";
            this.btnCopyScript.UseVisualStyleBackColor = false;
            this.btnCopyScript.Click += new System.EventHandler(this.btnCopyScript_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(225, 230, 236);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnClose.Location = new System.Drawing.Point(492, 428);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(85, 30);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // GpoHelperDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(597, 470);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupRemoteTargets);
            this.Controls.Add(this.groupLocalMachine);
            this.Controls.Add(this.lblExplanation);
            this.Controls.Add(this.lblHeaderTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GpoHelperDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RDP Shadow Configuration & Troubleshooting";
            this.groupLocalMachine.ResumeLayout(false);
            this.groupRemoteTargets.ResumeLayout(false);
            this.groupRemoteTargets.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.GroupBox groupLocalMachine;
        private System.Windows.Forms.Label lblLocalStatus;
        private System.Windows.Forms.Button btnSetFullControlNoConsent;
        private System.Windows.Forms.Button btnSetFullControlWithConsent;
        private System.Windows.Forms.GroupBox groupRemoteTargets;
        private System.Windows.Forms.Label lblRemoteScriptDesc;
        private System.Windows.Forms.TextBox txtScriptPreview;
        private System.Windows.Forms.Button btnCopyScript;
        private System.Windows.Forms.Button btnClose;
    }
}
