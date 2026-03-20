namespace SystemManagement
{
    partial class Purchase_History_Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Label lblSummary;

        private System.Windows.Forms.Panel panelMiddle;
        private System.Windows.Forms.DataGridView dgvInvoices;

        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblInvoiceInfo;
        private System.Windows.Forms.DataGridView dgvDetails;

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
            panelTop = new Panel();
            lblSummary = new Label();
            btnExportExcel = new Button();
            btnFilter = new Button();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            lblFrom = new Label();
            panelMiddle = new Panel();
            dgvInvoices = new DataGridView();
            panelBottom = new Panel();
            dgvDetails = new DataGridView();
            lblInvoiceInfo = new Label();
            panelTop.SuspendLayout();
            panelMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetails).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblSummary);
            panelTop.Controls.Add(btnExportExcel);
            panelTop.Controls.Add(btnFilter);
            panelTop.Controls.Add(dtpTo);
            panelTop.Controls.Add(dtpFrom);
            panelTop.Controls.Add(lblTo);
            panelTop.Controls.Add(lblFrom);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(3, 4, 3, 4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1400, 119);
            panelTop.TabIndex = 0;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(24, 30, 54);
            lblSummary.Location = new Point(28, 72);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(112, 23);
            lblSummary.TabIndex = 6;
            lblSummary.Text = "Tổng dữ liệu";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = Color.SeaGreen;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(1120, 28);
            btnExportExcel.Margin = new Padding(3, 4, 3, 4);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(160, 45);
            btnExportExcel.TabIndex = 5;
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.FromArgb(45, 56, 98);
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(934, 28);
            btnFilter.Margin = new Padding(3, 4, 3, 4);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(150, 45);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "Lọc dữ liệu";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Font = new Font("Segoe UI", 10F);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(600, 31);
            dtpTo.Margin = new Padding(3, 4, 3, 4);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(210, 30);
            dtpTo.TabIndex = 3;
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Font = new Font("Segoe UI", 10F);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(140, 31);
            dtpFrom.Margin = new Padding(3, 4, 3, 4);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(210, 30);
            dtpFrom.TabIndex = 2;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTo.Location = new Point(470, 35);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(86, 23);
            lblTo.TabIndex = 1;
            lblTo.Text = "Đến ngày";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFrom.Location = new Point(28, 35);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(75, 23);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ ngày";
            // 
            // panelMiddle
            // 
            panelMiddle.Controls.Add(dgvInvoices);
            panelMiddle.Dock = DockStyle.Top;
            panelMiddle.Location = new Point(0, 119);
            panelMiddle.Margin = new Padding(3, 4, 3, 4);
            panelMiddle.Name = "panelMiddle";
            panelMiddle.Padding = new Padding(20, 12, 20, 12);
            panelMiddle.Size = new Size(1400, 350);
            panelMiddle.TabIndex = 1;
            // 
            // dgvInvoices
            // 
            dgvInvoices.BackgroundColor = Color.White;
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoices.Dock = DockStyle.Fill;
            dgvInvoices.Location = new Point(20, 12);
            dgvInvoices.Margin = new Padding(3, 4, 3, 4);
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.RowHeadersWidth = 51;
            dgvInvoices.RowTemplate.Height = 24;
            dgvInvoices.Size = new Size(1360, 326);
            dgvInvoices.TabIndex = 0;
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(dgvDetails);
            panelBottom.Controls.Add(lblInvoiceInfo);
            panelBottom.Dock = DockStyle.Fill;
            panelBottom.Location = new Point(0, 469);
            panelBottom.Margin = new Padding(3, 4, 3, 4);
            panelBottom.Name = "panelBottom";
            panelBottom.Padding = new Padding(20, 12, 20, 25);
            panelBottom.Size = new Size(1400, 531);
            panelBottom.TabIndex = 2;
            // 
            // dgvDetails
            // 
            dgvDetails.BackgroundColor = Color.White;
            dgvDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetails.Dock = DockStyle.Fill;
            dgvDetails.Location = new Point(20, 112);
            dgvDetails.Margin = new Padding(3, 4, 3, 4);
            dgvDetails.Name = "dgvDetails";
            dgvDetails.RowHeadersWidth = 51;
            dgvDetails.RowTemplate.Height = 24;
            dgvDetails.Size = new Size(1360, 394);
            dgvDetails.TabIndex = 1;
            // 
            // lblInvoiceInfo
            // 
            lblInvoiceInfo.Dock = DockStyle.Top;
            lblInvoiceInfo.Font = new Font("Segoe UI", 10F);
            lblInvoiceInfo.ForeColor = Color.FromArgb(24, 30, 54);
            lblInvoiceInfo.Location = new Point(20, 12);
            lblInvoiceInfo.Name = "lblInvoiceInfo";
            lblInvoiceInfo.Size = new Size(1360, 100);
            lblInvoiceInfo.TabIndex = 0;
            lblInvoiceInfo.Text = "Thông tin hóa đơn";
            lblInvoiceInfo.Click += lblInvoiceInfo_Click;
            // 
            // Purchase_History_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 1000);
            Controls.Add(panelBottom);
            Controls.Add(panelMiddle);
            Controls.Add(panelTop);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Purchase_History_Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lịch sử nhập hàng";
            Load += Purchase_History_Form_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMiddle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            panelBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetails).EndInit();
            ResumeLayout(false);
        }
    }
}