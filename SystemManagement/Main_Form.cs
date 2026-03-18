using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Main_Form : Form
    {
        public Main_Form()
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        private void Main_Form_Load(object sender, EventArgs e)
        {
            LoadWelcomeInfo();
            LoadCourts();
            HighlightActiveMenuButton(btnDashboard);
        }

        private void LoadWelcomeInfo()
        {
            if (Session.CurrentUser != null)
            {
                lblWelcome.Text = $"Xin chào, {Session.CurrentUser.FullName} ({Session.CurrentUser.Role})";
            }
            else
            {
                lblWelcome.Text = "Xin chào, người dùng";
            }
        }

        private void LoadCourts()
        {
            try
            {
                flowLayoutPanelCourts.SuspendLayout();
                flowLayoutPanelCourts.Controls.Clear();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var courtList = db.MCourts
                                      .OrderBy(c => c.CourtCode)
                                      .ToList();

                    if (courtList == null || courtList.Count == 0)
                    {
                        ShowEmptyMessage();
                        return;
                    }

                    foreach (var court in courtList)
                    {
                        Panel courtCard = CreateCourtCard(court);
                        flowLayoutPanelCourts.Controls.Add(courtCard);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách sân.\n\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flowLayoutPanelCourts.ResumeLayout();
            }
        }

        private void ShowEmptyMessage()
        {
            Panel emptyPanel = new Panel();
            emptyPanel.Size = new Size(500, 120);
            emptyPanel.Margin = new Padding(20);
            emptyPanel.BackColor = Color.White;
            emptyPanel.BorderStyle = BorderStyle.FixedSingle;

            Label lblEmptyTitle = new Label();
            lblEmptyTitle.Text = "Chưa có dữ liệu sân";
            lblEmptyTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblEmptyTitle.ForeColor = Color.FromArgb(24, 30, 54);
            lblEmptyTitle.AutoSize = true;
            lblEmptyTitle.Location = new Point(25, 22);

            Label lblEmptyDesc = new Label();
            lblEmptyDesc.Text = "Hiện tại hệ thống chưa có sân nào để hiển thị.";
            lblEmptyDesc.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblEmptyDesc.ForeColor = Color.DimGray;
            lblEmptyDesc.AutoSize = true;
            lblEmptyDesc.Location = new Point(26, 58);

            emptyPanel.Controls.Add(lblEmptyTitle);
            emptyPanel.Controls.Add(lblEmptyDesc);

            flowLayoutPanelCourts.Controls.Add(emptyPanel);
        }

        private Panel CreateCourtCard(MCourt court)
        {
            bool isActive = court.Status == 1;
            Color primaryColor = isActive ? Color.SeaGreen : Color.IndianRed;
            Color titleColor = Color.FromArgb(24, 30, 54);
            Color textColor = Color.FromArgb(50, 50, 50);
            Color subTextColor = Color.Gray;

            Panel card = new Panel();
            card.Size = new Size(420, 255);
            card.Margin = new Padding(14);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;
            card.Padding = new Padding(0);

            Panel topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 7;
            topBar.BackColor = primaryColor;

            Panel body = new Panel();
            body.Dock = DockStyle.Fill;
            body.Padding = new Padding(18, 16, 18, 16);
            body.BackColor = Color.White;

            Label lblCourtCode = new Label();
            lblCourtCode.Text = $"Sân {court.CourtCode}";
            lblCourtCode.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCourtCode.ForeColor = titleColor;
            lblCourtCode.AutoSize = true;
            lblCourtCode.Location = new Point(0, 0);

            Label lblCourtName = new Label();
            lblCourtName.Text = court.CourtName;
            lblCourtName.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblCourtName.ForeColor = textColor;
            lblCourtName.AutoEllipsis = true;
            lblCourtName.Location = new Point(0, 32);
            lblCourtName.Size = new Size(235, 24);

            Label lblStatus = new Label();
            lblStatus.Text = isActive ? "ĐANG HOẠT ĐỘNG" : "TẠM NGƯNG";
            lblStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.BackColor = primaryColor;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Size = new Size(128, 30);
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.Location = new Point(252, 4);

            Panel infoWrap = new Panel();
            infoWrap.Location = new Point(0, 70);
            infoWrap.Size = new Size(380, 120);
            infoWrap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            TableLayoutPanel infoTable = new TableLayoutPanel();
            infoTable.Dock = DockStyle.Fill;
            infoTable.ColumnCount = 2;
            infoTable.RowCount = 4;
            infoTable.BackColor = Color.FromArgb(248, 249, 252);
            infoTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            infoTable.Padding = new Padding(0);
            infoTable.Margin = new Padding(0);

            infoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            infoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            infoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            infoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            infoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            infoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            AddInfoRow(infoTable, 0, "ID sân", court.CourtId.ToString(), false);
            AddInfoRow(infoTable, 1, "Mã sân", court.CourtCode, false);
            AddInfoRow(infoTable, 2, "Tên sân", court.CourtName, false);
            AddInfoRow(infoTable, 3, "Giá / giờ", $"{court.HourlyRate:N0} VNĐ", true);

            infoWrap.Controls.Add(infoTable);

            Label lblNote = new Label();
            lblNote.Text = "Ghi chú: " + (string.IsNullOrWhiteSpace(court.Notes) ? "Không có" : court.Notes);
            lblNote.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblNote.ForeColor = subTextColor;
            lblNote.Location = new Point(0, 198);
            lblNote.Size = new Size(290, 42);
            lblNote.AutoEllipsis = true;

            Label lblAction = new Label();
            lblAction.Text = "Xem chi tiết  →";
            lblAction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAction.ForeColor = primaryColor;
            lblAction.AutoSize = true;
            lblAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblAction.Location = new Point(270, 205);
            lblAction.Cursor = Cursors.Hand;

            body.Controls.Add(lblCourtCode);
            body.Controls.Add(lblCourtName);
            body.Controls.Add(lblStatus);
            body.Controls.Add(infoWrap);
            body.Controls.Add(lblNote);
            body.Controls.Add(lblAction);

            card.Controls.Add(body);
            card.Controls.Add(topBar);

            AddCardClickEvent(card, court);

            return card;
        }

        private void AddInfoRow(TableLayoutPanel table, int rowIndex, string title, string value, bool highlightValue)
        {
            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Padding = new Padding(12, 0, 0, 0);
            lblTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblTitle.BackColor = Color.White;

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Dock = DockStyle.Fill;
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.Padding = new Padding(12, 0, 12, 0);
            lblValue.Font = highlightValue
                ? new Font("Segoe UI", 10F, FontStyle.Bold)
                : new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblValue.ForeColor = highlightValue ? Color.SeaGreen : Color.FromArgb(35, 35, 35);
            lblValue.BackColor = Color.White;
            lblValue.AutoEllipsis = true;

            table.Controls.Add(lblTitle, 0, rowIndex);
            table.Controls.Add(lblValue, 1, rowIndex);
        }

        private void AddCardClickEvent(Panel card, MCourt court)
        {
            Color normalColor = Color.White;
            Color hoverColor = Color.FromArgb(245, 249, 255);

            void showInfo(object? sender, EventArgs e)
            {
                string statusText = court.Status == 1 ? "Đang hoạt động" : "Tạm ngưng";

                MessageBox.Show(
                    $"ID sân: {court.CourtId}\n" +
                    $"Mã sân: {court.CourtCode}\n" +
                    $"Tên sân: {court.CourtName}\n" +
                    $"Giá theo giờ: {court.HourlyRate:N0} VNĐ\n" +
                    $"Trạng thái: {statusText}\n" +
                    $"Ghi chú: {(string.IsNullOrWhiteSpace(court.Notes) ? "Không có" : court.Notes)}",
                    "Thông tin sân",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            void mouseEnter(object? sender, EventArgs e)
            {
                card.BackColor = hoverColor;
                foreach (Control ctl in card.Controls)
                {
                    ctl.BackColor = hoverColor;
                }
            }

            void mouseLeave(object? sender, EventArgs e)
            {
                card.BackColor = normalColor;
                foreach (Control ctl in card.Controls)
                {
                    if (!(ctl is Panel top && top.Dock == DockStyle.Top))
                    {
                        ctl.BackColor = normalColor;
                    }
                }
            }

            card.Click += showInfo;
            card.MouseEnter += mouseEnter;
            card.MouseLeave += mouseLeave;

            RegisterChildEvents(card, showInfo, mouseEnter, mouseLeave);
        }

        private void RegisterChildEvents(Control parent, EventHandler clickHandler, EventHandler enterHandler, EventHandler leaveHandler)
        {
            foreach (Control control in parent.Controls)
            {
                control.Click += clickHandler;
                control.MouseEnter += enterHandler;
                control.MouseLeave += leaveHandler;

                if (control.HasChildren)
                {
                    RegisterChildEvents(control, clickHandler, enterHandler, leaveHandler);
                }
            }
        }

        private void HighlightActiveMenuButton(Button activeButton)
        {
            Button[] menuButtons = { btnDashboard, btnBooking, btnCustomers, btnLogout };

            foreach (Button btn in menuButtons)
            {
                btn.BackColor = Color.FromArgb(24, 30, 54);
                btn.ForeColor = Color.White;
            }

            activeButton.BackColor = Color.FromArgb(45, 56, 98);
            activeButton.ForeColor = Color.White;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();

                Login_Form loginForm = new Login_Form();
                loginForm.ShowDialog();

                this.Close();
            }
        }
    }
}