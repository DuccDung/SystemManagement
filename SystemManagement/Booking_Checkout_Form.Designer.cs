using System.Drawing;
using System.Windows.Forms;

namespace SystemManagement
{
    partial class Booking_Checkout_Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblHeader;
        private Label lblSubHeader;

        private Panel panelBody;

        private Label lblBookingCode;
        private Label lblCourtCode;
        private Label lblCourtName;
        private Label lblHourlyRate;
        private Label lblCustomerName;
        private Label lblCustomerPhone;
        private Label lblStartTime;
        private Label lblCheckoutTime;
        private Label lblDepositAmount;
        private Label lblDurationMinutes;
        private Label lblDurationHours;
        private Label lblTotalAmount;
        private Label lblFinalAmount;

        private TextBox txtBookingCode;
        private TextBox txtCourtCode;
        private TextBox txtCourtName;
        private TextBox txtHourlyRate;
        private TextBox txtCustomerName;
        private TextBox txtCustomerPhone;
        private TextBox txtStartTime;
        private TextBox txtCheckoutTime;
        private TextBox txtDepositAmount;
        private TextBox txtDurationMinutes;
        private TextBox txtDurationHours;
        private TextBox txtTotalAmount;
        private TextBox txtFinalAmount;

        private Panel panelFooter;
        private Button btnRefreshNow;
        private Button btnCheckout;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblHeader = new Label();
            lblSubHeader = new Label();

            panelBody = new Panel();

            lblBookingCode = new Label();
            lblCourtCode = new Label();
            lblCourtName = new Label();
            lblHourlyRate = new Label();
            lblCustomerName = new Label();
            lblCustomerPhone = new Label();
            lblStartTime = new Label();
            lblCheckoutTime = new Label();
            lblDepositAmount = new Label();
            lblDurationMinutes = new Label();
            lblDurationHours = new Label();
            lblTotalAmount = new Label();
            lblFinalAmount = new Label();

            txtBookingCode = new TextBox();
            txtCourtCode = new TextBox();
            txtCourtName = new TextBox();
            txtHourlyRate = new TextBox();
            txtCustomerName = new TextBox();
            txtCustomerPhone = new TextBox();
            txtStartTime = new TextBox();
            txtCheckoutTime = new TextBox();
            txtDepositAmount = new TextBox();
            txtDurationMinutes = new TextBox();
            txtDurationHours = new TextBox();
            txtTotalAmount = new TextBox();
            txtFinalAmount = new TextBox();

            panelFooter = new Panel();
            btnRefreshNow = new Button();
            btnCheckout = new Button();
            btnCancel = new Button();

