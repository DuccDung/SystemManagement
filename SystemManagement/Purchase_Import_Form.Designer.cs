using System.Windows.Forms;

namespace SystemManagement
{
    partial class Purchase_Import_Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblFormTitle;
        private Label lblFormDescription;

        private Panel panelMain;
        private Panel panelInvoiceInfo;
        private Panel panelGap;
        private Panel panelDetails;
        private Panel panelDetailToolbar;
        private Panel panelFooter;

        private Label lblSectionInfo;
        private Label lblInvoiceCode;
        private TextBox txtInvoiceCode;

        private Label lblSupplierName;
        private TextBox txtSupplierName;

        private Label lblSupplierPhone;
        private TextBox txtSupplierPhone;

        private Label lblImportDate;
        private DateTimePicker dtpImportDate;

        private Label lblCreatedBy;
        private Label lblCreatedByValue;

        private Label lblNotes;
        private TextBox txtNotes;

        private Label lblDetailsTitle;
        private Label lblDetailsDescription;
        private Button btnAddRow;

        private DataGridView dgvDetails;
        private DataGridViewComboBoxColumn colProduct;
        private DataGridViewTextBoxColumn colCurrentStock;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colUnitPrice;
        private DataGridViewTextBoxColumn colLineTotal;
        private DataGridViewButtonColumn colRemove;

