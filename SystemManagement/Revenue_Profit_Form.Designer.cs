namespace SystemManagement
{
    partial class Revenue_Profit_Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;

        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Panel cardPurchase;
        private System.Windows.Forms.Panel cardProfit;
        private System.Windows.Forms.Panel cardOrderCount;

        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblPurchaseTitle;
        private System.Windows.Forms.Label lblProfitTitle;
        private System.Windows.Forms.Label lblOrderCountTitle;

        private System.Windows.Forms.Label lblRevenueToday;
        private System.Windows.Forms.Label lblPurchaseToday;
        private System.Windows.Forms.Label lblProfitToday;
        private System.Windows.Forms.Label lblOrderCountToday;

        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblRangeRevenueText;
        private System.Windows.Forms.Label lblRangePurchaseText;
        private System.Windows.Forms.Label lblRangeProfitText;
        private System.Windows.Forms.Label lblRangeRevenue;
        private System.Windows.Forms.Label lblRangePurchase;
        private System.Windows.Forms.Label lblRangeProfit;
        private System.Windows.Forms.Label lblRangeOrderInfo;

        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.DataGridView dgvSalesInvoices;
        private System.Windows.Forms.DataGridView dgvPurchaseInvoices;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Label lblPurchaseTitleGrid;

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
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnFilter = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueToday = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.cardPurchase = new System.Windows.Forms.Panel();
            this.lblPurchaseToday = new System.Windows.Forms.Label();
            this.lblPurchaseTitle = new System.Windows.Forms.Label();
            this.cardProfit = new System.Windows.Forms.Panel();
            this.lblProfitToday = new System.Windows.Forms.Label();
            this.lblProfitTitle = new System.Windows.Forms.Label();
            this.cardOrderCount = new System.Windows.Forms.Panel();
            this.lblOrderCountToday = new System.Windows.Forms.Label();
            this.lblOrderCountTitle = new System.Windows.Forms.Label();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblRangeOrderInfo = new System.Windows.Forms.Label();
            this.lblRangeProfit = new System.Windows.Forms.Label();
            this.lblRangePurchase = new System.Windows.Forms.Label();
            this.lblRangeRevenue = new System.Windows.Forms.Label();
            this.lblRangeProfitText = new System.Windows.Forms.Label();
            this.lblRangePurchaseText = new System.Windows.Forms.Label();
            this.lblRangeRevenueText = new System.Windows.Forms.Label();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.dgvSalesInvoices = new System.Windows.Forms.DataGridView();
            this.lblPurchaseTitleGrid = new System.Windows.Forms.Label();
            this.dgvPurchaseInvoices = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardPurchase.SuspendLayout();
            this.cardProfit.SuspendLayout();
            this.cardOrderCount.SuspendLayout();
            this.panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesInvoices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseInvoices)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnFilter);
            this.panelTop.Controls.Add(this.dtpTo);
            this.panelTop.Controls.Add(this.dtpFrom);
            this.panelTop.Controls.Add(this.lblTo);
            this.panelTop.Controls.Add(this.lblFrom);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1500, 70);
            this.panelTop.TabIndex = 0;
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(45, 56, 98);
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(900, 18);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(140, 35);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "Lọc dữ liệu";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd/MM/yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(590, 20);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(220, 30);
            this.dtpTo.TabIndex = 3;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(130, 20);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(220, 30);
            this.dtpFrom.TabIndex = 2;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTo.Location = new System.Drawing.Point(470, 23);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(80, 23);
            this.lblTo.TabIndex = 1;
            this.lblTo.Text = "Đến ngày";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFrom.Location = new System.Drawing.Point(25, 23);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(67, 23);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "Từ ngày";
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.White;
            this.cardRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardRevenue.Controls.Add(this.lblRevenueToday);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Location = new System.Drawing.Point(20, 85);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(340, 100);
            this.cardRevenue.TabIndex = 1;
            // 
            // lblRevenueToday
            // 
            this.lblRevenueToday.AutoSize = true;
            this.lblRevenueToday.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRevenueToday.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblRevenueToday.Location = new System.Drawing.Point(18, 42);
            this.lblRevenueToday.Name = "lblRevenueToday";
            this.lblRevenueToday.Size = new System.Drawing.Size(133, 37);
            this.lblRevenueToday.TabIndex = 1;
            this.lblRevenueToday.Text = "0 VNĐ";
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.AutoSize = true;
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblRevenueTitle.Location = new System.Drawing.Point(18, 12);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(161, 23);
            this.lblRevenueTitle.TabIndex = 0;
            this.lblRevenueTitle.Text = "Doanh thu hôm nay";
            // 
            // cardPurchase
            // 
            this.cardPurchase.BackColor = System.Drawing.Color.White;
            this.cardPurchase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPurchase.Controls.Add(this.lblPurchaseToday);
            this.cardPurchase.Controls.Add(this.lblPurchaseTitle);
            this.cardPurchase.Location = new System.Drawing.Point(385, 85);
            this.cardPurchase.Name = "cardPurchase";
            this.cardPurchase.Size = new System.Drawing.Size(340, 100);
            this.cardPurchase.TabIndex = 2;
            // 
            // lblPurchaseToday
            // 
            this.lblPurchaseToday.AutoSize = true;
            this.lblPurchaseToday.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseToday.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblPurchaseToday.Location = new System.Drawing.Point(18, 42);
            this.lblPurchaseToday.Name = "lblPurchaseToday";
            this.lblPurchaseToday.Size = new System.Drawing.Size(133, 37);
            this.lblPurchaseToday.TabIndex = 1;
            this.lblPurchaseToday.Text = "0 VNĐ";
            // 
            // lblPurchaseTitle
            // 
            this.lblPurchaseTitle.AutoSize = true;
            this.lblPurchaseTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblPurchaseTitle.Location = new System.Drawing.Point(18, 12);
            this.lblPurchaseTitle.Name = "lblPurchaseTitle";
            this.lblPurchaseTitle.Size = new System.Drawing.Size(132, 23);
            this.lblPurchaseTitle.TabIndex = 0;
            this.lblPurchaseTitle.Text = "Chi nhập hôm nay";
            // 
            // cardProfit
            // 
            this.cardProfit.BackColor = System.Drawing.Color.White;
            this.cardProfit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardProfit.Controls.Add(this.lblProfitToday);
            this.cardProfit.Controls.Add(this.lblProfitTitle);
            this.cardProfit.Location = new System.Drawing.Point(750, 85);
            this.cardProfit.Name = "cardProfit";
            this.cardProfit.Size = new System.Drawing.Size(340, 100);
            this.cardProfit.TabIndex = 3;
            // 
            // lblProfitToday
            // 
            this.lblProfitToday.AutoSize = true;
            this.lblProfitToday.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblProfitToday.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblProfitToday.Location = new System.Drawing.Point(18, 42);
            this.lblProfitToday.Name = "lblProfitToday";
            this.lblProfitToday.Size = new System.Drawing.Size(133, 37);
            this.lblProfitToday.TabIndex = 1;
            this.lblProfitToday.Text = "0 VNĐ";
            // 
            // lblProfitTitle
            // 
            this.lblProfitTitle.AutoSize = true;
            this.lblProfitTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProfitTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblProfitTitle.Location = new System.Drawing.Point(18, 12);
            this.lblProfitTitle.Name = "lblProfitTitle";
            this.lblProfitTitle.Size = new System.Drawing.Size(145, 23);
            this.lblProfitTitle.TabIndex = 0;
            this.lblProfitTitle.Text = "Lợi nhuận hôm nay";
            // 
            // cardOrderCount
            // 
            this.cardOrderCount.BackColor = System.Drawing.Color.White;
            this.cardOrderCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardOrderCount.Controls.Add(this.lblOrderCountToday);
            this.cardOrderCount.Controls.Add(this.lblOrderCountTitle);
            this.cardOrderCount.Location = new System.Drawing.Point(1115, 85);
            this.cardOrderCount.Name = "cardOrderCount";
            this.cardOrderCount.Size = new System.Drawing.Size(360, 100);
            this.cardOrderCount.TabIndex = 4;
            // 
            // lblOrderCountToday
            // 
            this.lblOrderCountToday.AutoSize = true;
            this.lblOrderCountToday.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOrderCountToday.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblOrderCountToday.Location = new System.Drawing.Point(18, 45);
            this.lblOrderCountToday.Name = "lblOrderCountToday";
            this.lblOrderCountToday.Size = new System.Drawing.Size(144, 28);
            this.lblOrderCountToday.TabIndex = 1;
            this.lblOrderCountToday.Text = "Bán: 0 | Nhập: 0";
            // 
            // lblOrderCountTitle
            // 
            this.lblOrderCountTitle.AutoSize = true;
            this.lblOrderCountTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrderCountTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblOrderCountTitle.Location = new System.Drawing.Point(18, 12);
            this.lblOrderCountTitle.Name = "lblOrderCountTitle";
            this.lblOrderCountTitle.Size = new System.Drawing.Size(154, 23);
            this.lblOrderCountTitle.TabIndex = 0;
            this.lblOrderCountTitle.Text = "Số đơn trong ngày";
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.White;
            this.panelSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSummary.Controls.Add(this.lblRangeOrderInfo);
            this.panelSummary.Controls.Add(this.lblRangeProfit);
            this.panelSummary.Controls.Add(this.lblRangePurchase);
            this.panelSummary.Controls.Add(this.lblRangeRevenue);
            this.panelSummary.Controls.Add(this.lblRangeProfitText);
            this.panelSummary.Controls.Add(this.lblRangePurchaseText);
            this.panelSummary.Controls.Add(this.lblRangeRevenueText);
            this.panelSummary.Location = new System.Drawing.Point(20, 200);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(1455, 90);
            this.panelSummary.TabIndex = 5;
            // 
            // lblRangeOrderInfo
            // 
            this.lblRangeOrderInfo.AutoSize = true;
            this.lblRangeOrderInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblRangeOrderInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblRangeOrderInfo.Location = new System.Drawing.Point(25, 54);
            this.lblRangeOrderInfo.Name = "lblRangeOrderInfo";
            this.lblRangeOrderInfo.Size = new System.Drawing.Size(158, 21);
            this.lblRangeOrderInfo.TabIndex = 6;
            this.lblRangeOrderInfo.Text = "Thông tin khoảng lọc";
            // 
            // lblRangeProfit
            // 
            this.lblRangeProfit.AutoSize = true;
            this.lblRangeProfit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRangeProfit.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblRangeProfit.Location = new System.Drawing.Point(1120, 18);
            this.lblRangeProfit.Name = "lblRangeProfit";
            this.lblRangeProfit.Size = new System.Drawing.Size(68, 28);
            this.lblRangeProfit.TabIndex = 5;
            this.lblRangeProfit.Text = "0 VNĐ";
            // 
            // lblRangePurchase
            // 
            this.lblRangePurchase.AutoSize = true;
            this.lblRangePurchase.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRangePurchase.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblRangePurchase.Location = new System.Drawing.Point(665, 18);
            this.lblRangePurchase.Name = "lblRangePurchase";
            this.lblRangePurchase.Size = new System.Drawing.Size(68, 28);
            this.lblRangePurchase.TabIndex = 4;
            this.lblRangePurchase.Text = "0 VNĐ";
            // 
            // lblRangeRevenue
            // 
            this.lblRangeRevenue.AutoSize = true;
            this.lblRangeRevenue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRangeRevenue.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblRangeRevenue.Location = new System.Drawing.Point(210, 18);
            this.lblRangeRevenue.Name = "lblRangeRevenue";
            this.lblRangeRevenue.Size = new System.Drawing.Size(68, 28);
            this.lblRangeRevenue.TabIndex = 3;
            this.lblRangeRevenue.Text = "0 VNĐ";
            // 
            // lblRangeProfitText
            // 
            this.lblRangeProfitText.AutoSize = true;
            this.lblRangeProfitText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRangeProfitText.Location = new System.Drawing.Point(930, 22);
            this.lblRangeProfitText.Name = "lblRangeProfitText";
            this.lblRangeProfitText.Size = new System.Drawing.Size(170, 23);
            this.lblRangeProfitText.TabIndex = 2;
            this.lblRangeProfitText.Text = "Lợi nhuận khoảng lọc:";
            // 
            // lblRangePurchaseText
            // 
            this.lblRangePurchaseText.AutoSize = true;
            this.lblRangePurchaseText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRangePurchaseText.Location = new System.Drawing.Point(480, 22);
            this.lblRangePurchaseText.Name = "lblRangePurchaseText";
            this.lblRangePurchaseText.Size = new System.Drawing.Size(160, 23);
            this.lblRangePurchaseText.TabIndex = 1;
            this.lblRangePurchaseText.Text = "Chi nhập khoảng lọc:";
            // 
            // lblRangeRevenueText
            // 
            this.lblRangeRevenueText.AutoSize = true;
            this.lblRangeRevenueText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRangeRevenueText.Location = new System.Drawing.Point(25, 22);
            this.lblRangeRevenueText.Name = "lblRangeRevenueText";
            this.lblRangeRevenueText.Size = new System.Drawing.Size(165, 23);
            this.lblRangeRevenueText.TabIndex = 0;
            this.lblRangeRevenueText.Text = "Doanh thu khoảng lọc:";
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Location = new System.Drawing.Point(20, 305);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.dgvSalesInvoices);
            this.splitContainerMain.Panel1.Controls.Add(this.lblSalesTitle);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.dgvPurchaseInvoices);
            this.splitContainerMain.Panel2.Controls.Add(this.lblPurchaseTitleGrid);
            this.splitContainerMain.Size = new System.Drawing.Size(1455, 530);
            this.splitContainerMain.SplitterDistance = 255;
            this.splitContainerMain.TabIndex = 6;
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblSalesTitle.Location = new System.Drawing.Point(0, 0);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(1455, 32);
            this.lblSalesTitle.TabIndex = 0;
            this.lblSalesTitle.Text = "Danh sách đơn bán";
            this.lblSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvSalesInvoices
            // 
            this.dgvSalesInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvSalesInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesInvoices.Location = new System.Drawing.Point(0, 32);
            this.dgvSalesInvoices.Name = "dgvSalesInvoices";
            this.dgvSalesInvoices.RowHeadersWidth = 51;
            this.dgvSalesInvoices.RowTemplate.Height = 24;
            this.dgvSalesInvoices.Size = new System.Drawing.Size(1455, 223);
            this.dgvSalesInvoices.TabIndex = 1;
            // 
            // lblPurchaseTitleGrid
            // 
            this.lblPurchaseTitleGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPurchaseTitleGrid.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseTitleGrid.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            this.lblPurchaseTitleGrid.Location = new System.Drawing.Point(0, 0);
            this.lblPurchaseTitleGrid.Name = "lblPurchaseTitleGrid";
            this.lblPurchaseTitleGrid.Size = new System.Drawing.Size(1455, 32);
            this.lblPurchaseTitleGrid.TabIndex = 0;
            this.lblPurchaseTitleGrid.Text = "Danh sách đơn nhập";
            this.lblPurchaseTitleGrid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvPurchaseInvoices
            // 
            this.dgvPurchaseInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvPurchaseInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPurchaseInvoices.Location = new System.Drawing.Point(0, 32);
            this.dgvPurchaseInvoices.Name = "dgvPurchaseInvoices";
            this.dgvPurchaseInvoices.RowHeadersWidth = 51;
            this.dgvPurchaseInvoices.RowTemplate.Height = 24;
            this.dgvPurchaseInvoices.Size = new System.Drawing.Size(1455, 239);
            this.dgvPurchaseInvoices.TabIndex = 1;
            // 
            // Revenue_Profit_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1500, 850);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.cardOrderCount);
            this.Controls.Add(this.cardProfit);
            this.Controls.Add(this.cardPurchase);
            this.Controls.Add(this.cardRevenue);
            this.Controls.Add(this.panelTop);
            this.Name = "Revenue_Profit_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Doanh thu lợi nhuận";
            this.Load += new System.EventHandler(this.Revenue_Profit_Form_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            this.cardPurchase.ResumeLayout(false);
            this.cardPurchase.PerformLayout();
            this.cardProfit.ResumeLayout(false);
            this.cardProfit.PerformLayout();
            this.cardOrderCount.ResumeLayout(false);
            this.cardOrderCount.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesInvoices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseInvoices)).EndInit();
            this.ResumeLayout(false);
        }
    }
}