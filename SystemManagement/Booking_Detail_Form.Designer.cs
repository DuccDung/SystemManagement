using System.Drawing;
using System.Windows.Forms;

namespace SystemManagement
{
    partial class Booking_Detail_Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblHeader;
        private Label lblSubHeader;

        private GroupBox grpBookingInfo;
        private Label lblBookingCode;
        private Label lblCourtCode;
        private Label lblCourtName;
        private Label lblHourlyRate;
        private Label lblCustomerName;
        private Label lblCustomerPhone;
        private Label lblStartTime;
        private Label lblCurrentTime;
        private Label lblDepositAmount;

        private TextBox txtBookingCode;
        private TextBox txtCourtCode;
        private TextBox txtCourtName;
        private TextBox txtHourlyRate;
        private TextBox txtCustomerName;
        private TextBox txtCustomerPhone;
        private TextBox txtStartTime;
        private TextBox txtCurrentTime;
        private TextBox txtDepositAmount;

        private GroupBox grpAddProduct;
        private Label lblSelectProduct;
        private ComboBox cboProducts;
        private Label lblProductStock;
        private Label lblProductPrice;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnAddProduct;

        private GroupBox grpOrderList;
        private DataGridView dgvOrderItems;

        private GroupBox grpPayment;
        private Panel panelPaymentHeader;
        private Label lblPaymentHeader;
        private Label lblPaymentSubHeader;

        private Label lblCourtPriceType;
        private ComboBox cboCourtPrice;
        private Label lblSelectedCourtPrice;

        private Label lblDurationMinutes;
        private Label lblDurationHours;
        private Label lblCourtAmount;
        private Label lblProductAmount;
        private Label lblDepositValue;
        private Label lblDiscountAmount;
        private Label lblSubtotalAmount;
        private Label lblPaymentMethod;
        private Label lblInvoiceNotes;

        private TextBox txtDurationMinutes;
        private TextBox txtDurationHours;
        private TextBox txtCourtAmount;
        private TextBox txtProductAmount;
        private TextBox txtDepositValue;
        private TextBox txtDiscountAmount;
        private TextBox txtSubtotalAmount;
        private ComboBox cboPaymentMethod;
        private TextBox txtInvoiceNotes;

        private Panel panelFinalAmountBox;
        private Label lblFinalCaption;
        private TextBox txtFinalAmount;

        private Panel panelFooter;
        private Button btnRefreshTime;
        private Button btnCheckout;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panelHeader = new Panel();
            lblHeader = new Label();
            lblSubHeader = new Label();

            grpBookingInfo = new GroupBox();
            lblBookingCode = new Label();
            lblCourtCode = new Label();
            lblCourtName = new Label();
            lblHourlyRate = new Label();
            lblCustomerName = new Label();
            lblCustomerPhone = new Label();
            lblStartTime = new Label();
            lblCurrentTime = new Label();
            lblDepositAmount = new Label();

            txtBookingCode = new TextBox();
            txtCourtCode = new TextBox();
            txtCourtName = new TextBox();
            txtHourlyRate = new TextBox();
            txtCustomerName = new TextBox();
            txtCustomerPhone = new TextBox();
            txtStartTime = new TextBox();
            txtCurrentTime = new TextBox();
            txtDepositAmount = new TextBox();

            grpAddProduct = new GroupBox();
            lblSelectProduct = new Label();
            cboProducts = new ComboBox();
            lblProductStock = new Label();
            lblProductPrice = new Label();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btnAddProduct = new Button();

            grpOrderList = new GroupBox();
            dgvOrderItems = new DataGridView();

            grpPayment = new GroupBox();
            panelPaymentHeader = new Panel();
            lblPaymentHeader = new Label();
            lblPaymentSubHeader = new Label();

            lblCourtPriceType = new Label();
            cboCourtPrice = new ComboBox();
            lblSelectedCourtPrice = new Label();

            lblDurationMinutes = new Label();
            lblDurationHours = new Label();
            lblCourtAmount = new Label();
            lblProductAmount = new Label();
            lblDepositValue = new Label();
            lblDiscountAmount = new Label();
            lblSubtotalAmount = new Label();

