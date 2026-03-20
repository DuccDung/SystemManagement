using System.Drawing;
using System.Windows.Forms;

namespace SystemManagement
{
    partial class Booking_Start_Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblHeader;
        private Label lblSubHeader;

        private Panel panelBody;

        private GroupBox grpCourtInfo;
        private Label lblCourtCode;
        private Label lblCourtName;
        private Label lblHourlyRate;
        private Label lblCourtPrices;
        private Label lblBookingCode;
        private Label lblStartTime;

        private TextBox txtCourtCode;
        private TextBox txtCourtName;
        private TextBox txtHourlyRate;
        private TextBox txtCourtPrices;
        private TextBox txtBookingCode;
        private TextBox txtStartTime;

        private GroupBox grpCustomerInfo;
        private Label lblCustomerName;
        private Label lblCustomerPhone;
        private Label lblEmail;
        private Label lblAddress;
        private Label lblCustomerNotes;
        private Label lblDepositAmount;
        private Label lblBookingNotes;

        private TextBox txtCustomerName;
        private TextBox txtCustomerPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtCustomerNotes;
        private TextBox txtDepositAmount;
        private TextBox txtBookingNotes;

        private Panel panelFooter;
        private Button btnStartBooking;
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

            grpCourtInfo = new GroupBox();
            lblCourtCode = new Label();
            lblCourtName = new Label();
            lblHourlyRate = new Label();
            lblCourtPrices = new Label();
            lblBookingCode = new Label();
            lblStartTime = new Label();

            txtCourtCode = new TextBox();
            txtCourtName = new TextBox();
            txtHourlyRate = new TextBox();
            txtCourtPrices = new TextBox();
            txtBookingCode = new TextBox();
            txtStartTime = new TextBox();

            grpCustomerInfo = new GroupBox();
            lblCustomerName = new Label();
            lblCustomerPhone = new Label();
            lblEmail = new Label();
            lblAddress = new Label();
            lblCustomerNotes = new Label();
            lblDepositAmount = new Label();
            lblBookingNotes = new Label();

            txtCustomerName = new TextBox();
            txtCustomerPhone = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox();
            txtCustomerNotes = new TextBox();
            txtDepositAmount = new TextBox();
            txtBookingNotes = new TextBox();

            panelFooter = new Panel();
            btnStartBooking = new Button();
            btnCancel = new Button();

            panelHeader.SuspendLayout();
            panelBody.SuspendLayout();
            grpCourtInfo.SuspendLayout();
            grpCustomerInfo.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();

