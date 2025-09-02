namespace senacProjectFinal
{
    partial class formMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formMenu));
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnNewCompany = new System.Windows.Forms.Button();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblCategories = new System.Windows.Forms.Label();
            this.sidebarMenuPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.menuItemCompanies = new System.Windows.Forms.Button();
            this.menuItemDashboard = new System.Windows.Forms.Button();
            this.menuItemReports = new System.Windows.Forms.Button();
            this.menuItemSettings = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.sidebarMenuPanel.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.panelSidebar.Controls.Add(this.sidebarMenuPanel);
            this.panelSidebar.Controls.Add(this.btnNewCompany);
            this.panelSidebar.Controls.Add(this.searchBox);
            this.panelSidebar.Controls.Add(this.logoPictureBox);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(250, 788);
            this.panelSidebar.TabIndex = 0;
            // 
            // btnNewCompany
            // 
            this.btnNewCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnNewCompany.FlatAppearance.BorderSize = 0;
            this.btnNewCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewCompany.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewCompany.ForeColor = System.Drawing.Color.White;
            this.btnNewCompany.Image = ((System.Drawing.Image)(resources.GetObject("btnNewCompany.Image")));
            this.btnNewCompany.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewCompany.Location = new System.Drawing.Point(15, 120);
            this.btnNewCompany.Name = "btnNewCompany";
            this.btnNewCompany.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNewCompany.Size = new System.Drawing.Size(220, 45);
            this.btnNewCompany.TabIndex = 2;
            this.btnNewCompany.Text = "   Nova Empresa";
            this.btnNewCompany.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNewCompany.UseVisualStyleBackColor = false;
            // 
            // searchBox
            // 
            this.searchBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchBox.ForeColor = System.Drawing.Color.Silver;
            this.searchBox.Location = new System.Drawing.Point(15, 70);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(220, 25);
            this.searchBox.TabIndex = 1;
            this.searchBox.Text = " Pesquisar...";
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("logoPictureBox.Image")));
            this.logoPictureBox.Location = new System.Drawing.Point(15, 15);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(40, 40);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 0;
            this.logoPictureBox.TabStop = false;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(250, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1130, 728);
            this.panelContent.TabIndex = 1;
            // 
            // lblCategories
            // 
            this.lblCategories.AutoSize = true;
            this.lblCategories.BackColor = System.Drawing.Color.Transparent;
            this.lblCategories.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategories.ForeColor = System.Drawing.Color.White;
            this.lblCategories.Location = new System.Drawing.Point(260, 20);
            this.lblCategories.Name = "lblCategories";
            this.lblCategories.Size = new System.Drawing.Size(85, 20);
            this.lblCategories.TabIndex = 2;
            this.lblCategories.Text = "Categorias";
            // 
            // sidebarMenuPanel
            // 
            this.sidebarMenuPanel.Controls.Add(this.menuItemDashboard);
            this.sidebarMenuPanel.Controls.Add(this.menuItemCompanies);
            this.sidebarMenuPanel.Controls.Add(this.menuItemReports);
            this.sidebarMenuPanel.Controls.Add(this.menuItemSettings);
            this.sidebarMenuPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.sidebarMenuPanel.Location = new System.Drawing.Point(0, 180);
            this.sidebarMenuPanel.Name = "sidebarMenuPanel";
            this.sidebarMenuPanel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.sidebarMenuPanel.Size = new System.Drawing.Size(250, 400);
            this.sidebarMenuPanel.TabIndex = 3;
            // 
            // menuItemCompanies
            // 
            this.menuItemCompanies.BackColor = System.Drawing.Color.Transparent;
            this.menuItemCompanies.FlatAppearance.BorderSize = 0;
            this.menuItemCompanies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuItemCompanies.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.menuItemCompanies.ForeColor = System.Drawing.Color.White;
            this.menuItemCompanies.Image = ((System.Drawing.Image)(resources.GetObject("menuItemCompanies.Image")));
            this.menuItemCompanies.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemCompanies.Location = new System.Drawing.Point(13, 60);
            this.menuItemCompanies.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.menuItemCompanies.Name = "menuItemCompanies";
            this.menuItemCompanies.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.menuItemCompanies.Size = new System.Drawing.Size(220, 45);
            this.menuItemCompanies.TabIndex = 0;
            this.menuItemCompanies.Text = "   Empresas";
            this.menuItemCompanies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemCompanies.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.menuItemCompanies.UseVisualStyleBackColor = false;
            // 
            // menuItemDashboard
            // 
            this.menuItemDashboard.BackColor = System.Drawing.Color.Transparent;
            this.menuItemDashboard.FlatAppearance.BorderSize = 0;
            this.menuItemDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuItemDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.menuItemDashboard.ForeColor = System.Drawing.Color.White;
            this.menuItemDashboard.Image = ((System.Drawing.Image)(resources.GetObject("menuItemDashboard.Image")));
            this.menuItemDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemDashboard.Location = new System.Drawing.Point(13, 3);
            this.menuItemDashboard.Name = "menuItemDashboard";
            this.menuItemDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.menuItemDashboard.Size = new System.Drawing.Size(220, 45);
            this.menuItemDashboard.TabIndex = 1;
            this.menuItemDashboard.Text = "   Dashboard";
            this.menuItemDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.menuItemDashboard.UseVisualStyleBackColor = false;
            // 
            // menuItemReports
            // 
            this.menuItemReports.BackColor = System.Drawing.Color.Transparent;
            this.menuItemReports.FlatAppearance.BorderSize = 0;
            this.menuItemReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuItemReports.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.menuItemReports.ForeColor = System.Drawing.Color.White;
            this.menuItemReports.Image = ((System.Drawing.Image)(resources.GetObject("menuItemReports.Image")));
            this.menuItemReports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemReports.Location = new System.Drawing.Point(13, 123);
            this.menuItemReports.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.menuItemReports.Name = "menuItemReports";
            this.menuItemReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.menuItemReports.Size = new System.Drawing.Size(220, 45);
            this.menuItemReports.TabIndex = 2;
            this.menuItemReports.Text = "   Relatórios";
            this.menuItemReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemReports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.menuItemReports.UseVisualStyleBackColor = false;
            // 
            // menuItemSettings
            // 
            this.menuItemSettings.BackColor = System.Drawing.Color.Transparent;
            this.menuItemSettings.FlatAppearance.BorderSize = 0;
            this.menuItemSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuItemSettings.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.menuItemSettings.ForeColor = System.Drawing.Color.White;
            this.menuItemSettings.Image = ((System.Drawing.Image)(resources.GetObject("menuItemSettings.Image")));
            this.menuItemSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemSettings.Location = new System.Drawing.Point(13, 186);
            this.menuItemSettings.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.menuItemSettings.Name = "menuItemSettings";
            this.menuItemSettings.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.menuItemSettings.Size = new System.Drawing.Size(220, 45);
            this.menuItemSettings.TabIndex = 3;
            this.menuItemSettings.Text = "   Configurações";
            this.menuItemSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuItemSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.menuItemSettings.UseVisualStyleBackColor = false;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblCategories);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(250, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1130, 60);
            this.panelHeader.TabIndex = 3;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(800, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(320, 20);
            this.lblWelcome.TabIndex = 3;
            this.lblWelcome.Text = "Bem-vindo, Usuário!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // formMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(1380, 788);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "formMenu";
            this.Text = "Menu Principal";
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.sidebarMenuPanel.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Button btnNewCompany;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblCategories;
        private System.Windows.Forms.FlowLayoutPanel sidebarMenuPanel;
        private System.Windows.Forms.Button menuItemCompanies;
        private System.Windows.Forms.Button menuItemDashboard;
        private System.Windows.Forms.Button menuItemReports;
        private System.Windows.Forms.Button menuItemSettings;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblWelcome;
    }
}