            txtDurationMinutes = new TextBox();
            txtDurationHours = new TextBox();
            txtCourtAmount = new TextBox();
            txtProductAmount = new TextBox();
            txtDepositValue = new TextBox();
            txtDiscountAmount = new TextBox();
            txtSubtotalAmount = new TextBox();

            lblPaymentMethod = new Label();
            lblInvoiceNotes = new Label();
            cboPaymentMethod = new ComboBox();
            txtInvoiceNotes = new TextBox();

            panelFinalAmountBox = new Panel();
            lblFinalCaption = new Label();
            txtFinalAmount = new TextBox();

            panelFooter = new Panel();
            btnRefreshTime = new Button();
            btnCheckout = new Button();
            btnClose = new Button();

            ((System.ComponentModel.ISupportInitialize)(numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dgvOrderItems)).BeginInit();
            SuspendLayout();

            // Form
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1400, 920);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(1200, 820);
            Name = "Booking_Detail_Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết booking";

            // panelHeader
            panelHeader.BackColor = Color.White;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1400, 90);
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lblHeader
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblHeader.Location = new Point(24, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(480, 41);
            lblHeader.Text = "Chi tiết đơn thuê sân & Order sản phẩm";

            // lblSubHeader
            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubHeader.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubHeader.Location = new Point(26, 55);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Size = new Size(610, 21);
            lblSubHeader.Text = "Theo dõi booking đang hoạt động, thêm sản phẩm và thực hiện thanh toán";

            panelHeader.Controls.Add(lblHeader);
            panelHeader.Controls.Add(lblSubHeader);

            // grpBookingInfo
            grpBookingInfo.BackColor = Color.White;
            grpBookingInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grpBookingInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpBookingInfo.Location = new Point(18, 108);
            grpBookingInfo.Name = "grpBookingInfo";
            grpBookingInfo.Size = new Size(470, 330);
            grpBookingInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            grpBookingInfo.TabStop = false;
            grpBookingInfo.Text = "Thông tin booking";

            // Labels booking
            SetupLabel(lblBookingCode, "Mã booking", 18, 36);
            SetupLabel(lblCourtCode, "Mã sân", 18, 68);
            SetupLabel(lblCourtName, "Tên sân", 18, 100);
            SetupLabel(lblHourlyRate, "Đơn giá / giờ", 18, 132);
            SetupLabel(lblCustomerName, "Khách hàng", 18, 164);
            SetupLabel(lblCustomerPhone, "Số điện thoại", 18, 196);
            SetupLabel(lblStartTime, "Giờ bắt đầu", 18, 228);
            SetupLabel(lblCurrentTime, "Giờ hiện tại", 18, 260);
            SetupLabel(lblDepositAmount, "Tiền cọc", 18, 292);

            // Textboxes booking
            SetupTextBox(txtBookingCode, 150, 32, 290, true);
            SetupTextBox(txtCourtCode, 150, 64, 290, true);
            SetupTextBox(txtCourtName, 150, 96, 290, true);
            SetupTextBox(txtHourlyRate, 150, 128, 290, true);
            SetupTextBox(txtCustomerName, 150, 160, 290, true);
            SetupTextBox(txtCustomerPhone, 150, 192, 290, true);
            SetupTextBox(txtStartTime, 150, 224, 290, true);
            SetupTextBox(txtCurrentTime, 150, 256, 290, true);
            SetupTextBox(txtDepositAmount, 150, 288, 290, true);

            grpBookingInfo.Controls.Add(lblBookingCode);
            grpBookingInfo.Controls.Add(lblCourtCode);
            grpBookingInfo.Controls.Add(lblCourtName);
            grpBookingInfo.Controls.Add(lblHourlyRate);
            grpBookingInfo.Controls.Add(lblCustomerName);
            grpBookingInfo.Controls.Add(lblCustomerPhone);
            grpBookingInfo.Controls.Add(lblStartTime);
            grpBookingInfo.Controls.Add(lblCurrentTime);
            grpBookingInfo.Controls.Add(lblDepositAmount);

            grpBookingInfo.Controls.Add(txtBookingCode);
            grpBookingInfo.Controls.Add(txtCourtCode);
            grpBookingInfo.Controls.Add(txtCourtName);
            grpBookingInfo.Controls.Add(txtHourlyRate);
            grpBookingInfo.Controls.Add(txtCustomerName);
            grpBookingInfo.Controls.Add(txtCustomerPhone);
            grpBookingInfo.Controls.Add(txtStartTime);
            grpBookingInfo.Controls.Add(txtCurrentTime);
            grpBookingInfo.Controls.Add(txtDepositAmount);

            // grpPayment
            grpPayment.BackColor = Color.White;
            grpPayment.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grpPayment.ForeColor = Color.FromArgb(30, 41, 59);
            grpPayment.Location = new Point(18, 454);
            grpPayment.Name = "grpPayment";
            grpPayment.Size = new Size(470, 420);
            grpPayment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            grpPayment.TabStop = false;
            grpPayment.Text = "Thông tin thanh toán";

            // panelPaymentHeader
            panelPaymentHeader.BackColor = Color.FromArgb(15, 23, 42);
            panelPaymentHeader.Location = new Point(14, 28);
            panelPaymentHeader.Name = "panelPaymentHeader";
            panelPaymentHeader.Size = new Size(442, 64);
            panelPaymentHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblPaymentHeader.AutoSize = true;
            lblPaymentHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPaymentHeader.ForeColor = Color.White;
            lblPaymentHeader.Location = new Point(14, 7);
            lblPaymentHeader.Text = "Tổng kết thanh toán";

            lblPaymentSubHeader.AutoSize = true;
            lblPaymentSubHeader.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
            lblPaymentSubHeader.ForeColor = Color.Gainsboro;
            lblPaymentSubHeader.Location = new Point(14, 34);
            lblPaymentSubHeader.Text = "Hiển thị đầy đủ tiền sân, sản phẩm, cọc, giảm giá và số tiền phải trả";

            panelPaymentHeader.Controls.Add(lblPaymentHeader);
            panelPaymentHeader.Controls.Add(lblPaymentSubHeader);

            // Court price controls
            SetupLabel(lblCourtPriceType, "Loại giá sân", 18, 108);

            cboCourtPrice.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCourtPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cboCourtPrice.Location = new Point(150, 104);
            cboCourtPrice.Name = "cboCourtPrice";
            cboCourtPrice.Size = new Size(290, 29);

            lblSelectedCourtPrice.AutoSize = true;
            lblSelectedCourtPrice.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            lblSelectedCourtPrice.ForeColor = Color.FromArgb(37, 99, 235);
            lblSelectedCourtPrice.Location = new Point(150, 138);
            lblSelectedCourtPrice.Name = "lblSelectedCourtPrice";
            lblSelectedCourtPrice.Size = new Size(192, 20);
            lblSelectedCourtPrice.Text = "Đơn giá áp dụng: 0 VNĐ/giờ";

            // Payment summary
            SetupLabel(lblDurationMinutes, "Số phút", 18, 172);
            SetupLabel(lblDurationHours, "Số giờ", 18, 204);
            SetupLabel(lblCourtAmount, "Tiền sân", 18, 236);
            SetupLabel(lblProductAmount, "Tiền sản phẩm", 18, 268);
            SetupLabel(lblDepositValue, "Tiền cọc", 18, 300);
            SetupLabel(lblDiscountAmount, "Giảm giá", 18, 332);
            SetupLabel(lblSubtotalAmount, "Tạm tính", 18, 364);

            SetupTextBox(txtDurationMinutes, 150, 168, 290, true);
            SetupTextBox(txtDurationHours, 150, 200, 290, true);
            SetupTextBox(txtCourtAmount, 150, 232, 290, true);
            SetupTextBox(txtProductAmount, 150, 264, 290, true);
            SetupTextBox(txtDepositValue, 150, 296, 290, true);
            SetupTextBox(txtDiscountAmount, 150, 328, 290, false);
            SetupTextBox(txtSubtotalAmount, 150, 360, 290, true);

            grpPayment.Controls.Add(panelPaymentHeader);
            grpPayment.Controls.Add(lblCourtPriceType);
            grpPayment.Controls.Add(cboCourtPrice);
            grpPayment.Controls.Add(lblSelectedCourtPrice);

            grpPayment.Controls.Add(lblDurationMinutes);
            grpPayment.Controls.Add(lblDurationHours);
            grpPayment.Controls.Add(lblCourtAmount);
            grpPayment.Controls.Add(lblProductAmount);
            grpPayment.Controls.Add(lblDepositValue);
            grpPayment.Controls.Add(lblDiscountAmount);
            grpPayment.Controls.Add(lblSubtotalAmount);

            grpPayment.Controls.Add(txtDurationMinutes);
            grpPayment.Controls.Add(txtDurationHours);
            grpPayment.Controls.Add(txtCourtAmount);
            grpPayment.Controls.Add(txtProductAmount);
            grpPayment.Controls.Add(txtDepositValue);
            grpPayment.Controls.Add(txtDiscountAmount);
            grpPayment.Controls.Add(txtSubtotalAmount);

            // panelFinalAmountBox
            panelFinalAmountBox.BackColor = Color.FromArgb(254, 242, 242);
            panelFinalAmountBox.BorderStyle = BorderStyle.FixedSingle;
            panelFinalAmountBox.Location = new Point(510, 624);
            panelFinalAmountBox.Name = "panelFinalAmountBox";
            panelFinalAmountBox.Size = new Size(430, 116);
            panelFinalAmountBox.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            lblFinalCaption.AutoSize = true;
            lblFinalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblFinalCaption.ForeColor = Color.FromArgb(185, 28, 28);
            lblFinalCaption.Location = new Point(16, 14);
            lblFinalCaption.Name = "lblFinalCaption";
            lblFinalCaption.Size = new Size(236, 23);
            lblFinalCaption.Text = "TỔNG TIỀN KHÁCH PHẢI TRẢ";

            txtFinalAmount.BackColor = Color.FromArgb(254, 242, 242);
            txtFinalAmount.BorderStyle = BorderStyle.None;
            txtFinalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            txtFinalAmount.ForeColor = Color.FromArgb(185, 28, 28);
            txtFinalAmount.Location = new Point(16, 52);
            txtFinalAmount.Name = "txtFinalAmount";
            txtFinalAmount.ReadOnly = true;
            txtFinalAmount.Size = new Size(390, 45);
            txtFinalAmount.TabStop = false;

            panelFinalAmountBox.Controls.Add(lblFinalCaption);
            panelFinalAmountBox.Controls.Add(txtFinalAmount);

            // grpAddProduct
            grpAddProduct.BackColor = Color.White;
            grpAddProduct.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grpAddProduct.ForeColor = Color.FromArgb(30, 41, 59);
            grpAddProduct.Location = new Point(510, 108);
            grpAddProduct.Name = "grpAddProduct";
            grpAddProduct.Size = new Size(872, 150);
            grpAddProduct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpAddProduct.TabStop = false;
            grpAddProduct.Text = "Thêm sản phẩm vào đơn";

            SetupLabel(lblSelectProduct, "Sản phẩm", 18, 38);
            SetupLabel(lblQuantity, "Số lượng", 640, 38);

            cboProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducts.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cboProducts.Location = new Point(18, 66);
            cboProducts.Name = "cboProducts";
            cboProducts.Size = new Size(600, 29);
            cboProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            numQuantity.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            numQuantity.Location = new Point(640, 66);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(90, 29);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 9999;
            numQuantity.Value = 1;
            numQuantity.TextAlign = HorizontalAlignment.Center;

            btnAddProduct.BackColor = Color.FromArgb(16, 185, 129);
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(748, 62);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(108, 36);
            btnAddProduct.Text = "Thêm";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            lblProductStock.AutoSize = true;
            lblProductStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblProductStock.ForeColor = Color.FromArgb(22, 163, 74);
            lblProductStock.Location = new Point(18, 110);
            lblProductStock.Name = "lblProductStock";
            lblProductStock.Size = new Size(84, 21);
            lblProductStock.Text = "Tồn kho: 0";

            lblProductPrice.AutoSize = true;
            lblProductPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblProductPrice.ForeColor = Color.FromArgb(37, 99, 235);
            lblProductPrice.Location = new Point(240, 110);
            lblProductPrice.Name = "lblProductPrice";
            lblProductPrice.Size = new Size(107, 21);
            lblProductPrice.Text = "Đơn giá: 0 VNĐ";

            grpAddProduct.Controls.Add(lblSelectProduct);
            grpAddProduct.Controls.Add(cboProducts);
            grpAddProduct.Controls.Add(lblQuantity);
            grpAddProduct.Controls.Add(numQuantity);
            grpAddProduct.Controls.Add(btnAddProduct);
            grpAddProduct.Controls.Add(lblProductStock);
            grpAddProduct.Controls.Add(lblProductPrice);

            // grpOrderList
            grpOrderList.BackColor = Color.White;
            grpOrderList.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grpOrderList.ForeColor = Color.FromArgb(30, 41, 59);
            grpOrderList.Location = new Point(510, 276);
            grpOrderList.Name = "grpOrderList";
            grpOrderList.Size = new Size(872, 332);
            grpOrderList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            grpOrderList.TabStop = false;
            grpOrderList.Text = "Danh sách sản phẩm đã order";

            dgvOrderItems.Location = new Point(14, 30);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.Size = new Size(844, 286);
            dgvOrderItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.BorderStyle = BorderStyle.None;

            grpOrderList.Controls.Add(dgvOrderItems);

            // Payment controls bottom right
            SetupLabel(lblPaymentMethod, "Phương thức", 960, 632);
            lblPaymentMethod.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cboPaymentMethod.Location = new Point(1088, 628);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(294, 29);
            cboPaymentMethod.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            SetupLabel(lblInvoiceNotes, "Ghi chú", 960, 674);
            lblInvoiceNotes.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            txtInvoiceNotes.BorderStyle = BorderStyle.FixedSingle;
            txtInvoiceNotes.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtInvoiceNotes.Location = new Point(1088, 670);
            txtInvoiceNotes.Multiline = true;
            txtInvoiceNotes.Name = "txtInvoiceNotes";
            txtInvoiceNotes.Size = new Size(294, 70);
            txtInvoiceNotes.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            txtInvoiceNotes.ScrollBars = ScrollBars.Vertical;

            // panelFooter
            panelFooter.BackColor = Color.White;
            panelFooter.Location = new Point(510, 832);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(872, 76);
            panelFooter.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            btnRefreshTime.BackColor = Color.FromArgb(37, 99, 235);
            btnRefreshTime.FlatAppearance.BorderSize = 0;
            btnRefreshTime.FlatStyle = FlatStyle.Flat;
            btnRefreshTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnRefreshTime.ForeColor = Color.White;
            btnRefreshTime.Location = new Point(352, 16);
            btnRefreshTime.Name = "btnRefreshTime";
            btnRefreshTime.Size = new Size(190, 42);
            btnRefreshTime.Text = "Cập nhật giờ hiện tại";
            btnRefreshTime.UseVisualStyleBackColor = false;
            btnRefreshTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnCheckout.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(560, 16);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(210, 42);
            btnCheckout.Text = "Thanh toán hóa đơn";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnClose.BackColor = Color.FromArgb(107, 114, 128);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(788, 16);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(70, 42);
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            panelFooter.Controls.Add(btnRefreshTime);
            panelFooter.Controls.Add(btnCheckout);
            panelFooter.Controls.Add(btnClose);

            // Add form controls
            Controls.Add(panelHeader);
            Controls.Add(grpBookingInfo);
            Controls.Add(grpPayment);
            Controls.Add(grpAddProduct);
            Controls.Add(grpOrderList);
            Controls.Add(panelFinalAmountBox);
            Controls.Add(lblPaymentMethod);
            Controls.Add(cboPaymentMethod);
            Controls.Add(lblInvoiceNotes);
            Controls.Add(txtInvoiceNotes);
            Controls.Add(panelFooter);

            ((System.ComponentModel.ISupportInitialize)(numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dgvOrderItems)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void SetupLabel(Label label, string text, int x, int y)
        {
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            label.ForeColor = Color.FromArgb(51, 65, 85);
            label.Location = new Point(x, y);
            label.Text = text;
        }

        private void SetupTextBox(TextBox textBox, int x, int y, int width, bool isReadOnly)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, 29);
            textBox.ReadOnly = isReadOnly;
            textBox.BackColor = isReadOnly ? Color.FromArgb(248, 250, 252) : Color.White;
        }
    }
}