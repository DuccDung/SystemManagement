using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Booking_Detail_Form : Form
    {
        private readonly long _bookingId;
        private MBooking? _booking;
        private MCourt? _court;

        public Booking_Detail_Form(long bookingId)
        {
            InitializeComponent();
            _bookingId = bookingId;
            AppAssets.ApplyFormIcon(this);
            RegisterEvents();
            SetupStaticData();
        }

        private void RegisterEvents()
        {
            Load += Booking_Detail_Form_Load;
            btnRefreshTime.Click += btnRefreshTime_Click;
            btnCheckout.Click += btnCheckout_Click;
            btnClose.Click += btnClose_Click;
            btnAddProduct.Click += btnAddProduct_Click;
            cboProducts.SelectedIndexChanged += cboProducts_SelectedIndexChanged;
            txtDiscountAmount.TextChanged += txtDiscountAmount_TextChanged;
            dgvOrderItems.CellClick += dgvOrderItems_CellClick;
            cboCourtPrice.SelectedIndexChanged += cboCourtPrice_SelectedIndexChanged;
        }

        private void SetupStaticData()
        {
            cboPaymentMethod.Items.Clear();
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền Mặt", "Chuyển Khoản", "Khác" });
        }

        private void Booking_Detail_Form_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            LoadBookingInfo();
            LoadCourtPrices();
            LoadProductsToCombo();
            LoadOrderedProducts();
            CalculateSummary();
        }

        private void ConfigureGrid()
        {
            dgvOrderItems.AutoGenerateColumns = false;
            dgvOrderItems.Columns.Clear();

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBookingProductId",
                HeaderText = "ID",
                DataPropertyName = "BookingProductId",
                Visible = false
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "ProductId",
                DataPropertyName = "ProductId",
                Visible = false
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductCode",
                HeaderText = "Mã SP",
                DataPropertyName = "ProductCode",
                Width = 95
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "ProductName",
                Width = 220
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "SL",
                DataPropertyName = "Quantity",
                Width = 55
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUnitPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "UnitPriceDisplay",
                Width = 110
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLineTotal",
                HeaderText = "Thành tiền",
                DataPropertyName = "LineTotalDisplay",
                Width = 120
            });

            DataGridViewButtonColumn btnDeleteColumn = new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = "",
                Text = "Xóa",
                UseColumnTextForButtonValue = true,
                Width = 60
            };

            dgvOrderItems.Columns.Add(btnDeleteColumn);

            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.BorderStyle = BorderStyle.None;
            dgvOrderItems.GridColor = Color.FromArgb(230, 233, 240);
            dgvOrderItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 54);
            dgvOrderItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrderItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvOrderItems.ColumnHeadersHeight = 36;
            dgvOrderItems.EnableHeadersVisualStyles = false;
            dgvOrderItems.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvOrderItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 255);
            dgvOrderItems.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvOrderItems.RowTemplate.Height = 34;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadBookingInfo()
        {
            using (HanakaDbContext db = new HanakaDbContext())
            {
                _booking = db.MBookings.FirstOrDefault(x => x.BookingId == _bookingId);

                if (_booking == null)
                {
                    AppDialog.Error("Không tìm thấy booking", "Không tìm thấy booking cần xử lý.");
                    Close();
                    return;
                }

                _court = db.MCourts.FirstOrDefault(x => x.CourtId == _booking.CourtId);

                if (_court == null)
                {
                    AppDialog.Error("Không tìm thấy sân", "Không tìm thấy sân tương ứng với booking này.");
                    Close();
                    return;
                }

                txtBookingCode.Text = _booking.BookingCode;
                txtCourtCode.Text = _court.CourtCode;
                txtCourtName.Text = _court.CourtName;
                txtHourlyRate.Text = $"{_court.HourlyRate:N0} VNĐ";
                txtCustomerName.Text = string.IsNullOrWhiteSpace(_booking.CustomerName) ? "Khách lẻ" : _booking.CustomerName;
                txtCustomerPhone.Text = _booking.CustomerPhone ?? string.Empty;
                txtStartTime.Text = _booking.StartTime.ToString("dd/MM/yyyy HH:mm:ss");
                txtCurrentTime.Text = AppDateTime.VietNamNow().ToString("dd/MM/yyyy HH:mm:ss");
                txtDepositAmount.Text = $"{_booking.DepositAmount:N0} VNĐ";

                txtDepositValue.Text = $"{_booking.DepositAmount:N0} VNĐ";
                txtDiscountAmount.Text = "0";
                txtInvoiceNotes.Text = string.Empty;

                if (cboPaymentMethod.Items.Count > 0)
                    cboPaymentMethod.SelectedIndex = 0;
            }
        }

        private void LoadCourtPrices()
        {
            if (_court == null || _booking == null)
                return;

            using (HanakaDbContext db = new HanakaDbContext())
            {
                var priceList = db.MCourtPrices
                    .Where(x => x.CourtId == _court.CourtId && x.IsActive)
                    .OrderBy(x => x.PriceType)
                    .Select(x => new
                    {
                        x.CourtPriceId,
                        DisplayName = x.PriceType + " - " + x.PriceAmount.ToString("N0") + " VNĐ/giờ",
                        x.PriceType,
                        x.PriceAmount
                    })
                    .ToList();

                cboCourtPrice.DataSource = null;

                if (priceList.Count == 0)
                {
                    cboCourtPrice.Items.Clear();
                    cboCourtPrice.Text = string.Empty;
                    lblSelectedCourtPrice.Text = $"Đơn giá áp dụng: {_court.HourlyRate:N0} VNĐ/giờ (giá mặc định)";
                    return;
                }

                cboCourtPrice.DataSource = priceList;
                cboCourtPrice.DisplayMember = "DisplayName";
                cboCourtPrice.ValueMember = "CourtPriceId";

                if (_booking.CourtPriceId.HasValue)
                {
                    var matched = priceList.FirstOrDefault(x => x.CourtPriceId == _booking.CourtPriceId.Value);
                    cboCourtPrice.SelectedValue = matched != null ? matched.CourtPriceId : priceList.First().CourtPriceId;
                }
                else
                {
                    cboCourtPrice.SelectedValue = priceList.First().CourtPriceId;
                }

                ShowSelectedCourtPriceInfo();
            }
        }

        private void ShowSelectedCourtPriceInfo()
        {
            decimal selectedPrice = GetSelectedCourtPriceAmount();
            string selectedType = GetSelectedCourtPriceType();

            if (string.IsNullOrWhiteSpace(selectedType))
                selectedType = "Giá mặc định";

            lblSelectedCourtPrice.Text = $"Đơn giá áp dụng: {selectedType} - {selectedPrice:N0} VNĐ/giờ";
        }

        private decimal GetSelectedCourtPriceAmount()
        {
            if (_court == null)
                return 0;

            if (cboCourtPrice.SelectedValue == null)
                return _court.HourlyRate;

            if (!int.TryParse(cboCourtPrice.SelectedValue.ToString(), out int courtPriceId))
                return _court.HourlyRate;

            using (HanakaDbContext db = new HanakaDbContext())
            {
                var courtPrice = db.MCourtPrices.FirstOrDefault(x => x.CourtPriceId == courtPriceId);
                return courtPrice?.PriceAmount ?? _court.HourlyRate;
            }
        }

        private string GetSelectedCourtPriceType()
        {
            if (_court == null)
                return "Giá mặc định";

            if (cboCourtPrice.SelectedValue == null)
                return "Giá mặc định";

            if (!int.TryParse(cboCourtPrice.SelectedValue.ToString(), out int courtPriceId))
                return "Giá mặc định";

            using (HanakaDbContext db = new HanakaDbContext())
            {
                var courtPrice = db.MCourtPrices.FirstOrDefault(x => x.CourtPriceId == courtPriceId);
                return courtPrice?.PriceType ?? "Giá mặc định";
            }
        }

        private int? GetSelectedCourtPriceId()
        {
            if (cboCourtPrice.SelectedValue == null)
                return null;

            if (!int.TryParse(cboCourtPrice.SelectedValue.ToString(), out int courtPriceId))
                return null;

            return courtPriceId;
        }

        private void LoadProductsToCombo()
        {
            using (HanakaDbContext db = new HanakaDbContext())
            {
                var productList = db.MProducts
                    .Where(x => x.IsActive == true)
                    .OrderBy(x => x.ProductName)
                    .Select(x => new
                    {
                        x.ProductId,
                        DisplayName = x.ProductCode + " - " + x.ProductName +
                                      $" (Tồn: {x.StockQuantity:N0}, Giá: {x.UnitPrice:N0} VNĐ)"
                    })
                    .ToList();

                cboProducts.DataSource = productList;
                cboProducts.DisplayMember = "DisplayName";
                cboProducts.ValueMember = "ProductId";

                if (productList.Count > 0)
                {
                    cboProducts.SelectedIndex = 0;
                    ShowSelectedProductInfo();
                }
                else
                {
                    lblProductStock.Text = "Tồn kho: 0";
                    lblProductPrice.Text = "Đơn giá: 0 VNĐ";
                }
            }
        }

        private void ShowSelectedProductInfo()
        {
            if (cboProducts.SelectedValue == null)
                return;

            if (!int.TryParse(cboProducts.SelectedValue.ToString(), out int productId))
                return;

            using (HanakaDbContext db = new HanakaDbContext())
            {
                var product = db.MProducts.FirstOrDefault(x => x.ProductId == productId);
                if (product == null)
                    return;

                lblProductStock.Text = $"Tồn kho: {product.StockQuantity:N0}";
                lblProductPrice.Text = $"Đơn giá: {product.UnitPrice:N0} VNĐ";
            }
        }

        private void LoadOrderedProducts()
        {
            using (HanakaDbContext db = new HanakaDbContext())
            {
                var items = db.MBookingProducts
                    .Include(x => x.Product)
                    .Where(x => x.BookingId == _bookingId)
                    .OrderBy(x => x.BookingProductId)
                    .Select(x => new
                    {
                        x.BookingProductId,
                        x.ProductId,
                        ProductCode = x.Product.ProductCode,
                        ProductName = x.Product.ProductName,
                        x.Quantity,
                        UnitPriceDisplay = x.UnitPrice.ToString("N0") + " VNĐ",
                        LineTotalDisplay = x.LineTotal.ToString("N0") + " VNĐ"
                    })
                    .ToList();

                dgvOrderItems.DataSource = items;
            }
        }

        private decimal CalculateProductAmount()
        {
            using (HanakaDbContext db = new HanakaDbContext())
            {
                return db.MBookingProducts
                    .Where(x => x.BookingId == _bookingId)
                    .Select(x => (decimal?)x.LineTotal)
                    .Sum() ?? 0;
            }
        }

        private void CalculateSummary()
        {
            if (_booking == null || _court == null)
                return;

            DateTime nowVn = AppDateTime.VietNamNow();
            txtCurrentTime.Text = nowVn.ToString("dd/MM/yyyy HH:mm:ss");

            TimeSpan duration = nowVn - _booking.StartTime;
            if (duration.TotalMinutes < 1)
                duration = TimeSpan.FromMinutes(1);

            decimal totalHours = (decimal)duration.TotalMinutes / 60m;
            decimal selectedHourlyRate = GetSelectedCourtPriceAmount();
            decimal courtAmount = totalHours * selectedHourlyRate;
            decimal productAmount = CalculateProductAmount();
            decimal depositAmount = _booking.DepositAmount;

            decimal discountAmount = ParseMoney(txtDiscountAmount.Text);
            decimal subtotalAmount = courtAmount + productAmount;
            decimal finalAmount = subtotalAmount - depositAmount - discountAmount;

            if (finalAmount < 0)
                finalAmount = 0;

            txtDurationMinutes.Text = $"{Math.Round(duration.TotalMinutes, 0):N0} phút";
            txtDurationHours.Text = $"{Math.Round(totalHours, 2):N2} giờ";
            txtCourtAmount.Text = $"{courtAmount:N0} VNĐ";
            txtProductAmount.Text = $"{productAmount:N0} VNĐ";
            txtDepositValue.Text = $"{depositAmount:N0} VNĐ";
            txtSubtotalAmount.Text = $"{subtotalAmount:N0} VNĐ";
            txtFinalAmount.Text = $"{finalAmount:N0} VNĐ";

            ShowSelectedCourtPriceInfo();
        }

        private decimal ParseMoney(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return 0;

            decimal value = 0;
            decimal.TryParse(
                input.Replace(",", "")
                     .Replace("VNĐ", "")
                     .Trim(),
                out value);

            return value;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (_booking == null)
                    return;

                if (cboProducts.SelectedValue == null)
                {
                    AppDialog.Warning("Thiếu thông tin", "Vui lòng chọn sản phẩm trước khi thêm vào đơn.");
                    return;
                }

                int productId = Convert.ToInt32(cboProducts.SelectedValue);
                int quantity = (int)numQuantity.Value;

                if (quantity <= 0)
                {
                    AppDialog.Warning("Số lượng không hợp lệ", "Số lượng sản phẩm phải lớn hơn 0.");
                    return;
                }

                using (HanakaDbContext db = new HanakaDbContext())
                using (var tran = db.Database.BeginTransaction())
                {
                    var product = db.MProducts.FirstOrDefault(x => x.ProductId == productId);

                    if (product == null)
                    {
                        AppDialog.Error("Không tìm thấy sản phẩm", "Sản phẩm bạn chọn không còn tồn tại trong hệ thống.");
                        return;
                    }

                    if (product.IsActive != true)
                    {
                        AppDialog.Warning("Sản phẩm ngưng bán", "Sản phẩm này hiện đang ngưng bán và không thể thêm vào đơn.");
                        return;
                    }

                    if (product.StockQuantity < quantity)
                    {
                        AppDialog.Warning(
                            "Không đủ tồn kho",
                            "Số lượng sản phẩm trong kho không đủ để thêm vào đơn.",
                            $"Sản phẩm: {product.ProductName}\r\nTồn hiện tại: {product.StockQuantity:N0}\r\nYêu cầu thêm: {quantity:N0}");
                        return;
                    }

                    var existingLine = db.MBookingProducts
                        .FirstOrDefault(x => x.BookingId == _bookingId && x.ProductId == productId);

                    if (existingLine == null)
                    {
                        existingLine = new MBookingProduct
                        {
                            BookingId = _bookingId,
                            ProductId = productId,
                            Quantity = quantity,
                            UnitPrice = product.UnitPrice,
                            LineTotal = product.UnitPrice * quantity,
                            CreatedAt = AppDateTime.VietNamNow()
                        };

                        db.MBookingProducts.Add(existingLine);
                    }
                    else
                    {
                        existingLine.Quantity += quantity;
                        existingLine.UnitPrice = product.UnitPrice;
                        existingLine.LineTotal = existingLine.Quantity * existingLine.UnitPrice;
                    }

                    product.StockQuantity -= quantity;

                    db.SaveChanges();
                    tran.Commit();

                    AppDialog.Success(
                        "Thêm sản phẩm thành công",
                        "Sản phẩm đã được thêm vào đơn đang hoạt động.",
                        $"Sản phẩm: {product.ProductName}\r\nSố lượng thêm: {quantity:N0}\r\nĐơn giá: {product.UnitPrice:N0} VNĐ");
                }

                LoadProductsToCombo();
                LoadOrderedProducts();
                CalculateSummary();
                numQuantity.Value = 1;
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Không thể thêm sản phẩm",
                    "Đã xảy ra lỗi khi thêm sản phẩm vào đơn.",
                    ex.Message);
            }
        }

        private void dgvOrderItems_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvOrderItems.Columns[e.ColumnIndex].Name != "colDelete")
                return;

            try
            {
                long bookingProductId = Convert.ToInt64(dgvOrderItems.Rows[e.RowIndex].Cells["colBookingProductId"].Value);

                using (HanakaDbContext db = new HanakaDbContext())
                using (var tran = db.Database.BeginTransaction())
                {
                    var line = db.MBookingProducts.FirstOrDefault(x => x.BookingProductId == bookingProductId);
                    if (line == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Không tìm thấy dòng sản phẩm cần xóa.");
                        return;
                    }

                    var product = db.MProducts.FirstOrDefault(x => x.ProductId == line.ProductId);
                    if (product == null)
                    {
                        AppDialog.Error("Không tìm thấy sản phẩm", "Sản phẩm tương ứng không tồn tại.");
                        return;
                    }

                    DialogResult confirm = AppDialog.Confirm(
                        "Xác nhận xóa sản phẩm",
                        "Bạn có chắc muốn xóa sản phẩm này khỏi đơn?",
                        $"Sản phẩm: {product.ProductName}\r\nSố lượng hoàn kho: {line.Quantity:N0}",
                        "Xóa khỏi đơn",
                        "Quay lại");

                    if (confirm != DialogResult.OK)
                        return;

                    product.StockQuantity += line.Quantity;
                    db.MBookingProducts.Remove(line);

                    db.SaveChanges();
                    tran.Commit();
                }

                LoadProductsToCombo();
                LoadOrderedProducts();
                CalculateSummary();

                AppDialog.Success("Đã xóa sản phẩm", "Sản phẩm đã được xóa khỏi đơn và tồn kho đã được hoàn lại.");
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Không thể xóa sản phẩm",
                    "Đã xảy ra lỗi khi xóa sản phẩm khỏi đơn.",
                    ex.Message);
            }
        }

        private string GenerateUniqueInvoiceCode(HanakaDbContext db)
        {
            string code;
            do
            {
                code = "INV" + AppDateTime.VietNamNow().ToString("yyyyMMddHHmmssfff");
            }
            while (db.MInvoices.Any(x => x.InvoiceCode == code));

            return code;
        }

        private void btnRefreshTime_Click(object sender, EventArgs e)
        {
            CalculateSummary();
        }

        private void cboProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelectedProductInfo();
        }

        private void txtDiscountAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateSummary();
        }

        private void cboCourtPrice_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateSummary();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                using (var tran = db.Database.BeginTransaction())
                {
                    var booking = db.MBookings.FirstOrDefault(x => x.BookingId == _bookingId);
                    if (booking == null)
                    {
                        AppDialog.Error("Không tìm thấy booking", "Booking không tồn tại hoặc đã bị thay đổi.");
                        return;
                    }

                    var court = db.MCourts.FirstOrDefault(x => x.CourtId == booking.CourtId);
                    if (court == null)
                    {
                        AppDialog.Error("Không tìm thấy sân", "Không tìm thấy sân tương ứng với booking này.");
                        return;
                    }

                    int? selectedCourtPriceId = GetSelectedCourtPriceId();
                    decimal selectedHourlyRate = GetSelectedCourtPriceAmount();
                    string selectedPriceType = GetSelectedCourtPriceType();

                    DateTime endTime = AppDateTime.VietNamNow();
                    TimeSpan duration = endTime - booking.StartTime;
                    if (duration.TotalMinutes < 1)
                        duration = TimeSpan.FromMinutes(1);

                    decimal totalHours = (decimal)duration.TotalMinutes / 60m;
                    decimal courtAmount = totalHours * selectedHourlyRate;

                    decimal productAmount = db.MBookingProducts
                        .Where(x => x.BookingId == booking.BookingId)
                        .Select(x => (decimal?)x.LineTotal)
                        .Sum() ?? 0;

                    decimal discountAmount = ParseMoney(txtDiscountAmount.Text);
                    decimal subtotalAmount = courtAmount + productAmount;
                    decimal finalAmount = subtotalAmount - booking.DepositAmount - discountAmount;

                    if (finalAmount < 0)
                        finalAmount = 0;

                    string paymentMethod = cboPaymentMethod.Text.Trim();
                    if (string.IsNullOrWhiteSpace(paymentMethod))
                        paymentMethod = "Cash";

                    DialogResult confirm = AppDialog.Confirm(
                        "Xác nhận thanh toán hóa đơn",
                        "Vui lòng kiểm tra lại toàn bộ thông tin trước khi chốt thanh toán.",
                        $"Khách hàng: {booking.CustomerName}\r\n" +
                        $"Sân: {court.CourtCode} - {court.CourtName}\r\n" +
                        $"Loại giá: {selectedPriceType}\r\n" +
                        $"Đơn giá áp dụng: {selectedHourlyRate:N0} VNĐ/giờ\r\n" +
                        $"Giờ vào sân: {booking.StartTime:dd/MM/yyyy HH:mm:ss}\r\n" +
                        $"Giờ trả sân: {endTime:dd/MM/yyyy HH:mm:ss}\r\n" +
                        $"Tiền sân: {courtAmount:N0} VNĐ\r\n" +
                        $"Tiền sản phẩm: {productAmount:N0} VNĐ\r\n" +
                        $"Tiền cọc: {booking.DepositAmount:N0} VNĐ\r\n" +
                        $"Giảm giá: {discountAmount:N0} VNĐ\r\n" +
                        $"Khách cần thanh toán: {finalAmount:N0} VNĐ",
                        "Xác nhận thanh toán",
                        "Xem lại");

                    if (confirm != DialogResult.OK)
                        return;

                    booking.EndTime = endTime;
                    booking.Status = 2;
                    booking.CourtPriceId = selectedCourtPriceId;

                    MInvoice invoice = new MInvoice
                    {
                        InvoiceCode = GenerateUniqueInvoiceCode(db),
                        BookingId = booking.BookingId,
                        CourtPriceId = selectedCourtPriceId,
                        CourtAmount = courtAmount,
                        ProductAmount = productAmount,
                        DiscountAmount = discountAmount,
                        DepositAmount = booking.DepositAmount,
                        TotalAmount = subtotalAmount - discountAmount,
                        PaidAmount = finalAmount,
                        PaymentMethod = paymentMethod,
                        Status = 2,
                        CreatedBy = Session.CurrentUser != null ? Session.CurrentUser.UserId : 1,
                        CreatedAt = endTime,
                        PaidAt = endTime,
                        Notes = txtInvoiceNotes.Text.Trim()
                    };

                    db.MInvoices.Add(invoice);

                    db.SaveChanges();
                    tran.Commit();

                    AppDialog.Success(
                        "Thanh toán thành công",
                        "Hóa đơn đã được tạo và booking đã được hoàn tất.",
                        $"Mã hóa đơn: {invoice.InvoiceCode}\r\n" +
                        $"Loại giá áp dụng: {selectedPriceType}\r\n" +
                        $"Khách thanh toán: {finalAmount:N0} VNĐ\r\n" +
                        $"Phương thức: {paymentMethod}\r\n" +
                        $"Thời gian: {endTime:dd/MM/yyyy HH:mm:ss}");

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Không thể thanh toán hóa đơn",
                    "Đã xảy ra lỗi khi chốt hóa đơn thanh toán.",
                    ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}