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

        private Label lblCourtCode;
        private Label lblCourtName;
        private Label lblHourlyRate;
        private Label lblBookingCode;
        private Label lblStartTime;
        private Label lblCustomerName;
        private Label lblCustomerPhone;
        private Label lblEmail;
        private Label lblAddress;
        private Label lblCustomerNotes;
        private Label lblDepositAmount;
        private Label lblBookingNotes;

        private TextBox txtCourtCode;
        private TextBox txtCourtName;
        private TextBox txtHourlyRate;
        private TextBox txtBookingCode;
        private TextBox txtStartTime;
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

            lblCourtCode = new Label();
            lblCourtName = new Label();
            lblHourlyRate = new Label();
            lblBookingCode = new Label();
            lblStartTime = new Label();
            lblCustomerName = new Label();
            lblCustomerPhone = new Label();
            lblEmail = new Label();
            lblAddress = new Label();
            lblCustomerNotes = new Label();
            lblDepositAmount = new Label();
            lblBookingNotes = new Label();

            txtCourtCode = new TextBox();
            txtCourtName = new TextBox();
            txtHourlyRate = new TextBox();
            txtBookingCode = new TextBox();
            txtStartTime = new TextBox();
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
            lblHeader.Size = new Size(406, 37);
            lblHeader.Text = "Nhận khách / Bắt đầu thuê sân";

            // 
            // lblSubHeader
            // 
            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubHeader.ForeColor = Color.DimGray;
            lblSubHeader.Location = new Point(26, 55);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Size = new Size(301, 21);
            lblSubHeader.Text = "Nhập nhanh thông tin khách và bắt đầu ca chơi";

            // 
            // panelBody
            // 
            panelBody.BackColor = Color.FromArgb(245, 247, 250);
            panelBody.Controls.Add(lblCourtCode);
            panelBody.Controls.Add(txtCourtCode);
            panelBody.Controls.Add(lblCourtName);
            panelBody.Controls.Add(txtCourtName);
            panelBody.Controls.Add(lblHourlyRate);
            panelBody.Controls.Add(txtHourlyRate);
            panelBody.Controls.Add(lblBookingCode);
            panelBody.Controls.Add(txtBookingCode);
            panelBody.Controls.Add(lblStartTime);
            panelBody.Controls.Add(txtStartTime);
            panelBody.Controls.Add(lblCustomerName);
            panelBody.Controls.Add(txtCustomerName);
            panelBody.Controls.Add(lblCustomerPhone);
            panelBody.Controls.Add(txtCustomerPhone);
            panelBody.Controls.Add(lblEmail);
            panelBody.Controls.Add(txtEmail);
            panelBody.Controls.Add(lblAddress);
            panelBody.Controls.Add(txtAddress);
            panelBody.Controls.Add(lblCustomerNotes);
            panelBody.Controls.Add(txtCustomerNotes);
            panelBody.Controls.Add(lblDepositAmount);
            panelBody.Controls.Add(txtDepositAmount);
            panelBody.Controls.Add(lblBookingNotes);
            panelBody.Controls.Add(txtBookingNotes);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Padding = new Padding(30, 24, 30, 10);

            int labelX = 30;
            int inputX = 190;
            int inputWidth = 360;
            int rowTop = 20;
            int rowGap = 44;
            int labelWidth = 135;
            int inputHeight = 30;

            ConfigureLabel(lblCourtCode, "Mã sân", labelX, rowTop, labelWidth);
            ConfigureTextBox(txtCourtCode, inputX, rowTop - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCourtName, "Tên sân", labelX, rowTop + rowGap, labelWidth);
            ConfigureTextBox(txtCourtName, inputX, rowTop + rowGap - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblHourlyRate, "Giá / giờ", labelX, rowTop + rowGap * 2, labelWidth);
            ConfigureTextBox(txtHourlyRate, inputX, rowTop + rowGap * 2 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblBookingCode, "Booking code", labelX, rowTop + rowGap * 3, labelWidth);
            ConfigureTextBox(txtBookingCode, inputX, rowTop + rowGap * 3 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblStartTime, "Giờ vào sân", labelX, rowTop + rowGap * 4, labelWidth);
            ConfigureTextBox(txtStartTime, inputX, rowTop + rowGap * 4 - 4, inputWidth, inputHeight, true);

            ConfigureLabel(lblCustomerName, "Tên khách", labelX, rowTop + rowGap * 5, labelWidth);
            ConfigureTextBox(txtCustomerName, inputX, rowTop + rowGap * 5 - 4, inputWidth, inputHeight, false);

            ConfigureLabel(lblCustomerPhone, "Số điện thoại", labelX, rowTop + rowGap * 6, labelWidth);
            ConfigureTextBox(txtCustomerPhone, inputX, rowTop + rowGap * 6 - 4, inputWidth, inputHeight, false);

            ConfigureLabel(lblEmail, "Email", labelX, rowTop + rowGap * 7, labelWidth);
            ConfigureTextBox(txtEmail, inputX, rowTop + rowGap * 7 - 4, inputWidth, inputHeight, false);

            ConfigureLabel(lblAddress, "Địa chỉ", labelX, rowTop + rowGap * 8, labelWidth);
            ConfigureTextBox(txtAddress, inputX, rowTop + rowGap * 8 - 4, inputWidth, inputHeight, false);

            ConfigureLabel(lblCustomerNotes, "Ghi chú KH", labelX, rowTop + rowGap * 9, labelWidth);
            ConfigureTextBox(txtCustomerNotes, inputX, rowTop + rowGap * 9 - 4, inputWidth, inputHeight, false);

            ConfigureLabel(lblDepositAmount, "Tiền cọc", labelX, rowTop + rowGap * 10, labelWidth);
            ConfigureTextBox(txtDepositAmount, inputX, rowTop + rowGap * 10 - 4, inputWidth, inputHeight, false);
            txtDepositAmount.Text = "0";

            ConfigureLabel(lblBookingNotes, "Ghi chú booking", labelX, rowTop + rowGap * 11, labelWidth);
            ConfigureTextBox(txtBookingNotes, inputX, rowTop + rowGap * 11 - 4, inputWidth, inputHeight, false);

            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.White;
            panelFooter.Controls.Add(btnStartBooking);
            panelFooter.Controls.Add(btnCancel);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Height = 80;
            panelFooter.Padding = new Padding(20);

            // 
            // btnStartBooking
            // 
            btnStartBooking.BackColor = Color.SeaGreen;
            btnStartBooking.FlatAppearance.BorderSize = 0;
            btnStartBooking.FlatStyle = FlatStyle.Flat;
            btnStartBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStartBooking.ForeColor = Color.White;
            btnStartBooking.Location = new Point(245, 18);
            btnStartBooking.Name = "btnStartBooking";
            btnStartBooking.Size = new Size(170, 42);
            btnStartBooking.TabIndex = 0;
            btnStartBooking.Text = "Bắt đầu thuê sân";
            btnStartBooking.UseVisualStyleBackColor = false;
            btnStartBooking.Click += btnStartBooking_Click;

            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(430, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 42);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // 
            // Booking_Start_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(620, 700);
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
            textBox.BackColor = isReadOnly ? Color.FromArgb(245, 245, 245) : Color.White;
        }
    }
}