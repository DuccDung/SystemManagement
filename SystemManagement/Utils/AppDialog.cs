using System.Windows.Forms;

namespace SystemManagement
{
    public static class AppDialog
    {
        public static DialogResult Success(string title, string message, string detail = "")
        {
            return AppDialog_Form.ShowSuccess(title, message, detail);
        }

        public static DialogResult Warning(string title, string message, string detail = "")
        {
            return AppDialog_Form.ShowWarning(title, message, detail);
        }

        public static DialogResult Error(string title, string message, string detail = "")
        {
            return AppDialog_Form.ShowError(title, message, detail);
        }

        public static DialogResult Confirm(string title, string message, string detail = "",
            string okText = "Xác nhận", string cancelText = "Hủy")
        {
            return AppDialog_Form.ShowConfirm(title, message, detail, okText, cancelText);
        }
    }
}