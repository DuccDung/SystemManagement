namespace SystemManagement
{
    partial class Court_Management_Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHeader;

        private System.Windows.Forms.Panel panelCourtForm;
        private System.Windows.Forms.Label lblCourtSectionTitle;
        private System.Windows.Forms.Label lblCourtCode;
        private System.Windows.Forms.TextBox txtCourtCode;
        private System.Windows.Forms.Label lblCourtName;
        private System.Windows.Forms.TextBox txtCourtName;
        private System.Windows.Forms.Label lblHourlyRate;
        private System.Windows.Forms.TextBox txtHourlyRate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblCourtNotes;
        private System.Windows.Forms.TextBox txtCourtNotes;

        private System.Windows.Forms.Button btnAddCourt;
        private System.Windows.Forms.Button btnUpdateCourt;
        private System.Windows.Forms.Button btnDeleteCourt;
        private System.Windows.Forms.Button btnRefreshCourt;

        private System.Windows.Forms.Panel panelCourtGrid;
        private System.Windows.Forms.Label lblTotalCourts;
        private System.Windows.Forms.DataGridView dgvCourts;

        private System.Windows.Forms.Panel panelPriceForm;
        private System.Windows.Forms.Label lblPriceSectionTitle;
        private System.Windows.Forms.Label lblSelectedCourt;
        private System.Windows.Forms.Label lblPriceType;
        private System.Windows.Forms.TextBox txtPriceType;
        private System.Windows.Forms.Label lblPriceAmount;
        private System.Windows.Forms.TextBox txtPriceAmount;
        private System.Windows.Forms.Label lblPriceIsActive;
        private System.Windows.Forms.ComboBox cboPriceIsActive;
        private System.Windows.Forms.Label lblPriceDescription;
        private System.Windows.Forms.TextBox txtPriceDescription;

        private System.Windows.Forms.Button btnAddPrice;
        private System.Windows.Forms.Button btnUpdatePrice;
        private System.Windows.Forms.Button btnDeletePrice;
        private System.Windows.Forms.Button btnRefreshPrice;

        private System.Windows.Forms.Panel panelPriceGrid;
        private System.Windows.Forms.Label lblTotalPrices;
        private System.Windows.Forms.DataGridView dgvCourtPrices;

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
            lblHeader = new Label();

            panelCourtForm = new Panel();
            lblCourtSectionTitle = new Label();
            lblCourtCode = new Label();
            txtCourtCode = new TextBox();
            lblCourtName = new Label();
            txtCourtName = new TextBox();
            lblHourlyRate = new Label();
            txtHourlyRate = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblCourtNotes = new Label();
            txtCourtNotes = new TextBox();
            btnAddCourt = new Button();
            btnUpdateCourt = new Button();
            btnDeleteCourt = new Button();
            btnRefreshCourt = new Button();

            panelCourtGrid = new Panel();
            lblTotalCourts = new Label();
            dgvCourts = new DataGridView();

            panelPriceForm = new Panel();
            lblPriceSectionTitle = new Label();
            lblSelectedCourt = new Label();
            lblPriceType = new Label();
            txtPriceType = new TextBox();
            lblPriceAmount = new Label();
            txtPriceAmount = new TextBox();
            lblPriceIsActive = new Label();
            cboPriceIsActive = new ComboBox();
            lblPriceDescription = new Label();
            txtPriceDescription = new TextBox();
            btnAddPrice = new Button();
            btnUpdatePrice = new Button();
            btnDeletePrice = new Button();
            btnRefreshPrice = new Button();

            panelPriceGrid = new Panel();
            lblTotalPrices = new Label();
            dgvCourtPrices = new DataGridView();

            panelTop.SuspendLayout();
            panelCourtForm.SuspendLayout();
            panelCourtGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourts).BeginInit();
            panelPriceForm.SuspendLayout();
            panelPriceGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourtPrices).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = System.Drawing.Color.White;
            panelTop.Controls.Add(lblHeader);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(1400, 80);
            panelTop.TabIndex = 0;

            // lblHeader
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            lblHeader.Location = new System.Drawing.Point(24, 20);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new System.Drawing.Size(294, 37);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Quản lý sân và giá sân";

            // panelCourtForm
            panelCourtForm.BackColor = System.Drawing.Color.White;
            panelCourtForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelCourtForm.Controls.Add(lblCourtSectionTitle);
            panelCourtForm.Controls.Add(lblCourtCode);
            panelCourtForm.Controls.Add(txtCourtCode);
            panelCourtForm.Controls.Add(lblCourtName);
            panelCourtForm.Controls.Add(txtCourtName);
            panelCourtForm.Controls.Add(lblHourlyRate);
            panelCourtForm.Controls.Add(txtHourlyRate);
            panelCourtForm.Controls.Add(lblStatus);
            panelCourtForm.Controls.Add(cboStatus);
            panelCourtForm.Controls.Add(lblCourtNotes);
            panelCourtForm.Controls.Add(txtCourtNotes);
            panelCourtForm.Controls.Add(btnAddCourt);
            panelCourtForm.Controls.Add(btnUpdateCourt);
            panelCourtForm.Controls.Add(btnDeleteCourt);
            panelCourtForm.Controls.Add(btnRefreshCourt);
            panelCourtForm.Location = new System.Drawing.Point(20, 96);
            panelCourtForm.Name = "panelCourtForm";
            panelCourtForm.Size = new System.Drawing.Size(1360, 180);
            panelCourtForm.TabIndex = 1;

            // lblCourtSectionTitle
            lblCourtSectionTitle.AutoSize = true;
            lblCourtSectionTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblCourtSectionTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            lblCourtSectionTitle.Location = new System.Drawing.Point(20, 14);
            lblCourtSectionTitle.Name = "lblCourtSectionTitle";
            lblCourtSectionTitle.Size = new System.Drawing.Size(181, 28);
            lblCourtSectionTitle.TabIndex = 0;
            lblCourtSectionTitle.Text = "Thông tin sân tập";

            // lblCourtCode
            lblCourtCode.AutoSize = true;
            lblCourtCode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCourtCode.Location = new System.Drawing.Point(20, 58);
            lblCourtCode.Name = "lblCourtCode";
            lblCourtCode.Size = new System.Drawing.Size(66, 23);
            lblCourtCode.TabIndex = 1;
            lblCourtCode.Text = "Mã sân";

            // txtCourtCode
            txtCourtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCourtCode.Location = new System.Drawing.Point(140, 54);
            txtCourtCode.Name = "txtCourtCode";
            txtCourtCode.Size = new System.Drawing.Size(220, 30);
            txtCourtCode.TabIndex = 2;

            // lblCourtName
            lblCourtName.AutoSize = true;
            lblCourtName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCourtName.Location = new System.Drawing.Point(390, 58);
            lblCourtName.Name = "lblCourtName";
            lblCourtName.Size = new System.Drawing.Size(68, 23);
            lblCourtName.TabIndex = 3;
            lblCourtName.Text = "Tên sân";

            // txtCourtName
            txtCourtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCourtName.Location = new System.Drawing.Point(500, 54);
            txtCourtName.Name = "txtCourtName";
            txtCourtName.Size = new System.Drawing.Size(280, 30);
            txtCourtName.TabIndex = 4;

            // lblHourlyRate
            lblHourlyRate.AutoSize = true;
            lblHourlyRate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblHourlyRate.Location = new System.Drawing.Point(810, 58);
            lblHourlyRate.Name = "lblHourlyRate";
            lblHourlyRate.Size = new System.Drawing.Size(91, 23);
            lblHourlyRate.TabIndex = 5;
            lblHourlyRate.Text = "Giá cơ bản";

            // txtHourlyRate
            txtHourlyRate.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtHourlyRate.Location = new System.Drawing.Point(930, 54);
            txtHourlyRate.Name = "txtHourlyRate";
            txtHourlyRate.Size = new System.Drawing.Size(180, 30);
            txtHourlyRate.TabIndex = 6;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblStatus.Location = new System.Drawing.Point(20, 102);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(92, 23);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Trạng thái";

            // cboStatus
            cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new System.Drawing.Point(140, 98);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new System.Drawing.Size(220, 31);
            cboStatus.TabIndex = 8;

            // lblCourtNotes
            lblCourtNotes.AutoSize = true;
            lblCourtNotes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCourtNotes.Location = new System.Drawing.Point(390, 102);
            lblCourtNotes.Name = "lblCourtNotes";
            lblCourtNotes.Size = new System.Drawing.Size(70, 23);
            lblCourtNotes.TabIndex = 9;
            lblCourtNotes.Text = "Ghi chú";

            // txtCourtNotes
            txtCourtNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCourtNotes.Location = new System.Drawing.Point(500, 98);
            txtCourtNotes.Multiline = true;
            txtCourtNotes.Name = "txtCourtNotes";
            txtCourtNotes.Size = new System.Drawing.Size(610, 56);
            txtCourtNotes.TabIndex = 10;

            // btnAddCourt
            btnAddCourt.BackColor = System.Drawing.Color.SeaGreen;
            btnAddCourt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddCourt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnAddCourt.ForeColor = System.Drawing.Color.White;
            btnAddCourt.Location = new System.Drawing.Point(1140, 18);
            btnAddCourt.Name = "btnAddCourt";
            btnAddCourt.Size = new System.Drawing.Size(180, 34);
            btnAddCourt.TabIndex = 11;
            btnAddCourt.Text = "Thêm sân";
            btnAddCourt.UseVisualStyleBackColor = false;
            btnAddCourt.Click += btnAddCourt_Click;

            // btnUpdateCourt
            btnUpdateCourt.BackColor = System.Drawing.Color.RoyalBlue;
            btnUpdateCourt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdateCourt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnUpdateCourt.ForeColor = System.Drawing.Color.White;
            btnUpdateCourt.Location = new System.Drawing.Point(1140, 58);
            btnUpdateCourt.Name = "btnUpdateCourt";
            btnUpdateCourt.Size = new System.Drawing.Size(180, 34);
            btnUpdateCourt.TabIndex = 12;
            btnUpdateCourt.Text = "Cập nhật sân";
            btnUpdateCourt.UseVisualStyleBackColor = false;
            btnUpdateCourt.Click += btnUpdateCourt_Click;

            // btnDeleteCourt
            btnDeleteCourt.BackColor = System.Drawing.Color.Firebrick;
            btnDeleteCourt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDeleteCourt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnDeleteCourt.ForeColor = System.Drawing.Color.White;
            btnDeleteCourt.Location = new System.Drawing.Point(1140, 98);
            btnDeleteCourt.Name = "btnDeleteCourt";
            btnDeleteCourt.Size = new System.Drawing.Size(180, 34);
            btnDeleteCourt.TabIndex = 13;
            btnDeleteCourt.Text = "Xóa sân";
            btnDeleteCourt.UseVisualStyleBackColor = false;
            btnDeleteCourt.Click += btnDeleteCourt_Click;

            // btnRefreshCourt
            btnRefreshCourt.BackColor = System.Drawing.Color.DimGray;
            btnRefreshCourt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefreshCourt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnRefreshCourt.ForeColor = System.Drawing.Color.White;
            btnRefreshCourt.Location = new System.Drawing.Point(1140, 138);
            btnRefreshCourt.Name = "btnRefreshCourt";
            btnRefreshCourt.Size = new System.Drawing.Size(180, 34);
            btnRefreshCourt.TabIndex = 14;
            btnRefreshCourt.Text = "Làm mới";
            btnRefreshCourt.UseVisualStyleBackColor = false;
            btnRefreshCourt.Click += btnRefreshCourt_Click;

            // panelCourtGrid
            panelCourtGrid.BackColor = System.Drawing.Color.White;
            panelCourtGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelCourtGrid.Controls.Add(dgvCourts);
            panelCourtGrid.Controls.Add(lblTotalCourts);
            panelCourtGrid.Location = new System.Drawing.Point(20, 292);
            panelCourtGrid.Name = "panelCourtGrid";
            panelCourtGrid.Size = new System.Drawing.Size(1360, 220);
            panelCourtGrid.TabIndex = 2;

            // lblTotalCourts
            lblTotalCourts.Dock = System.Windows.Forms.DockStyle.Top;
            lblTotalCourts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTotalCourts.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            lblTotalCourts.Location = new System.Drawing.Point(0, 0);
            lblTotalCourts.Name = "lblTotalCourts";
            lblTotalCourts.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            lblTotalCourts.Size = new System.Drawing.Size(1358, 40);
            lblTotalCourts.TabIndex = 0;
            lblTotalCourts.Text = "Tổng số sân: 0";
            lblTotalCourts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dgvCourts
            dgvCourts.Dock = System.Windows.Forms.DockStyle.Bottom;
            dgvCourts.Location = new System.Drawing.Point(0, 39);
            dgvCourts.Name = "dgvCourts";
            dgvCourts.RowHeadersWidth = 51;
            dgvCourts.Size = new System.Drawing.Size(1358, 179);
            dgvCourts.TabIndex = 1;
            dgvCourts.CellClick += dgvCourts_CellClick;

            // panelPriceForm
            panelPriceForm.BackColor = System.Drawing.Color.White;
            panelPriceForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelPriceForm.Controls.Add(lblPriceSectionTitle);
            panelPriceForm.Controls.Add(lblSelectedCourt);
            panelPriceForm.Controls.Add(lblPriceType);
            panelPriceForm.Controls.Add(txtPriceType);
            panelPriceForm.Controls.Add(lblPriceAmount);
            panelPriceForm.Controls.Add(txtPriceAmount);
            panelPriceForm.Controls.Add(lblPriceIsActive);
            panelPriceForm.Controls.Add(cboPriceIsActive);
            panelPriceForm.Controls.Add(lblPriceDescription);
            panelPriceForm.Controls.Add(txtPriceDescription);
            panelPriceForm.Controls.Add(btnAddPrice);
            panelPriceForm.Controls.Add(btnUpdatePrice);
            panelPriceForm.Controls.Add(btnDeletePrice);
            panelPriceForm.Controls.Add(btnRefreshPrice);
            panelPriceForm.Location = new System.Drawing.Point(20, 528);
            panelPriceForm.Name = "panelPriceForm";
            panelPriceForm.Size = new System.Drawing.Size(1360, 180);
            panelPriceForm.TabIndex = 3;

            // lblPriceSectionTitle
            lblPriceSectionTitle.AutoSize = true;
            lblPriceSectionTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblPriceSectionTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            lblPriceSectionTitle.Location = new System.Drawing.Point(20, 14);
            lblPriceSectionTitle.Name = "lblPriceSectionTitle";
            lblPriceSectionTitle.Size = new System.Drawing.Size(134, 28);
            lblPriceSectionTitle.TabIndex = 0;
            lblPriceSectionTitle.Text = "Loại giá sân";

            // lblSelectedCourt
            lblSelectedCourt.AutoSize = true;
            lblSelectedCourt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            lblSelectedCourt.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            lblSelectedCourt.Location = new System.Drawing.Point(180, 18);
            lblSelectedCourt.Name = "lblSelectedCourt";
            lblSelectedCourt.Size = new System.Drawing.Size(115, 23);
            lblSelectedCourt.TabIndex = 1;
            lblSelectedCourt.Text = "Chưa chọn sân";

            // lblPriceType
            lblPriceType.AutoSize = true;
            lblPriceType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblPriceType.Location = new System.Drawing.Point(20, 58);
            lblPriceType.Name = "lblPriceType";
            lblPriceType.Size = new System.Drawing.Size(74, 23);
            lblPriceType.TabIndex = 2;
            lblPriceType.Text = "Loại giá";

            // txtPriceType
            txtPriceType.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPriceType.Location = new System.Drawing.Point(140, 54);
            txtPriceType.Name = "txtPriceType";
            txtPriceType.Size = new System.Drawing.Size(250, 30);
            txtPriceType.TabIndex = 3;

            // lblPriceAmount
            lblPriceAmount.AutoSize = true;
            lblPriceAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblPriceAmount.Location = new System.Drawing.Point(420, 58);
            lblPriceAmount.Name = "lblPriceAmount";
            lblPriceAmount.Size = new System.Drawing.Size(81, 23);
            lblPriceAmount.TabIndex = 4;
            lblPriceAmount.Text = "Giá / giờ";

            // txtPriceAmount
            txtPriceAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPriceAmount.Location = new System.Drawing.Point(530, 54);
            txtPriceAmount.Name = "txtPriceAmount";
            txtPriceAmount.Size = new System.Drawing.Size(220, 30);
            txtPriceAmount.TabIndex = 5;

            // lblPriceIsActive
            lblPriceIsActive.AutoSize = true;
            lblPriceIsActive.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblPriceIsActive.Location = new System.Drawing.Point(780, 58);
            lblPriceIsActive.Name = "lblPriceIsActive";
            lblPriceIsActive.Size = new System.Drawing.Size(92, 23);
            lblPriceIsActive.TabIndex = 6;
            lblPriceIsActive.Text = "Trạng thái";

            // cboPriceIsActive
            cboPriceIsActive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboPriceIsActive.Font = new System.Drawing.Font("Segoe UI", 10F);
            cboPriceIsActive.FormattingEnabled = true;
            cboPriceIsActive.Location = new System.Drawing.Point(900, 54);
            cboPriceIsActive.Name = "cboPriceIsActive";
            cboPriceIsActive.Size = new System.Drawing.Size(210, 31);
            cboPriceIsActive.TabIndex = 7;

            // lblPriceDescription
            lblPriceDescription.AutoSize = true;
            lblPriceDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblPriceDescription.Location = new System.Drawing.Point(20, 104);
            lblPriceDescription.Name = "lblPriceDescription";
            lblPriceDescription.Size = new System.Drawing.Size(56, 23);
            lblPriceDescription.TabIndex = 8;
            lblPriceDescription.Text = "Mô tả";

            // txtPriceDescription
            txtPriceDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPriceDescription.Location = new System.Drawing.Point(140, 100);
            txtPriceDescription.Multiline = true;
            txtPriceDescription.Name = "txtPriceDescription";
            txtPriceDescription.Size = new System.Drawing.Size(970, 56);
            txtPriceDescription.TabIndex = 9;

            // btnAddPrice
            btnAddPrice.BackColor = System.Drawing.Color.SeaGreen;
            btnAddPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnAddPrice.ForeColor = System.Drawing.Color.White;
            btnAddPrice.Location = new System.Drawing.Point(1140, 18);
            btnAddPrice.Name = "btnAddPrice";
            btnAddPrice.Size = new System.Drawing.Size(180, 34);
            btnAddPrice.TabIndex = 10;
            btnAddPrice.Text = "Thêm loại giá";
            btnAddPrice.UseVisualStyleBackColor = false;
            btnAddPrice.Click += btnAddPrice_Click;

            // btnUpdatePrice
            btnUpdatePrice.BackColor = System.Drawing.Color.RoyalBlue;
            btnUpdatePrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdatePrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnUpdatePrice.ForeColor = System.Drawing.Color.White;
            btnUpdatePrice.Location = new System.Drawing.Point(1140, 58);
            btnUpdatePrice.Name = "btnUpdatePrice";
            btnUpdatePrice.Size = new System.Drawing.Size(180, 34);
            btnUpdatePrice.TabIndex = 11;
            btnUpdatePrice.Text = "Cập nhật loại giá";
            btnUpdatePrice.UseVisualStyleBackColor = false;
            btnUpdatePrice.Click += btnUpdatePrice_Click;

            // btnDeletePrice
            btnDeletePrice.BackColor = System.Drawing.Color.Firebrick;
            btnDeletePrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDeletePrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnDeletePrice.ForeColor = System.Drawing.Color.White;
            btnDeletePrice.Location = new System.Drawing.Point(1140, 98);
            btnDeletePrice.Name = "btnDeletePrice";
            btnDeletePrice.Size = new System.Drawing.Size(180, 34);
            btnDeletePrice.TabIndex = 12;
            btnDeletePrice.Text = "Xóa loại giá";
            btnDeletePrice.UseVisualStyleBackColor = false;
            btnDeletePrice.Click += btnDeletePrice_Click;

            // btnRefreshPrice
            btnRefreshPrice.BackColor = System.Drawing.Color.DimGray;
            btnRefreshPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefreshPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnRefreshPrice.ForeColor = System.Drawing.Color.White;
            btnRefreshPrice.Location = new System.Drawing.Point(1140, 138);
            btnRefreshPrice.Name = "btnRefreshPrice";
            btnRefreshPrice.Size = new System.Drawing.Size(180, 34);
            btnRefreshPrice.TabIndex = 13;
            btnRefreshPrice.Text = "Làm mới";
            btnRefreshPrice.UseVisualStyleBackColor = false;
            btnRefreshPrice.Click += btnRefreshPrice_Click;

            // panelPriceGrid
            panelPriceGrid.BackColor = System.Drawing.Color.White;
            panelPriceGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelPriceGrid.Controls.Add(dgvCourtPrices);
            panelPriceGrid.Controls.Add(lblTotalPrices);
            panelPriceGrid.Location = new System.Drawing.Point(20, 724);
            panelPriceGrid.Name = "panelPriceGrid";
            panelPriceGrid.Size = new System.Drawing.Size(1360, 220);
            panelPriceGrid.TabIndex = 4;

            // lblTotalPrices
            lblTotalPrices.Dock = System.Windows.Forms.DockStyle.Top;
            lblTotalPrices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTotalPrices.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
            lblTotalPrices.Location = new System.Drawing.Point(0, 0);
            lblTotalPrices.Name = "lblTotalPrices";
            lblTotalPrices.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            lblTotalPrices.Size = new System.Drawing.Size(1358, 40);
            lblTotalPrices.TabIndex = 0;
            lblTotalPrices.Text = "Tổng số loại giá: 0";
            lblTotalPrices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dgvCourtPrices
            dgvCourtPrices.Dock = System.Windows.Forms.DockStyle.Bottom;
            dgvCourtPrices.Location = new System.Drawing.Point(0, 39);
            dgvCourtPrices.Name = "dgvCourtPrices";
            dgvCourtPrices.RowHeadersWidth = 51;
            dgvCourtPrices.Size = new System.Drawing.Size(1358, 179);
            dgvCourtPrices.TabIndex = 1;
            dgvCourtPrices.CellClick += dgvCourtPrices_CellClick;

            // Court_Management_Form
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(1400, 960);
            Controls.Add(panelPriceGrid);
            Controls.Add(panelPriceForm);
            Controls.Add(panelCourtGrid);
            Controls.Add(panelCourtForm);
            Controls.Add(panelTop);
            Name = "Court_Management_Form";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Quản lý sân và giá sân";
            Load += Court_Management_Form_Load;

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelCourtForm.ResumeLayout(false);
            panelCourtForm.PerformLayout();
            panelCourtGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCourts).EndInit();
            panelPriceForm.ResumeLayout(false);
            panelPriceForm.PerformLayout();
            panelPriceGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCourtPrices).EndInit();
            ResumeLayout(false);
        }
    }
}