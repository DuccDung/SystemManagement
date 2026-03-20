using System.Drawing;
using System.Windows.Forms;

namespace SystemManagement
{
    partial class AppDialog_Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTopBar;
        private Panel panelBody;
        private Label lblTitle;
        private Label lblMessage;
        private TextBox txtDetail;
        private Panel panelFooter;
        private Button btnOk;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTopBar = new Panel();
            panelBody = new Panel();
            lblTitle = new Label();
            lblMessage = new Label();
            txtDetail = new TextBox();
            panelFooter = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            panelBody.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelTopBar
            // 
            panelTopBar.BackColor = Color.FromArgb(24, 30, 54);
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Location = new Point(0, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(560, 8);
            panelTopBar.TabIndex = 2;
            // 
            // panelBody
            // 
            panelBody.BackColor = Color.White;
            panelBody.Controls.Add(lblTitle);
            panelBody.Controls.Add(lblMessage);
            panelBody.Controls.Add(txtDetail);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 8);
            panelBody.Name = "panelBody";
            panelBody.Padding = new Padding(24, 18, 24, 12);
            panelBody.Size = new Size(560, 371);
            panelBody.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 54);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(137, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thông báo";
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 10.5F);
            lblMessage.ForeColor = Color.FromArgb(40, 40, 40);
            lblMessage.Location = new Point(26, 58);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(508, 52);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Nội dung thông báo";
            // 
            // txtDetail
            // 
            txtDetail.BackColor = Color.FromArgb(248, 249, 252);
            txtDetail.BorderStyle = BorderStyle.FixedSingle;
            txtDetail.Font = new Font("Segoe UI", 9.5F);
            txtDetail.ForeColor = Color.DimGray;
            txtDetail.Location = new Point(26, 113);
            txtDetail.Multiline = true;
            txtDetail.Name = "txtDetail";
            txtDetail.ReadOnly = true;
            txtDetail.ScrollBars = ScrollBars.Vertical;
            txtDetail.Size = new Size(508, 229);
            txtDetail.TabIndex = 2;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.White;
            panelFooter.Controls.Add(btnOk);
            panelFooter.Controls.Add(btnCancel);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 379);
            panelFooter.Name = "panelFooter";
            panelFooter.Padding = new Padding(20, 12, 20, 12);
            panelFooter.Size = new Size(560, 70);
            panelFooter.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(24, 30, 54);
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(326, 14);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 38);
            btnOk.TabIndex = 0;
            btnOk.Text = "Đồng ý";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(434, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AppDialog_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(560, 449);
            Controls.Add(panelBody);
            Controls.Add(panelFooter);
            Controls.Add(panelTopBar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AppDialog_Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông báo hệ thống";
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}