        private Label lblTotalText;
        private Label lblTotalAmount;
        private Label lblFooterNote;
        private Button btnSave;
        private Button btnCancel;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblFormDescription = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.colProduct = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colCurrentStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lblFooterNote = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.panelDetailToolbar = new System.Windows.Forms.Panel();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.lblDetailsDescription = new System.Windows.Forms.Label();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.panelGap = new System.Windows.Forms.Panel();
            this.panelInvoiceInfo = new System.Windows.Forms.Panel();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblCreatedByValue = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.dtpImportDate = new System.Windows.Forms.DateTimePicker();
            this.lblImportDate = new System.Windows.Forms.Label();
            this.txtSupplierPhone = new System.Windows.Forms.TextBox();
            this.lblSupplierPhone = new System.Windows.Forms.Label();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.txtInvoiceCode = new System.Windows.Forms.TextBox();
            this.lblInvoiceCode = new System.Windows.Forms.Label();
            this.lblSectionInfo = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.panelDetailToolbar.SuspendLayout();
            this.panelInvoiceInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelHeader.Controls.Add(this.lblFormDescription);
            this.panelHeader.Controls.Add(this.lblFormTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1280, 120);
            this.panelHeader.TabIndex = 0;
            // 
            // lblFormDescription
            // 
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFormDescription.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblFormDescription.Location = new System.Drawing.Point(34, 74);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.Size = new System.Drawing.Size(454, 23);
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Tạo hóa đơn nhập hàng, cập nhật tồn kho và lưu chi tiết";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Location = new System.Drawing.Point(30, 22);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(230, 46);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Nhập hàng kho";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.panelMain.Controls.Add(this.panelDetails);
            this.panelMain.Controls.Add(this.panelGap);
            this.panelMain.Controls.Add(this.panelInvoiceInfo);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 120);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(1280, 680);
            this.panelMain.TabIndex = 1;
            // 
            // panelDetails
            // 
            this.panelDetails.BackColor = System.Drawing.Color.White;
            this.panelDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetails.Controls.Add(this.dgvDetails);
            this.panelDetails.Controls.Add(this.panelFooter);
            this.panelDetails.Controls.Add(this.panelDetailToolbar);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetails.Location = new System.Drawing.Point(20, 216);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Size = new System.Drawing.Size(1240, 444);
            this.panelDetails.TabIndex = 2;
            // 
            // dgvDetails
            // 
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetails.ColumnHeadersHeight = 42;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProduct,
            this.colCurrentStock,
            this.colQuantity,
            this.colUnitPrice,
            this.colLineTotal,
            this.colRemove});
            this.dgvDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetails.EnableHeadersVisualStyles = false;
            this.dgvDetails.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvDetails.Location = new System.Drawing.Point(0, 68);
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.RowHeadersWidth = 51;
            this.dgvDetails.RowTemplate.Height = 36;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvDetails.Size = new System.Drawing.Size(1238, 284);
            this.dgvDetails.TabIndex = 1;
            this.dgvDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetails_CellContentClick);
            this.dgvDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetails_CellValueChanged);
            this.dgvDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDetails_CurrentCellDirtyStateChanged);
            this.dgvDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvDetails_RowsRemoved);
            // 
            // colProduct
            // 
            this.colProduct.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProduct.FillWeight = 200F;
            this.colProduct.HeaderText = "Sản phẩm";
            this.colProduct.MinimumWidth = 250;
            this.colProduct.Name = "colProduct";
            this.colProduct.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colProduct.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colCurrentStock
            // 
            this.colCurrentStock.HeaderText = "Tồn hiện tại";
            this.colCurrentStock.MinimumWidth = 6;
            this.colCurrentStock.Name = "colCurrentStock";
            this.colCurrentStock.ReadOnly = true;
            this.colCurrentStock.Width = 130;
            // 
            // colQuantity
            // 
            this.colQuantity.HeaderText = "SL nhập";
            this.colQuantity.MinimumWidth = 6;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Width = 110;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.HeaderText = "Đơn giá nhập";
            this.colUnitPrice.MinimumWidth = 6;
            this.colUnitPrice.Name = "colUnitPrice";
            this.colUnitPrice.Width = 150;
            // 
            // colLineTotal
            // 
            this.colLineTotal.HeaderText = "Thành tiền";
            this.colLineTotal.MinimumWidth = 6;
            this.colLineTotal.Name = "colLineTotal";
            this.colLineTotal.ReadOnly = true;
            this.colLineTotal.Width = 150;
            // 
            // colRemove
            // 
            this.colRemove.HeaderText = "Thao tác";
            this.colRemove.MinimumWidth = 6;
            this.colRemove.Name = "colRemove";
            this.colRemove.Text = "Xóa";
            this.colRemove.UseColumnTextForButtonValue = true;
            this.colRemove.Width = 110;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.panelFooter.Controls.Add(this.lblFooterNote);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.lblTotalAmount);
            this.panelFooter.Controls.Add(this.lblTotalText);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 352);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1238, 90);
            this.panelFooter.TabIndex = 2;
            // 
            // lblFooterNote
            // 
            this.lblFooterNote.AutoSize = true;
            this.lblFooterNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooterNote.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFooterNote.Location = new System.Drawing.Point(24, 56);
            this.lblFooterNote.Name = "lblFooterNote";
            this.lblFooterNote.Size = new System.Drawing.Size(319, 20);
            this.lblFooterNote.TabIndex = 4;
            this.lblFooterNote.Text = "Lưu hóa đơn sẽ tự động cộng tồn kho sản phẩm.";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnCancel.Location = new System.Drawing.Point(1016, 21);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(190, 44);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(808, 21);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 44);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Lưu hóa đơn nhập";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblTotalAmount.Location = new System.Drawing.Point(155, 18);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(115, 40);
            this.lblTotalAmount.TabIndex = 1;
            this.lblTotalAmount.Text = "0 VNĐ";
            // 
            // lblTotalText
            // 
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalText.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotalText.Location = new System.Drawing.Point(24, 28);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(112, 23);
            this.lblTotalText.TabIndex = 0;
            this.lblTotalText.Text = "Tổng hóa đơn";
            // 
            // panelDetailToolbar
            // 
            this.panelDetailToolbar.BackColor = System.Drawing.Color.White;
            this.panelDetailToolbar.Controls.Add(this.btnAddRow);
            this.panelDetailToolbar.Controls.Add(this.lblDetailsDescription);
            this.panelDetailToolbar.Controls.Add(this.lblDetailsTitle);
            this.panelDetailToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDetailToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelDetailToolbar.Name = "panelDetailToolbar";
            this.panelDetailToolbar.Size = new System.Drawing.Size(1238, 68);
            this.panelDetailToolbar.TabIndex = 0;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddRow.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAddRow.FlatAppearance.BorderSize = 0;
            this.btnAddRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRow.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRow.ForeColor = System.Drawing.Color.White;
            this.btnAddRow.Location = new System.Drawing.Point(1071, 16);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(135, 36);
            this.btnAddRow.TabIndex = 2;
            this.btnAddRow.Text = "+ Thêm dòng";
            this.btnAddRow.UseVisualStyleBackColor = false;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // lblDetailsDescription
            // 
            this.lblDetailsDescription.AutoSize = true;
            this.lblDetailsDescription.Font = new System.Drawing.Font("Segoe UI", 9.2F);
            this.lblDetailsDescription.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDetailsDescription.Location = new System.Drawing.Point(22, 39);
            this.lblDetailsDescription.Name = "lblDetailsDescription";
            this.lblDetailsDescription.Size = new System.Drawing.Size(353, 21);
            this.lblDetailsDescription.TabIndex = 1;
            this.lblDetailsDescription.Text = "Chọn sản phẩm, nhập số lượng và đơn giá nhập.";
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDetailsTitle.Location = new System.Drawing.Point(20, 11);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(214, 28);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Chi tiết nhập sản phẩm";
            // 
            // panelGap
            // 
            this.panelGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGap.Location = new System.Drawing.Point(20, 200);
            this.panelGap.Name = "panelGap";
            this.panelGap.Size = new System.Drawing.Size(1240, 16);
            this.panelGap.TabIndex = 1;
            // 
            // panelInvoiceInfo
            // 
            this.panelInvoiceInfo.BackColor = System.Drawing.Color.White;
            this.panelInvoiceInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelInvoiceInfo.Controls.Add(this.txtNotes);
            this.panelInvoiceInfo.Controls.Add(this.lblNotes);
            this.panelInvoiceInfo.Controls.Add(this.lblCreatedByValue);
            this.panelInvoiceInfo.Controls.Add(this.lblCreatedBy);
            this.panelInvoiceInfo.Controls.Add(this.dtpImportDate);
            this.panelInvoiceInfo.Controls.Add(this.lblImportDate);
            this.panelInvoiceInfo.Controls.Add(this.txtSupplierPhone);
            this.panelInvoiceInfo.Controls.Add(this.lblSupplierPhone);
            this.panelInvoiceInfo.Controls.Add(this.txtSupplierName);
            this.panelInvoiceInfo.Controls.Add(this.lblSupplierName);
            this.panelInvoiceInfo.Controls.Add(this.txtInvoiceCode);
            this.panelInvoiceInfo.Controls.Add(this.lblInvoiceCode);
            this.panelInvoiceInfo.Controls.Add(this.lblSectionInfo);
            this.panelInvoiceInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInvoiceInfo.Location = new System.Drawing.Point(20, 20);
            this.panelInvoiceInfo.Name = "panelInvoiceInfo";
            this.panelInvoiceInfo.Size = new System.Drawing.Size(1240, 180);
            this.panelInvoiceInfo.TabIndex = 0;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotes.Location = new System.Drawing.Point(329, 130);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.PlaceholderText = "Ghi chú thêm về hóa đơn nhập (nếu có)";
            this.txtNotes.Size = new System.Drawing.Size(879, 30);
            this.txtNotes.TabIndex = 12;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNotes.Location = new System.Drawing.Point(325, 105);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(68, 21);
            this.lblNotes.TabIndex = 11;
            this.lblNotes.Text = "Ghi chú";
            // 
            // lblCreatedByValue
            // 
            this.lblCreatedByValue.AutoSize = true;
            this.lblCreatedByValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCreatedByValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCreatedByValue.Location = new System.Drawing.Point(24, 134);
            this.lblCreatedByValue.Name = "lblCreatedByValue";
            this.lblCreatedByValue.Size = new System.Drawing.Size(100, 23);
            this.lblCreatedByValue.TabIndex = 10;
            this.lblCreatedByValue.Text = "Người dùng";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCreatedBy.Location = new System.Drawing.Point(20, 105);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(133, 21);
            this.lblCreatedBy.TabIndex = 9;
            this.lblCreatedBy.Text = "Người tạo phiếu";
            // 
            // dtpImportDate
            // 
            this.dtpImportDate.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpImportDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpImportDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpImportDate.Location = new System.Drawing.Point(955, 69);
            this.dtpImportDate.Name = "dtpImportDate";
            this.dtpImportDate.Size = new System.Drawing.Size(253, 30);
            this.dtpImportDate.TabIndex = 8;
            // 
            // lblImportDate
            // 
            this.lblImportDate.AutoSize = true;
            this.lblImportDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblImportDate.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblImportDate.Location = new System.Drawing.Point(951, 44);
            this.lblImportDate.Name = "lblImportDate";
            this.lblImportDate.Size = new System.Drawing.Size(90, 21);
            this.lblImportDate.TabIndex = 7;
            this.lblImportDate.Text = "Ngày nhập";
            // 
            // txtSupplierPhone
            // 
            this.txtSupplierPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSupplierPhone.Location = new System.Drawing.Point(665, 69);
            this.txtSupplierPhone.Name = "txtSupplierPhone";
            this.txtSupplierPhone.PlaceholderText = "Số điện thoại nhà cung cấp";
            this.txtSupplierPhone.Size = new System.Drawing.Size(260, 30);
            this.txtSupplierPhone.TabIndex = 6;
            // 
            // lblSupplierPhone
            // 
            this.lblSupplierPhone.AutoSize = true;
            this.lblSupplierPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSupplierPhone.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSupplierPhone.Location = new System.Drawing.Point(661, 44);
            this.lblSupplierPhone.Name = "lblSupplierPhone";
            this.lblSupplierPhone.Size = new System.Drawing.Size(101, 21);
            this.lblSupplierPhone.TabIndex = 5;
            this.lblSupplierPhone.Text = "Điện thoại";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSupplierName.Location = new System.Drawing.Point(329, 69);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.PlaceholderText = "Nhập tên nhà cung cấp";
            this.txtSupplierName.Size = new System.Drawing.Size(306, 30);
            this.txtSupplierName.TabIndex = 4;
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSupplierName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSupplierName.Location = new System.Drawing.Point(325, 44);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(130, 21);
            this.lblSupplierName.TabIndex = 3;
            this.lblSupplierName.Text = "Nhà cung cấp";
            // 
            // txtInvoiceCode
            // 
            this.txtInvoiceCode.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtInvoiceCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtInvoiceCode.Location = new System.Drawing.Point(24, 69);
            this.txtInvoiceCode.Name = "txtInvoiceCode";
            this.txtInvoiceCode.ReadOnly = true;
            this.txtInvoiceCode.Size = new System.Drawing.Size(269, 30);
            this.txtInvoiceCode.TabIndex = 2;
            // 
            // lblInvoiceCode
            // 
            this.lblInvoiceCode.AutoSize = true;
            this.lblInvoiceCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceCode.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblInvoiceCode.Location = new System.Drawing.Point(20, 44);
            this.lblInvoiceCode.Name = "lblInvoiceCode";
            this.lblInvoiceCode.Size = new System.Drawing.Size(104, 21);
            this.lblInvoiceCode.TabIndex = 1;
            this.lblInvoiceCode.Text = "Mã hóa đơn";
            // 
            // lblSectionInfo
            // 
            this.lblSectionInfo.AutoSize = true;
            this.lblSectionInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSectionInfo.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSectionInfo.Location = new System.Drawing.Point(20, 12);
            this.lblSectionInfo.Name = "lblSectionInfo";
            this.lblSectionInfo.Size = new System.Drawing.Size(237, 28);
            this.lblSectionInfo.TabIndex = 0;
            this.lblSectionInfo.Text = "Thông tin hóa đơn nhập";
            // 
            // Purchase_Import_Form
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1200, 760);
            this.Name = "Purchase_Import_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập hàng";
            this.Load += new System.EventHandler(this.Purchase_Import_Form_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.panelDetailToolbar.ResumeLayout(false);
            this.panelDetailToolbar.PerformLayout();
            this.panelInvoiceInfo.ResumeLayout(false);
            this.panelInvoiceInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}