            panelHeader.SuspendLayout();
            panelBody.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();

            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Controls.Add(lblSubHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 90;
            panelHeader.Padding = new Padding(24, 18, 24, 12);

            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(24, 30, 54);
            lblHeader.Location = new Point(24, 14);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(278, 37);
            lblHeader.Text = "Trả sân / Thanh toán";

            // 
            // lblSubHeader
            // 
            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubHeader.ForeColor = Color.DimGray;
            lblSubHeader.Location = new Point(26, 55);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Size = new Size(306, 21);
            lblSubHeader.Text = "Xác nhận giờ ra sân và tính tiền cho khách";

            // 
            // panelBody
            // 
            panelBody.BackColor = Color.FromArgb(245, 247, 250);
            panelBody.Controls.Add(lblBookingCode);
            panelBody.Controls.Add(txtBookingCode);
            panelBody.Controls.Add(lblCourtCode);
            panelBody.Controls.Add(txtCourtCode);
            panelBody.Controls.Add(lblCourtName);
            panelBody.Controls.Add(txtCourtName);
            panelBody.Controls.Add(lblHourlyRate);
            panelBody.Controls.Add(txtHourlyRate);
            panelBody.Controls.Add(lblCustomerName);
            panelBody.Controls.Add(txtCustomerName);
            panelBody.Controls.Add(lblCustomerPhone);
            panelBody.Controls.Add(txtCustomerPhone);
            panelBody.Controls.Add(lblStartTime);
            panelBody.Controls.Add(txtStartTime);
            panelBody.Controls.Add(lblCheckoutTime);
            panelBody.Controls.Add(txtCheckoutTime);
            panelBody.Controls.Add(lblDepositAmount);
            panelBody.Controls.Add(txtDepositAmount);
            panelBody.Controls.Add(lblDurationMinutes);
            panelBody.Controls.Add(txtDurationMinutes);
            panelBody.Controls.Add(lblDurationHours);
            panelBody.Controls.Add(txtDurationHours);
            panelBody.Controls.Add(lblTotalAmount);
            panelBody.Controls.Add(txtTotalAmount);
            panelBody.Controls.Add(lblFinalAmount);
            panelBody.Controls.Add(txtFinalAmount);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Padding = new Padding(30, 24, 30, 10);

            int labelX = 30;
            int inputX = 200;
            int inputWidth = 350;
            int rowTop = 20;
            int rowGap = 42;
            int labelWidth = 145;
            int inputHeight = 30;

            ConfigureLabel(lblBookingCode, "Booking code", labelX, rowTop, labelWidth);
            ConfigureTextBox(txtBookingCode, inputX, rowTop - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCourtCode, "Mã sân", labelX, rowTop + rowGap, labelWidth);
            ConfigureTextBox(txtCourtCode, inputX, rowTop + rowGap - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCourtName, "Tên sân", labelX, rowTop + rowGap * 2, labelWidth);
            ConfigureTextBox(txtCourtName, inputX, rowTop + rowGap * 2 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblHourlyRate, "Giá / giờ", labelX, rowTop + rowGap * 3, labelWidth);
            ConfigureTextBox(txtHourlyRate, inputX, rowTop + rowGap * 3 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCustomerName, "Khách hàng", labelX, rowTop + rowGap * 4, labelWidth);
            ConfigureTextBox(txtCustomerName, inputX, rowTop + rowGap * 4 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCustomerPhone, "Số điện thoại", labelX, rowTop + rowGap * 5, labelWidth);
            ConfigureTextBox(txtCustomerPhone, inputX, rowTop + rowGap * 5 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblStartTime, "Giờ vào sân", labelX, rowTop + rowGap * 6, labelWidth);
            ConfigureTextBox(txtStartTime, inputX, rowTop + rowGap * 6 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCheckoutTime, "Giờ trả sân", labelX, rowTop + rowGap * 7, labelWidth);
            ConfigureTextBox(txtCheckoutTime, inputX, rowTop + rowGap * 7 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblDepositAmount, "Tiền cọc", labelX, rowTop + rowGap * 8, labelWidth);
            ConfigureTextBox(txtDepositAmount, inputX, rowTop + rowGap * 8 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblDurationMinutes, "Tổng phút", labelX, rowTop + rowGap * 9, labelWidth);
            ConfigureTextBox(txtDurationMinutes, inputX, rowTop + rowGap * 9 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblDurationHours, "Tổng giờ", labelX, rowTop + rowGap * 10, labelWidth);
            ConfigureTextBox(txtDurationHours, inputX, rowTop + rowGap * 10 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblTotalAmount, "Tổng tiền", labelX, rowTop + rowGap * 11, labelWidth);
            ConfigureTextBox(txtTotalAmount, inputX, rowTop + rowGap * 11 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblFinalAmount, "Khách cần trả", labelX, rowTop + rowGap * 12, labelWidth);
            ConfigureTextBox(txtFinalAmount, inputX, rowTop + rowGap * 12 - 4, inputWidth, inputHeight, true);
            txtFinalAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.White;
            panelFooter.Controls.Add(btnRefreshNow);
            panelFooter.Controls.Add(btnCheckout);
            panelFooter.Controls.Add(btnCancel);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Height = 82;
            panelFooter.Padding = new Padding(18);

            // 
            // btnRefreshNow
            // 
            btnRefreshNow.BackColor = Color.DodgerBlue;
            btnRefreshNow.FlatAppearance.BorderSize = 0;
            btnRefreshNow.FlatStyle = FlatStyle.Flat;
            btnRefreshNow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefreshNow.ForeColor = Color.White;
            btnRefreshNow.Location = new Point(18, 18);
            btnRefreshNow.Name = "btnRefreshNow";
            btnRefreshNow.Size = new Size(170, 42);
            btnRefreshNow.TabIndex = 0;
            btnRefreshNow.Text = "Cập nhật giờ hiện tại";
            btnRefreshNow.UseVisualStyleBackColor = false;
            btnRefreshNow.Click += btnRefreshNow_Click;

            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.SeaGreen;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(290, 18);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(170, 42);
            btnCheckout.TabIndex = 1;
            btnCheckout.Text = "Xác nhận thanh toán";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(475, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 42);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // 
            // Booking_Checkout_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 730);
            Controls.Add(panelBody);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Booking_Checkout_Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thanh toán";
            Load += Booking_Checkout_Form_Load;

            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void ConfigureLabel(Label label, string text, int x, int y, int width)
        {
            label.AutoSize = false;
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(60, 60, 60);
            label.Location = new Point(x, y);
            label.Size = new Size(width, 24);
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void ConfigureTextBox(TextBox textBox, int x, int y, int width, int height, bool isReadOnly)
        {
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, height);
            textBox.ReadOnly = isReadOnly;
            textBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            textBox.BackColor = Color.FromArgb(245, 245, 245);
        }
    }
}