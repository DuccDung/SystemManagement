using System.Drawing;
using System.Windows.Forms;

namespace SystemManagement
{
    partial class Login_Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblSystemTitle;

        private Panel panelLoginContainer;
        private Label lblLoginTitle;
        private Label lblLoginDescription;

        private Label lblUsername;
        private TextBox txtUsername;

        private Label lblPassword;
        private TextBox txtPassword;

        private CheckBox chkShowPassword;

        private Panel panelNote;
        private Label lblNoteTitle;
        private Label lblNoteContent;

        private Button btnLogin;
        private Button btnExit;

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
            panelHeader = new Panel();
            lblSystemTitle = new Label();
            panelLoginContainer = new Panel();
            lblLoginTitle = new Label();
            lblLoginDescription = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            panelNote = new Panel();
            lblNoteTitle = new Label();
            lblNoteContent = new Label();
            btnLogin = new Button();
            btnExit = new Button();
            panelHeader.SuspendLayout();
            panelLoginContainer.SuspendLayout();
            panelNote.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(15, 23, 42);
            panelHeader.Controls.Add(lblSystemTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(719, 92);
            panelHeader.TabIndex = 0;
            // 
            // lblSystemTitle
            // 
            lblSystemTitle.AutoSize = true;
            lblSystemTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSystemTitle.ForeColor = Color.White;
            lblSystemTitle.Location = new Point(35, 20);
            lblSystemTitle.Name = "lblSystemTitle";
            lblSystemTitle.Size = new Size(419, 41);
            lblSystemTitle.TabIndex = 0;
            lblSystemTitle.Text = "Đăng nhập hệ thống quản lý";
            // 
            // panelLoginContainer
            // 
            panelLoginContainer.BackColor = Color.White;
            panelLoginContainer.BorderStyle = BorderStyle.FixedSingle;
            panelLoginContainer.Controls.Add(lblLoginTitle);
            panelLoginContainer.Controls.Add(lblLoginDescription);
            panelLoginContainer.Controls.Add(lblUsername);
            panelLoginContainer.Controls.Add(txtUsername);
            panelLoginContainer.Controls.Add(lblPassword);
            panelLoginContainer.Controls.Add(txtPassword);
            panelLoginContainer.Controls.Add(chkShowPassword);
            panelLoginContainer.Controls.Add(panelNote);
            panelLoginContainer.Controls.Add(btnLogin);
            panelLoginContainer.Controls.Add(btnExit);
            panelLoginContainer.Location = new Point(100, 136);
            panelLoginContainer.Name = "panelLoginContainer";
            panelLoginContainer.Size = new Size(497, 483);
            panelLoginContainer.TabIndex = 1;
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLoginTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoginTitle.Location = new Point(30, 25);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(283, 37);
            lblLoginTitle.TabIndex = 0;
            lblLoginTitle.Text = "Đăng nhập tài khoản";
            // 
            // lblLoginDescription
            // 
            lblLoginDescription.AutoSize = true;
            lblLoginDescription.Font = new Font("Segoe UI", 9.5F);
            lblLoginDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblLoginDescription.Location = new Point(32, 70);
            lblLoginDescription.Name = "lblLoginDescription";
            lblLoginDescription.Size = new Size(335, 21);
            lblLoginDescription.TabIndex = 1;
            lblLoginDescription.Text = "Nhập thông tin đăng nhập để tiếp tục hệ thống";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
            lblUsername.Location = new Point(32, 120);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(128, 23);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Tên đăng nhập";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(32, 150);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tên đăng nhập";
            txtUsername.Size = new Size(430, 31);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassword.Location = new Point(32, 205);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(86, 23);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật khẩu";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(32, 235);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Nhập mật khẩu";
            txtPassword.Size = new Size(430, 31);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9.5F);
            chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
            chkShowPassword.Location = new Point(32, 285);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(155, 25);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Hiển thị mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // panelNote
            // 
            panelNote.BackColor = Color.FromArgb(248, 250, 252);
            panelNote.BorderStyle = BorderStyle.FixedSingle;
            panelNote.Controls.Add(lblNoteTitle);
            panelNote.Controls.Add(lblNoteContent);
            panelNote.Location = new Point(32, 325);
            panelNote.Name = "panelNote";
            panelNote.Size = new Size(430, 70);
            panelNote.TabIndex = 7;
            // 
            // lblNoteTitle
            // 
            lblNoteTitle.AutoSize = true;
            lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNoteTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblNoteTitle.Location = new Point(12, 8);
            lblNoteTitle.Name = "lblNoteTitle";
            lblNoteTitle.Size = new Size(110, 20);
            lblNoteTitle.TabIndex = 0;
            lblNoteTitle.Text = "Lưu ý bảo mật";
            // 
            // lblNoteContent
            // 
            lblNoteContent.AutoSize = true;
            lblNoteContent.Font = new Font("Segoe UI", 8.8F);
            lblNoteContent.ForeColor = Color.FromArgb(100, 116, 139);
            lblNoteContent.Location = new Point(12, 35);
            lblNoteContent.Name = "lblNoteContent";
            lblNoteContent.Size = new Size(348, 20);
            lblNoteContent.TabIndex = 1;
            lblNoteContent.Text = "Không chia sẻ thông tin đăng nhập cho người khác.";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(22, 163, 74);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(32, 415);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(205, 42);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(51, 65, 85);
            btnExit.Location = new Point(257, 415);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(205, 42);
            btnExit.TabIndex = 9;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Login_Form
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(719, 734);
            Controls.Add(panelLoginContainer);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login_Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Hệ thống quản lý";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelLoginContainer.ResumeLayout(false);
            panelLoginContainer.PerformLayout();
            panelNote.ResumeLayout(false);
            panelNote.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}