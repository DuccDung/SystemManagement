using System;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
            AppAssets.ApplyFormIcon(this);
            this.Load += Login_Form_Load;
            this.Resize += Login_Form_Resize;
        }

        private void Login_Form_Load(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private void Login_Form_Resize(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            if (panelLoginContainer == null) return;

            panelLoginContainer.Left = (this.ClientSize.Width - panelLoginContainer.Width) / 2;
            panelLoginContainer.Top = 120;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên đăng nhập.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var user = db.MUsers.FirstOrDefault(x =>
                        x.Username == username &&
                        x.PasswordHash == password);

                    if (user == null)
                    {
                        Session.CurrentUser = null;

                        MessageBox.Show(
                            "Sai tên đăng nhập hoặc mật khẩu.",
                            "Lỗi đăng nhập",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        txtPassword.Clear();
                        txtPassword.Focus();
                        return;
                    }

                    if (!user.IsActive)
                    {
                        Session.CurrentUser = null;

                        MessageBox.Show(
                            "Tài khoản của bạn đã bị khóa hoặc ngưng hoạt động.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // LƯU USER ĐĂNG NHẬP VÀO SESSION
                    Session.CurrentUser = user;

                    this.Hide();

                    if (!string.IsNullOrWhiteSpace(user.Role) &&
                        user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        using (Main_Form mainForm = new Main_Form())
                        {
                            mainForm.ShowDialog();
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(user.Role) &&
                             user.Role.Equals("Staff", StringComparison.OrdinalIgnoreCase))
                    {
                        using (Main_Form mainForm = new Main_Form())
                        {
                            mainForm.ShowDialog();
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "Tài khoản không có quyền hợp lệ.",
                            "Lỗi phân quyền",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        Session.CurrentUser = null;
                    }

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Session.CurrentUser = null;

                MessageBox.Show(
                    "Không thể kết nối cơ sở dữ liệu.\n\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn thoát chương trình không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}