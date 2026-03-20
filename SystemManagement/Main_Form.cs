using Microsoft.EntityFrameworkCore;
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
            ApplyBranding();

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        private void ApplyBranding()
        {
            AppAssets.ApplyFormIcon(this);
        }

        private void Main_Form_Load(object sender, EventArgs e)
        {
            LoadWelcomeInfo();
            ApplyRolePermissions();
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
                lblTitle.Text = "Tổng quan sân tập";

                flowLayoutPanelCourts.SuspendLayout();
                flowLayoutPanelCourts.Controls.Clear();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var courtList = db.MCourts
                                      .Include(c => c.MCourtPrices)
                                      .OrderBy(c => c.CourtCode)
                                      .ToList();

                    var activeBookings = db.MBookings
                                           .Where(b => b.Status == 1)
                                           .ToList();

                    if (courtList == null || courtList.Count == 0)
                    {
                        ShowEmptyMessage();
                        return;
                    }

                    foreach (var court in courtList)
                    {
                        var currentBooking = activeBookings.FirstOrDefault(b => b.CourtId == court.CourtId);
                        bool isCurrentlyBooked = currentBooking != null;

                        Panel courtCard = CreateCourtCard(court, isCurrentlyBooked, currentBooking);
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
        private string BuildCourtPricesText(MCourt court)
        {
            if (court.MCourtPrices == null || court.MCourtPrices.Count == 0)
                return $"• Giá mặc định: {court.HourlyRate:N0} VNĐ/giờ";

            var activePrices = court.MCourtPrices
                .Where(x => x.IsActive)
                .OrderBy(x => x.PriceType)
                .ToList();

            if (activePrices.Count == 0)
                return $"• Giá mặc định: {court.HourlyRate:N0} VNĐ/giờ";

            var lines = activePrices
                .Select(x => $"• {x.PriceType}: {x.PriceAmount:N0} VNĐ/giờ");

            return string.Join(Environment.NewLine, lines);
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

        private Panel CreateCourtCard(MCourt court, bool isCurrentlyBooked, MBooking? currentBooking)
        {
            bool isActive = court.Status == 1;

            Color primaryColor;
            Color titleColor = Color.FromArgb(24, 30, 54);
            Color textColor = Color.FromArgb(50, 50, 50);
            Color subTextColor = Color.Gray;
            Color cardBackColor = Color.White;
            string statusText = "";

            if (!isActive)
            {
                primaryColor = Color.IndianRed;
                statusText = "TẠM NGƯNG";
                cardBackColor = Color.FromArgb(255, 250, 250);
            }
            else if (isCurrentlyBooked)
            {
                primaryColor = Color.FromArgb(46, 204, 113);
                statusText = "ĐANG CÓ KHÁCH";
                cardBackColor = Color.FromArgb(235, 255, 240);
            }
            else
            {
                primaryColor = Color.SeaGreen;
                statusText = "SÂN TRỐNG";
                cardBackColor = Color.White;
            }

            Panel card = new Panel();
            card.Size = new Size(420, 340);
            card.Margin = new Padding(14);
            card.BackColor = cardBackColor;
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
            body.BackColor = cardBackColor;

            Label lblCourtCode = new Label();
            lblCourtCode.Text = $"Sân {court.CourtCode}";
            lblCourtCode.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCourtCode.ForeColor = titleColor;
            lblCourtCode.AutoSize = true;
            lblCourtCode.Location = new Point(0, 0);
            lblCourtCode.BackColor = Color.Transparent;

            Label lblCourtName = new Label();
            lblCourtName.Text = court.CourtName;
            lblCourtName.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblCourtName.ForeColor = textColor;
            lblCourtName.AutoEllipsis = true;
            lblCourtName.Location = new Point(0, 32);
            lblCourtName.Size = new Size(235, 24);
            lblCourtName.BackColor = Color.Transparent;

            Label lblStatus = new Label();
            lblStatus.Text = statusText;
            lblStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.BackColor = primaryColor;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Size = new Size(150, 30);
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.Location = new Point(230, 4);

            Panel infoWrap = new Panel();
            infoWrap.Location = new Point(0, 70);
            infoWrap.Size = new Size(380, 120);
            infoWrap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            infoWrap.BackColor = Color.Transparent;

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
            AddInfoRow(infoTable, 3, "Giá cơ bản", $"{court.HourlyRate:N0} VNĐ", true);

            infoWrap.Controls.Add(infoTable);

            Label lblPriceList = new Label();
            lblPriceList.Text = BuildCourtPricesText(court);
            lblPriceList.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPriceList.ForeColor = Color.FromArgb(45, 55, 72);
            lblPriceList.Location = new Point(0, 198);
            lblPriceList.Size = new Size(380, 72);
            lblPriceList.BackColor = Color.Transparent;

            Label lblNote = new Label();
            if (currentBooking != null)
            {
                lblNote.Text = $"Khách hiện tại: {currentBooking.CustomerName} | Vào lúc: {currentBooking.StartTime:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblNote.Text = "Ghi chú: " + (string.IsNullOrWhiteSpace(court.Notes) ? "Không có" : court.Notes);
            }

            lblNote.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblNote.ForeColor = subTextColor;
            lblNote.Location = new Point(0, 272);
            lblNote.Size = new Size(380, 24);
            lblNote.AutoEllipsis = true;
            lblNote.BackColor = Color.Transparent;

            Label lblAction = new Label();
            if (!isActive)
            {
                lblAction.Text = "Không khả dụng  →";
            }
            else if (isCurrentlyBooked)
            {
                lblAction.Text = "Trả sân / Thanh toán  →";
            }
            else
            {
                lblAction.Text = "Nhận khách / Bắt đầu thuê  →";
            }

            lblAction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAction.ForeColor = primaryColor;
            lblAction.AutoSize = true;
            lblAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblAction.Location = new Point(180, 302);
            lblAction.Cursor = Cursors.Hand;
            lblAction.BackColor = Color.Transparent;

            body.Controls.Add(lblCourtCode);
            body.Controls.Add(lblCourtName);
            body.Controls.Add(lblStatus);
            body.Controls.Add(infoWrap);
            body.Controls.Add(lblPriceList);
            body.Controls.Add(lblNote);
            body.Controls.Add(lblAction);

            card.Controls.Add(body);
            card.Controls.Add(topBar);

            AddCardClickEvent(card, court, isCurrentlyBooked, currentBooking);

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

        private void AddCardClickEvent(Panel card, MCourt court, bool isCurrentlyBooked, MBooking? currentBooking)
        {
            Color normalColor = card.BackColor;
            Color hoverColor = isCurrentlyBooked
                ? Color.FromArgb(220, 250, 228)
                : Color.FromArgb(245, 249, 255);

            void showInfo(object? sender, EventArgs e)
            {
                if (court.Status != 1)
                {
                    MessageBox.Show(
                        $"Sân {court.CourtCode} hiện đang tạm ngưng hoạt động.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!isCurrentlyBooked)
                {
                    using (Booking_Start_Form startForm = new Booking_Start_Form(court.CourtId))
                    {
                        var result = startForm.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            LoadCourts();
                        }
                    }
                }
                else
                {
                    if (currentBooking == null)
                    {
                        MessageBox.Show("Không tìm thấy booking đang hoạt động.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (Booking_Detail_Form detailForm = new Booking_Detail_Form(currentBooking.BookingId))
                    {
                        var result = detailForm.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            LoadCourts();
                        }
                    }
                }
            }

            void mouseEnter(object? sender, EventArgs e)
            {
                card.BackColor = hoverColor;

                foreach (Control ctl in card.Controls)
                {
                    if (!(ctl is Panel top && top.Dock == DockStyle.Top))
                    {
                        ctl.BackColor = hoverColor;
                    }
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
        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            if (!IsCurrentUserAdmin())
            {
                AppDialog.Warning(
                    "Không có quyền truy cập",
                    "Bạn không có quyền Admin.",
                    "Chỉ tài khoản Admin mới được phép quản lý sản phẩm."
                );
                return;
            }

            HighlightActiveMenuButton(btnProductManagement);

            using (Product_Management_Form form = new Product_Management_Form())
            {
                form.ShowDialog(this);
            }

            HighlightActiveMenuButton(btnDashboard);
            LoadCourts();
        }
        private void HighlightActiveMenuButton(Button activeButton)
        {
            Button[] menuButtons =
            {
        btnDashboard,
        btnImportGoods,
        btnCustomers,
        btnRevenueProfit,
        btnCourtManagement,
        btnProductManagement,
        btnLogout
    };

            foreach (Button btn in menuButtons)
            {
                btn.BackColor = Color.FromArgb(24, 30, 54);
                btn.ForeColor = Color.White;
            }

            activeButton.BackColor = Color.FromArgb(45, 56, 98);
            activeButton.ForeColor = Color.White;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightActiveMenuButton(btnDashboard);
            LoadCourts();
        }
        private void btnRevenueProfit_Click(object sender, EventArgs e)
        {
            if (!IsCurrentUserAdmin())
            {
                AppDialog.Warning(
                    "Không có quyền truy cập",
                    "Bạn không có quyền Admin.",
                    "Chỉ tài khoản Admin mới được phép xem doanh thu và lợi nhuận."
                );
                return;
            }

            HighlightActiveMenuButton(btnRevenueProfit);

            using (Revenue_Profit_Form form = new Revenue_Profit_Form())
            {
                form.ShowDialog(this);
            }

            HighlightActiveMenuButton(btnDashboard);
            LoadCourts();
        }
        private void btnImportGoods_Click(object sender, EventArgs e)
        {
            if (!IsCurrentUserAdmin())
            {
                AppDialog.Warning(
                    "Không có quyền truy cập",
                    "Bạn không có quyền Admin.",
                    "Chỉ tài khoản Admin mới được phép sử dụng chức năng nhập hàng."
                );
                return;
            }

            HighlightActiveMenuButton(btnImportGoods);

            using (Purchase_Import_Form importForm = new Purchase_Import_Form())
            {
                importForm.ShowDialog(this);
            }

            HighlightActiveMenuButton(btnDashboard);
            LoadCourts();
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
        private bool IsCurrentUserAdmin()
        {
            return Session.CurrentUser != null &&
                   !string.IsNullOrWhiteSpace(Session.CurrentUser.Role) &&
                   Session.CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = IsCurrentUserAdmin();

            btnImportGoods.Enabled = true;
            btnProductManagement.Enabled = true;
            btnCourtManagement.Enabled = true;
            btnRevenueProfit.Enabled = true;
            btnCustomers.Enabled = true;

            if (isAdmin)
            {
                btnImportGoods.BackColor = Color.FromArgb(24, 30, 54);
                btnImportGoods.ForeColor = Color.White;

                btnProductManagement.BackColor = Color.FromArgb(24, 30, 54);
                btnProductManagement.ForeColor = Color.White;

                btnCourtManagement.BackColor = Color.FromArgb(24, 30, 54);
                btnCourtManagement.ForeColor = Color.White;

                btnRevenueProfit.BackColor = Color.FromArgb(24, 30, 54);
                btnRevenueProfit.ForeColor = Color.White;

                btnCustomers.BackColor = Color.FromArgb(24, 30, 54);
                btnCustomers.ForeColor = Color.White;
            }
            else
            {
                btnImportGoods.BackColor = Color.FromArgb(70, 70, 70);
                btnImportGoods.ForeColor = Color.Gainsboro;

                btnProductManagement.BackColor = Color.FromArgb(70, 70, 70);
                btnProductManagement.ForeColor = Color.Gainsboro;

                btnCourtManagement.BackColor = Color.FromArgb(70, 70, 70);
                btnCourtManagement.ForeColor = Color.Gainsboro;

                btnRevenueProfit.BackColor = Color.FromArgb(70, 70, 70);
                btnRevenueProfit.ForeColor = Color.Gainsboro;

                btnCustomers.BackColor = Color.FromArgb(70, 70, 70);
                btnCustomers.ForeColor = Color.Gainsboro;
            }
        }
        private void btnPurchaseHistory_Click(object sender, EventArgs e)
        {
            if (!IsCurrentUserAdmin())
            {
                AppDialog.Warning(
                    "Không có quyền truy cập",
                    "Bạn không có quyền Admin.",
                    "Chỉ tài khoản Admin mới được phép xem lịch sử nhập hàng."
                );
                return;
            }

            HighlightActiveMenuButton(btnCustomers);

            using (Purchase_History_Form historyForm = new Purchase_History_Form())
            {
                historyForm.ShowDialog(this);
            }

            HighlightActiveMenuButton(btnDashboard);
            LoadCourts();
        }
        private void btnCourtManagement_Click(object sender, EventArgs e)
        {
            if (!IsCurrentUserAdmin())
            {
                AppDialog.Warning(
                    "Không có quyền truy cập",
                    "Bạn không có quyền Admin.",
                    "Chỉ tài khoản Admin mới được phép quản lý sân."
                );
                return;
            }

            HighlightActiveMenuButton(btnCourtManagement);

            using (Court_Management_Form form = new Court_Management_Form())
            {
                form.ShowDialog(this);
            }

            HighlightActiveMenuButton(btnDashboard);
            LoadCourts();
        }
    }
}