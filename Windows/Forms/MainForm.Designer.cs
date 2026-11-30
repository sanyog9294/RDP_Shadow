namespace RDPShadow.Forms
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dgvHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvAltCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.tabStrip = new RDPShadow.Controls.ChromeTabStrip();
            this.panelChromeToolbar = new System.Windows.Forms.Panel();
            this.btnNavHome = new RDPShadow.Controls.RoundedButton();
            this.btnNavRefresh = new RDPShadow.Controls.RoundedButton();
            this.panelOmnibox = new System.Windows.Forms.Panel();
            this.lblOmniboxIcon = new System.Windows.Forms.Label();
            this.txtQuickConnect = new System.Windows.Forms.TextBox();
            this.btnQuickConnect = new RDPShadow.Controls.RoundedButton();
            this.btnConnectAll = new RDPShadow.Controls.RoundedButton();
            this.btnNewConnection = new RDPShadow.Controls.RoundedButton();
            this.homeFooter = new RDPShadow.Controls.HomeFooterPanel();
            this.panelContentContainer = new System.Windows.Forms.Panel();
            this.panelSaved = new System.Windows.Forms.Panel();
            this.panelSavedGridContainer = new System.Windows.Forms.Panel();
            this.dgvSaved = new RDPShadow.Controls.SmoothDataGridView();
            this.colIcon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuality = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastConnected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuSaved = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItemConnect = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemCopyPassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemDelete = new System.Windows.Forms.ToolStripMenuItem();

            this.panelChromeToolbar.SuspendLayout();
            this.panelOmnibox.SuspendLayout();
            this.panelContentContainer.SuspendLayout();
            this.panelSaved.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaved)).BeginInit();
            this.contextMenuSaved.SuspendLayout();
            this.SuspendLayout();

            // 
            // tabStrip
            // 
            this.tabStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabStrip.Height = 28;
            this.tabStrip.Location = new System.Drawing.Point(0, 0);
            this.tabStrip.Name = "tabStrip";
            this.tabStrip.Size = new System.Drawing.Size(1000, 28);
            this.tabStrip.TabIndex = 0;

            // 
            // panelChromeToolbar
            // 
            this.panelChromeToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(47)))), ((int)(((byte)(50)))));
            this.panelChromeToolbar.Controls.Add(this.btnNavHome);
            this.panelChromeToolbar.Controls.Add(this.btnNavRefresh);
            this.panelChromeToolbar.Controls.Add(this.panelOmnibox);
            this.panelChromeToolbar.Controls.Add(this.btnNewConnection);
            this.panelChromeToolbar.Controls.Add(this.btnConnectAll);
            this.panelChromeToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelChromeToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelChromeToolbar.Name = "panelChromeToolbar";
            this.panelChromeToolbar.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.panelChromeToolbar.Size = new System.Drawing.Size(1000, 32);
            this.panelChromeToolbar.TabIndex = 0;

            // 
            // btnNavHome
            // 
            this.btnNavHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(64)))), ((int)(((byte)(67)))));
            this.btnNavHome.BorderRadius = 12;
            this.btnNavHome.FlatAppearance.BorderSize = 0;
            this.btnNavHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHome.Font = new System.Drawing.Font("Segoe UI Emoji", 8F);
            this.btnNavHome.ForeColor = System.Drawing.Color.White;
            this.btnNavHome.Location = new System.Drawing.Point(6, 4);
            this.btnNavHome.Name = "btnNavHome";
            this.btnNavHome.Size = new System.Drawing.Size(24, 24);
            this.btnNavHome.TabIndex = 0;
            this.btnNavHome.Text = "🏠";
            this.btnNavHome.UseVisualStyleBackColor = false;
            this.btnNavHome.Click += new System.EventHandler(this.btnNavHome_Click);

            // 
            // btnNavRefresh
            // 
            this.btnNavRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(64)))), ((int)(((byte)(67)))));
            this.btnNavRefresh.BorderRadius = 12;
            this.btnNavRefresh.FlatAppearance.BorderSize = 0;
            this.btnNavRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRefresh.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnNavRefresh.ForeColor = System.Drawing.Color.White;
            this.btnNavRefresh.Location = new System.Drawing.Point(34, 4);
            this.btnNavRefresh.Name = "btnNavRefresh";
            this.btnNavRefresh.Size = new System.Drawing.Size(24, 24);
            this.btnNavRefresh.TabIndex = 1;
            this.btnNavRefresh.Text = "⟳";
            this.btnNavRefresh.UseVisualStyleBackColor = false;
            this.btnNavRefresh.Click += new System.EventHandler(this.btnNavRefresh_Click);

            // 
            // panelOmnibox
            // 
            this.panelOmnibox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelOmnibox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.panelOmnibox.Controls.Add(this.lblOmniboxIcon);
            this.panelOmnibox.Controls.Add(this.txtQuickConnect);
            this.panelOmnibox.Controls.Add(this.btnQuickConnect);
            this.panelOmnibox.Location = new System.Drawing.Point(64, 4);
            this.panelOmnibox.Name = "panelOmnibox";
            this.panelOmnibox.Size = new System.Drawing.Size(686, 24);
            this.panelOmnibox.TabIndex = 2;
            this.panelOmnibox.Paint += new System.Windows.Forms.PaintEventHandler(this.panelOmnibox_Paint);
            // 
            // lblOmniboxIcon
            // 
            this.lblOmniboxIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 8F);
            this.lblOmniboxIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(160)))), ((int)(((byte)(166)))));
            this.lblOmniboxIcon.Location = new System.Drawing.Point(8, 3);
            this.lblOmniboxIcon.Name = "lblOmniboxIcon";
            this.lblOmniboxIcon.Size = new System.Drawing.Size(18, 18);
            this.lblOmniboxIcon.TabIndex = 0;
            this.lblOmniboxIcon.Text = "🖥️";
            this.lblOmniboxIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtQuickConnect
            // 
            this.txtQuickConnect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuickConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.txtQuickConnect.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQuickConnect.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtQuickConnect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(160)))), ((int)(((byte)(166)))));
            this.txtQuickConnect.Location = new System.Drawing.Point(30, 4);
            this.txtQuickConnect.Name = "txtQuickConnect";
            this.txtQuickConnect.Size = new System.Drawing.Size(580, 16);
            this.txtQuickConnect.TabIndex = 1;
            this.txtQuickConnect.Text = "Enter Computer Name or IP to connect...";
            this.txtQuickConnect.Enter += new System.EventHandler(this.txtQuickConnect_Enter);
            this.txtQuickConnect.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQuickConnect_KeyDown);
            this.txtQuickConnect.Leave += new System.EventHandler(this.txtQuickConnect_Leave);
            // 
            // btnQuickConnect
            // 
            this.btnQuickConnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.btnQuickConnect.BorderRadius = 10;
            this.btnQuickConnect.FlatAppearance.BorderSize = 0;
            this.btnQuickConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickConnect.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickConnect.ForeColor = System.Drawing.Color.White;
            this.btnQuickConnect.Location = new System.Drawing.Point(616, 2);
            this.btnQuickConnect.Name = "btnQuickConnect";
            this.btnQuickConnect.Size = new System.Drawing.Size(66, 20);
            this.btnQuickConnect.TabIndex = 2;
            this.btnQuickConnect.Text = "Connect";
            this.btnQuickConnect.UseVisualStyleBackColor = false;
            this.btnQuickConnect.Click += new System.EventHandler(this.btnQuickConnect_Click);
            // 
            // btnNewConnection
            // 
            this.btnNewConnection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(64)))), ((int)(((byte)(67)))));
            this.btnNewConnection.BorderRadius = 12;
            this.btnNewConnection.FlatAppearance.BorderSize = 0;
            this.btnNewConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewConnection.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnNewConnection.ForeColor = System.Drawing.Color.White;
            this.btnNewConnection.Location = new System.Drawing.Point(756, 4);
            this.btnNewConnection.Name = "btnNewConnection";
            this.btnNewConnection.Size = new System.Drawing.Size(126, 24);
            this.btnNewConnection.TabIndex = 3;
            this.btnNewConnection.Text = "➕ Add Computer";
            this.btnNewConnection.UseVisualStyleBackColor = false;
            this.btnNewConnection.Click += new System.EventHandler(this.btnNewConnection_Click);
            // 
            // btnConnectAll
            // 
            this.btnConnectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConnectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(142)))), ((int)(((byte)(62)))));
            this.btnConnectAll.BorderRadius = 12;
            this.btnConnectAll.FlatAppearance.BorderSize = 0;
            this.btnConnectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnectAll.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnConnectAll.ForeColor = System.Drawing.Color.White;
            this.btnConnectAll.Location = new System.Drawing.Point(888, 4);
            this.btnConnectAll.Name = "btnConnectAll";
            this.btnConnectAll.Size = new System.Drawing.Size(106, 24);
            this.btnConnectAll.TabIndex = 4;
            this.btnConnectAll.Text = "⚡ Connect All";
            this.btnConnectAll.UseVisualStyleBackColor = false;
            this.btnConnectAll.Click += new System.EventHandler(this.btnConnectAll_Click);
            // 
            // panelContentContainer
            // 
            this.panelContentContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.panelContentContainer.Controls.Add(this.panelSaved);
            this.panelContentContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContentContainer.Location = new System.Drawing.Point(0, 28);
            this.panelContentContainer.Name = "panelContentContainer";
            this.panelContentContainer.Size = new System.Drawing.Size(1000, 572);
            this.panelContentContainer.TabIndex = 1;
            // 
            // panelSaved
            // 
            this.panelSaved.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.panelSaved.Controls.Add(this.panelSavedGridContainer);
            this.panelSaved.Controls.Add(this.homeFooter);
            this.panelSaved.Controls.Add(this.panelChromeToolbar);
            this.panelSaved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSaved.Location = new System.Drawing.Point(0, 0);
            this.panelSaved.Name = "panelSaved";
            this.panelSaved.Size = new System.Drawing.Size(1000, 572);
            this.panelSaved.TabIndex = 0;
            // 
            // homeFooter
            // 
            this.homeFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.homeFooter.Height = 168;
            this.homeFooter.Location = new System.Drawing.Point(0, 404);
            this.homeFooter.TabIndex = 2;

            // 
            // panelSavedGridContainer
            // 
            this.panelSavedGridContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.panelSavedGridContainer.Controls.Add(this.dgvSaved);
            this.panelSavedGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSavedGridContainer.Location = new System.Drawing.Point(0, 32);
            this.panelSavedGridContainer.Name = "panelSavedGridContainer";
            this.panelSavedGridContainer.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            this.panelSavedGridContainer.Size = new System.Drawing.Size(1000, 540);
            this.panelSavedGridContainer.TabIndex = 1;

            // 
            // dgvSaved
            // 
            this.dgvSaved.AllowUserToAddRows = false;
            this.dgvSaved.AllowUserToDeleteRows = false;
            this.dgvSaved.AllowUserToResizeRows = false;
            this.dgvSaved.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.dgvSaved.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSaved.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(41)))), ((int)(((byte)(44)))));
            dgvHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(160)))), ((int)(((byte)(166)))));
            dgvHeaderStyle.Padding = new System.Windows.Forms.Padding(6);
            dgvHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(41)))), ((int)(((byte)(44)))));
            dgvHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(160)))), ((int)(((byte)(166)))));
            dgvHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSaved.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dgvSaved.ColumnHeadersHeight = 38;
            this.dgvSaved.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSaved.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIcon,
            this.colName,
            this.colHost,
            this.colUser,
            this.colQuality,
            this.colLastConnected});

            dgvCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            dgvCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dgvCellStyle.Padding = new System.Windows.Forms.Padding(4);
            dgvCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(58)))), ((int)(((byte)(70)))));
            dgvCellStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSaved.DefaultCellStyle = dgvCellStyle;

            dgvAltCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(37)))), ((int)(((byte)(40)))));
            dgvAltCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dgvAltCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(58)))), ((int)(((byte)(70)))));
            dgvAltCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSaved.AlternatingRowsDefaultCellStyle = dgvAltCellStyle;

            this.dgvSaved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSaved.EnableHeadersVisualStyles = false;
            this.dgvSaved.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(47)))), ((int)(((byte)(50)))));
            this.dgvSaved.Location = new System.Drawing.Point(12, 10);
            this.dgvSaved.MultiSelect = false;
            this.dgvSaved.Name = "dgvSaved";
            this.dgvSaved.ReadOnly = true;
            this.dgvSaved.RowHeadersVisible = false;
            this.dgvSaved.RowTemplate.Height = 38;
            this.dgvSaved.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaved.Size = new System.Drawing.Size(976, 492);
            this.dgvSaved.TabIndex = 0;
            this.dgvSaved.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSaved_CellDoubleClick);
            this.dgvSaved.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvSaved_CellMouseDown);
            this.dgvSaved.SelectionChanged += new System.EventHandler(this.dgvSaved_SelectionChanged);
            this.dgvSaved.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvSaved_KeyDown);

            // 
            // colIcon
            // 
            this.colIcon.HeaderText = "";
            this.colIcon.Name = "colIcon";
            this.colIcon.ReadOnly = true;
            this.colIcon.Width = 40;

            // 
            // colName
            // 
            this.colName.HeaderText = "Computer Name / Label";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 260;

            // 
            // colHost
            // 
            this.colHost.HeaderText = "IP Address / Host";
            this.colHost.Name = "colHost";
            this.colHost.ReadOnly = true;
            this.colHost.Width = 220;

            // 
            // colUser
            // 
            this.colUser.HeaderText = "Username";
            this.colUser.Name = "colUser";
            this.colUser.ReadOnly = true;
            this.colUser.Width = 160;

            // 
            // colQuality
            // 
            this.colQuality.HeaderText = "Quality Mode";
            this.colQuality.Name = "colQuality";
            this.colQuality.ReadOnly = true;
            this.colQuality.Width = 160;

            // 
            // colLastConnected
            // 
            this.colLastConnected.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLastConnected.HeaderText = "Last Connected";
            this.colLastConnected.Name = "colLastConnected";
            this.colLastConnected.ReadOnly = true;

            // 
            // contextMenuSaved
            // 
            this.contextMenuSaved.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.contextMenuSaved.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemConnect,
            this.menuItemCopyPassword,
            this.toolStripSeparator1,
            this.menuItemEdit,
            this.menuItemDuplicate,
            this.menuItemDelete});
            this.contextMenuSaved.Name = "contextMenuSaved";
            this.contextMenuSaved.Size = new System.Drawing.Size(200, 120);

            // 
            // menuItemConnect
            // 
            this.menuItemConnect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.menuItemConnect.Name = "menuItemConnect";
            this.menuItemConnect.Size = new System.Drawing.Size(199, 22);
            this.menuItemConnect.Text = "⚡ Connect in New Tab";
            this.menuItemConnect.Click += new System.EventHandler(this.menuItemConnect_Click);

            // 
            // menuItemCopyPassword
            // 
            this.menuItemCopyPassword.Name = "menuItemCopyPassword";
            this.menuItemCopyPassword.Size = new System.Drawing.Size(199, 22);
            this.menuItemCopyPassword.Text = "📋 Copy Password";
            this.menuItemCopyPassword.Click += new System.EventHandler(this.menuItemCopyPassword_Click);

            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(196, 6);

            // 
            // menuItemEdit
            // 
            this.menuItemEdit.Name = "menuItemEdit";
            this.menuItemEdit.Size = new System.Drawing.Size(199, 22);
            this.menuItemEdit.Text = "✏️ Edit PC...";
            this.menuItemEdit.Click += new System.EventHandler(this.menuItemEdit_Click);

            // 
            // menuItemDuplicate
            // 
            this.menuItemDuplicate.Name = "menuItemDuplicate";
            this.menuItemDuplicate.Size = new System.Drawing.Size(199, 22);
            this.menuItemDuplicate.Text = "📋 Duplicate PC";
            this.menuItemDuplicate.Click += new System.EventHandler(this.menuItemDuplicate_Click);

            // 
            // menuItemDelete
            // 
            this.menuItemDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(139)))), ((int)(((byte)(130)))));
            this.menuItemDelete.Name = "menuItemDelete";
            this.menuItemDelete.Size = new System.Drawing.Size(199, 22);
            this.menuItemDelete.Text = "🗑️ Delete PC";
            this.menuItemDelete.Click += new System.EventHandler(this.menuItemDelete_Click);

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelContentContainer);
            this.Controls.Add(this.tabStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(800, 450);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RDP Shadow";
            this.panelChromeToolbar.ResumeLayout(false);
            this.panelOmnibox.ResumeLayout(false);
            this.panelOmnibox.PerformLayout();
            this.panelContentContainer.ResumeLayout(false);
            this.panelSaved.ResumeLayout(false);
            this.panelSavedGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaved)).EndInit();
            this.contextMenuSaved.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private RDPShadow.Controls.ChromeTabStrip tabStrip;
        private System.Windows.Forms.Panel panelChromeToolbar;
        private RDPShadow.Controls.RoundedButton btnNavHome;
        private RDPShadow.Controls.RoundedButton btnNavRefresh;
        private System.Windows.Forms.Panel panelOmnibox;
        private System.Windows.Forms.Label lblOmniboxIcon;
        private System.Windows.Forms.TextBox txtQuickConnect;
        private RDPShadow.Controls.RoundedButton btnQuickConnect;
        private RDPShadow.Controls.RoundedButton btnConnectAll;
        private RDPShadow.Controls.RoundedButton btnNewConnection;
        private RDPShadow.Controls.HomeFooterPanel homeFooter;
        private System.Windows.Forms.Panel panelContentContainer;
        private System.Windows.Forms.Panel panelSaved;
        private System.Windows.Forms.Panel panelSavedGridContainer;
        private RDPShadow.Controls.SmoothDataGridView dgvSaved;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIcon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuality;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastConnected;
        private System.Windows.Forms.ContextMenuStrip contextMenuSaved;
        private System.Windows.Forms.ToolStripMenuItem menuItemConnect;
        private System.Windows.Forms.ToolStripMenuItem menuItemCopyPassword;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuItemEdit;
        private System.Windows.Forms.ToolStripMenuItem menuItemDuplicate;
        private System.Windows.Forms.ToolStripMenuItem menuItemDelete;
    }
}
