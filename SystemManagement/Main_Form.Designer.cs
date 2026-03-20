namespace SystemManagement
{
    partial class Main_Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSubLogo;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnImportGoods;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnRevenueProfit;
        private System.Windows.Forms.Button btnCourtManagement;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelHeaderLine;

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCourts;
        private System.Windows.Forms.Button btnProductManagement;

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
        
            this.btnProductManagement = new System.Windows.Forms.Button();
            // 
            // btnProductManagement
            // 
            this.btnProductManagement.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.btnProductManagement.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProductManagement.FlatAppearance.BorderSize = 0;
            this.btnProductManagement.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnProductManagement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 48, 86);
            this.btnProductManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductManagement.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnProductManagement.ForeColor = System.Drawing.Color.White;
            this.btnProductManagement.Location = new System.Drawing.Point(0, 419);
            this.btnProductManagement.Name = "btnProductManagement";
            this.btnProductManagement.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnProductManagement.Size = new System.Drawing.Size(250, 58);
            this.btnProductManagement.TabIndex = 6;
            this.btnProductManagement.Text = "🛒   Quản lý sản phẩm";
            this.btnProductManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProductManagement.UseVisualStyleBackColor = false;
            this.btnProductManagement.Click += new System.EventHandler(this.btnProductManagement_Click);
            this.btnCourtManagement = new System.Windows.Forms.Button();
            // 
            // btnCourtManagement
            // 
            this.btnCourtManagement.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.btnCourtManagement.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCourtManagement.FlatAppearance.BorderSize = 0;
            this.btnCourtManagement.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnCourtManagement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 48, 86);
            this.btnCourtManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCourtManagement.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCourtManagement.ForeColor = System.Drawing.Color.White;
            this.btnCourtManagement.Location = new System.Drawing.Point(0, 361);
            this.btnCourtManagement.Name = "btnCourtManagement";
            this.btnCourtManagement.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnCourtManagement.Size = new System.Drawing.Size(250, 58);
            this.btnCourtManagement.TabIndex = 5;
            this.btnCourtManagement.Text = "🏟   Quản lý sân";
            this.btnCourtManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCourtManagement.UseVisualStyleBackColor = false;
            this.btnCourtManagement.Click += new System.EventHandler(this.btnCourtManagement_Click);

            this.btnRevenueProfit = new System.Windows.Forms.Button();
            // 
            // btnRevenueProfit
            // 
            this.btnRevenueProfit.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.btnRevenueProfit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRevenueProfit.FlatAppearance.BorderSize = 0;
            this.btnRevenueProfit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnRevenueProfit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 48, 86);
            this.btnRevenueProfit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevenueProfit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRevenueProfit.ForeColor = System.Drawing.Color.White;
            this.btnRevenueProfit.Location = new System.Drawing.Point(0, 303);
            this.btnRevenueProfit.Name = "btnRevenueProfit";
            this.btnRevenueProfit.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnRevenueProfit.Size = new System.Drawing.Size(250, 58);
            this.btnRevenueProfit.TabIndex = 4;
            this.btnRevenueProfit.Text = "💰   Doanh thu lợi nhuận";
            this.btnRevenueProfit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRevenueProfit.UseVisualStyleBackColor = false;
            this.btnRevenueProfit.Click += new System.EventHandler(this.btnRevenueProfit_Click);

            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnImportGoods = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblSubLogo = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelHeaderLine = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.flowLayoutPanelCourts = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSidebar.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnProductManagement);
            this.panelSidebar.Controls.Add(this.btnCourtManagement);
            this.panelSidebar.Controls.Add(this.btnRevenueProfit);
            this.panelSidebar.Controls.Add(this.btnCustomers);
            this.panelSidebar.Controls.Add(this.btnImportGoods);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(250, 760);
            this.panelSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 48, 86);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 477);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(250, 58);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "⏻   Đăng xuất";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.btnCustomers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 48, 86);
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Location = new System.Drawing.Point(0, 245);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnCustomers.Size = new System.Drawing.Size(250, 58);
            this.btnCustomers.TabIndex = 3;
            this.btnCustomers.Text = "📜   Lịch sử nhập hàng";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnPurchaseHistory_Click);

            // 
            // btnImportGoods
            // 
            this.btnImportGoods.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.btnImportGoods.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnImportGoods.FlatAppearance.BorderSize = 0;
            this.btnImportGoods.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnImportGoods.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 48, 86);
            this.btnImportGoods.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportGoods.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnImportGoods.ForeColor = System.Drawing.Color.White;
            this.btnImportGoods.Location = new System.Drawing.Point(0, 187);
            this.btnImportGoods.Name = "btnImportGoods";
            this.btnImportGoods.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnImportGoods.Size = new System.Drawing.Size(250, 58);
            this.btnImportGoods.TabIndex = 2;
            this.btnImportGoods.Text = "📦   Nhập hàng";
            this.btnImportGoods.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImportGoods.UseVisualStyleBackColor = false;
            this.btnImportGoods.Click += new System.EventHandler(this.btnImportGoods_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(45, 56, 98);
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(58, 70, 120);
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(45, 56, 98);
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 129);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(250, 58);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "🏟   Tổng quan sân";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(18, 24, 44);
            this.panelLogo.Controls.Add(this.lblSubLogo);
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(250, 129);
            this.panelLogo.TabIndex = 0;
            // 
            // lblSubLogo
            // 
            this.lblSubLogo.AutoSize = true;
            this.lblSubLogo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubLogo.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSubLogo.Location = new System.Drawing.Point(24, 79);
            this.lblSubLogo.Name = "lblSubLogo";
            this.lblSubLogo.Size = new System.Drawing.Size(186, 20);
            this.lblSubLogo.TabIndex = 1;
            this.lblSubLogo.Text = "Hệ thống quản lý sân tập";
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(22, 35);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(190, 35);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "PICKLEBALL PRO";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.panelHeaderLine);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(250, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1150, 95);
            this.panelHeader.TabIndex = 1;
            // 
            // panelHeaderLine
            // 
            this.panelHeaderLine.BackColor = System.Drawing.Color.FromArgb(230, 233, 240);
            this.panelHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelHeaderLine.Location = new System.Drawing.Point(0, 94);
            this.panelHeaderLine.Name = "panelHeaderLine";
            this.panelHeaderLine.Size = new System.Drawing.Size(1150, 1);
            this.panelHeaderLine.TabIndex = 2;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWelcome.ForeColor = System.Drawing.Color.DimGray;
            this.lblWelcome.Location = new System.Drawing.Point(728, 36);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(390, 24);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Xin chào";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblTitle.Location = new System.Drawing.Point(28, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(268, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tổng quan sân tập";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelContent.Controls.Add(this.flowLayoutPanelCourts);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(250, 95);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(22);
            this.panelContent.Size = new System.Drawing.Size(1150, 665);
            this.panelContent.TabIndex = 2;
            // 
            // flowLayoutPanelCourts
            // 
            this.flowLayoutPanelCourts.AutoScroll = true;
            this.flowLayoutPanelCourts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCourts.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowLayoutPanelCourts.Location = new System.Drawing.Point(22, 22);
            this.flowLayoutPanelCourts.Name = "flowLayoutPanelCourts";
            this.flowLayoutPanelCourts.Padding = new System.Windows.Forms.Padding(8);
            this.flowLayoutPanelCourts.Size = new System.Drawing.Size(1106, 621);
            this.flowLayoutPanelCourts.TabIndex = 0;
            this.flowLayoutPanelCourts.WrapContents = true;
            // 
            // Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1200, 720);
            this.Name = "Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý sân Pickleball";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.Load += new System.EventHandler(this.Main_Form_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}