            // panelHeader
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Controls.Add(lblSubHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 90;
            panelHeader.Padding = new Padding(24, 18, 24, 12);

            // lblHeader
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(24, 30, 54);
            lblHeader.Location = new Point(24, 14);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(406, 37);
            lblHeader.Text = "Nhận khách / Bắt đầu thuê sân";

            // lblSubHeader
            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubHeader.ForeColor = Color.DimGray;
            lblSubHeader.Location = new Point(26, 55);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Size = new Size(474, 21);
            lblSubHeader.Text = "Hiển thị thông tin sân và toàn bộ loại giá, chọn giá khi thanh toán sau";

            // panelBody
            panelBody.BackColor = Color.FromArgb(245, 247, 250);
            panelBody.Controls.Add(grpCourtInfo);
            panelBody.Controls.Add(grpCustomerInfo);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Padding = new Padding(18, 16, 18, 8);

            // grpCourtInfo
            grpCourtInfo.BackColor = Color.White;
            grpCourtInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCourtInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpCourtInfo.Location = new Point(18, 16);
            grpCourtInfo.Name = "grpCourtInfo";
            grpCourtInfo.Size = new Size(704, 300);
            grpCourtInfo.TabStop = false;
            grpCourtInfo.Text = "Thông tin sân và booking";

            SetupLabel(lblCourtCode, "Mã sân", 20, 38, 130);
            SetupTextBox(txtCourtCode, 170, 34, 220, 29, true);

            SetupLabel(lblCourtName, "Tên sân", 20, 74, 130);
            SetupTextBox(txtCourtName, 170, 70, 500, 29, true);

            SetupLabel(lblHourlyRate, "Giá cơ bản", 20, 110, 130);
            SetupTextBox(txtHourlyRate, 170, 106, 220, 29, true);

            SetupLabel(lblBookingCode, "Booking code", 20, 146, 130);
            SetupTextBox(txtBookingCode, 170, 142, 220, 29, true);

            SetupLabel(lblStartTime, "Giờ vào sân", 20, 182, 130);
            SetupTextBox(txtStartTime, 170, 178, 220, 29, true);

            SetupLabel(lblCourtPrices, "Các loại giá", 20, 218, 130);

            txtCourtPrices.Location = new Point(170, 214);
            txtCourtPrices.Size = new Size(500, 68);
            txtCourtPrices.Multiline = true;
            txtCourtPrices.ScrollBars = ScrollBars.Vertical;
            txtCourtPrices.ReadOnly = true;
            txtCourtPrices.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtCourtPrices.BackColor = Color.FromArgb(248, 250, 252);

            grpCourtInfo.Controls.Add(lblCourtCode);
            grpCourtInfo.Controls.Add(txtCourtCode);
            grpCourtInfo.Controls.Add(lblCourtName);
            grpCourtInfo.Controls.Add(txtCourtName);
            grpCourtInfo.Controls.Add(lblHourlyRate);
            grpCourtInfo.Controls.Add(txtHourlyRate);
            grpCourtInfo.Controls.Add(lblBookingCode);
            grpCourtInfo.Controls.Add(txtBookingCode);
            grpCourtInfo.Controls.Add(lblStartTime);
            grpCourtInfo.Controls.Add(txtStartTime);
            grpCourtInfo.Controls.Add(lblCourtPrices);
            grpCourtInfo.Controls.Add(txtCourtPrices);

            // grpCustomerInfo
            grpCustomerInfo.BackColor = Color.White;
            grpCustomerInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCustomerInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpCustomerInfo.Location = new Point(18, 328);
            grpCustomerInfo.Name = "grpCustomerInfo";
            grpCustomerInfo.Size = new Size(704, 324);
            grpCustomerInfo.TabStop = false;
            grpCustomerInfo.Text = "Thông tin khách hàng";

            SetupLabel(lblCustomerName, "Tên khách", 20, 38, 130);
            SetupTextBox(txtCustomerName, 170, 34, 500, 29, false);

            SetupLabel(lblCustomerPhone, "Số điện thoại", 20, 74, 130);
            SetupTextBox(txtCustomerPhone, 170, 70, 220, 29, false);

            SetupLabel(lblEmail, "Email", 20, 110, 130);
            SetupTextBox(txtEmail, 170, 106, 500, 29, false);

            SetupLabel(lblAddress, "Địa chỉ", 20, 146, 130);
            SetupTextBox(txtAddress, 170, 142, 500, 29, false);

            SetupLabel(lblCustomerNotes, "Ghi chú KH", 20, 182, 130);
            SetupTextBox(txtCustomerNotes, 170, 178, 500, 29, false);

            SetupLabel(lblDepositAmount, "Tiền cọc", 20, 218, 130);
            SetupTextBox(txtDepositAmount, 170, 214, 220, 29, false);
            txtDepositAmount.Text = "0";

            SetupLabel(lblBookingNotes, "Ghi chú booking", 20, 254, 130);
            SetupTextBox(txtBookingNotes, 170, 250, 500, 29, false);

            grpCustomerInfo.Controls.Add(lblCustomerName);
            grpCustomerInfo.Controls.Add(txtCustomerName);
            grpCustomerInfo.Controls.Add(lblCustomerPhone);
            grpCustomerInfo.Controls.Add(txtCustomerPhone);
            grpCustomerInfo.Controls.Add(lblEmail);
            grpCustomerInfo.Controls.Add(txtEmail);
            grpCustomerInfo.Controls.Add(lblAddress);
            grpCustomerInfo.Controls.Add(txtAddress);
            grpCustomerInfo.Controls.Add(lblCustomerNotes);
            grpCustomerInfo.Controls.Add(txtCustomerNotes);
            grpCustomerInfo.Controls.Add(lblDepositAmount);
            grpCustomerInfo.Controls.Add(txtDepositAmount);
            grpCustomerInfo.Controls.Add(lblBookingNotes);
            grpCustomerInfo.Controls.Add(txtBookingNotes);

            // panelFooter
            panelFooter.BackColor = Color.White;
            panelFooter.Controls.Add(btnStartBooking);
            panelFooter.Controls.Add(btnCancel);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Height = 76;
            panelFooter.Padding = new Padding(20);

            // btnStartBooking
            btnStartBooking.BackColor = Color.SeaGreen;
            btnStartBooking.FlatAppearance.BorderSize = 0;
            btnStartBooking.FlatStyle = FlatStyle.Flat;
            btnStartBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStartBooking.ForeColor = Color.White;
            btnStartBooking.Location = new Point(360, 17);
            btnStartBooking.Name = "btnStartBooking";
            btnStartBooking.Size = new Size(190, 42);
            btnStartBooking.TabIndex = 0;
            btnStartBooking.Text = "Bắt đầu thuê sân";
            btnStartBooking.UseVisualStyleBackColor = false;
            btnStartBooking.Click += btnStartBooking_Click;

            // btnCancel
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(566, 17);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 42);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // Booking_Start_Form
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(740, 750);
            Controls.Add(panelBody);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Booking_Start_Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bắt đầu thuê sân";
            Load += Booking_Start_Form_Load;

            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelBody.ResumeLayout(false);
            grpCourtInfo.ResumeLayout(false);
            grpCourtInfo.PerformLayout();
            grpCustomerInfo.ResumeLayout(false);
            grpCustomerInfo.PerformLayout();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void SetupLabel(Label label, string text, int x, int y, int width)
        {
            label.AutoSize = false;
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(60, 60, 60);
            label.Location = new Point(x, y);
            label.Size = new Size(width, 24);
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void SetupTextBox(TextBox textBox, int x, int y, int width, int height, bool isReadOnly)
        {
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, height);
            textBox.ReadOnly = isReadOnly;
            textBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            textBox.BackColor = isReadOnly ? Color.FromArgb(245, 245, 245) : Color.White;
        }
    }
}