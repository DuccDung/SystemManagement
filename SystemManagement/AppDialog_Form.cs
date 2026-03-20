using System;
using System.Drawing;
using System.Windows.Forms;

namespace SystemManagement
{
    public partial class AppDialog_Form : Form
    {
        public AppDialog_Form(
            string title,
            string message,
            string detail = "",
            string okText = "Đồng ý",
            string cancelText = "",
            Color? accentColor = null,
            bool showCancel = false)
        {
            InitializeComponent();
            AppAssets.ApplyFormIcon(this);
            lblTitle.Text = title;
            lblMessage.Text = message;
            txtDetail.Text = detail;

            btnOk.Text = okText;
            btnCancel.Text = string.IsNullOrWhiteSpace(cancelText) ? "Hủy" : cancelText;
            btnCancel.Visible = showCancel;

            Color color = accentColor ?? Color.FromArgb(24, 30, 54);
            panelTopBar.BackColor = color;
            lblTitle.ForeColor = color;
            btnOk.BackColor = color;

            if (string.IsNullOrWhiteSpace(detail))
            {
                txtDetail.Visible = false;
                panelBody.Height = 150;
                this.Height = 255;
            }
        }

        public static DialogResult ShowSuccess(string title, string message, string detail = "")
        {
            using (AppDialog_Form f = new AppDialog_Form(
                title,
                message,
                detail,
                "Đóng",
                "",
                Color.SeaGreen,
                false))
            {
                return f.ShowDialog();
            }
        }

        public static DialogResult ShowWarning(string title, string message, string detail = "")
        {
            using (AppDialog_Form f = new AppDialog_Form(
                title,
                message,
                detail,
                "Đã hiểu",
                "",
                Color.DarkOrange,
                false))
            {
                return f.ShowDialog();
            }
        }

        public static DialogResult ShowError(string title, string message, string detail = "")
        {
            using (AppDialog_Form f = new AppDialog_Form(
                title,
                message,
                detail,
                "Đóng",
                "",
                Color.IndianRed,
                false))
            {
                return f.ShowDialog();
            }
        }

        public static DialogResult ShowConfirm(string title, string message, string detail = "",
            string okText = "Xác nhận", string cancelText = "Hủy")
        {
            using (AppDialog_Form f = new AppDialog_Form(
                title,
                message,
                detail,
                okText,
                cancelText,
                Color.DodgerBlue,
                true))
            {
                return f.ShowDialog();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}