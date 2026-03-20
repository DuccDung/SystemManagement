using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Revenue_Profit_Form : Form
    {
        public Revenue_Profit_Form()
        {
            InitializeComponent();
            AppAssets.ApplyFormIcon(this);
        }

        private void Revenue_Profit_Form_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            SetupSalesGrid();
            SetupPurchaseGrid();

            LoadTodayCards();
            LoadRangeData();
        }

        private void SetupSalesGrid()
        {
            dgvSalesInvoices.AutoGenerateColumns = false;
            dgvSalesInvoices.Columns.Clear();
            dgvSalesInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalesInvoices.MultiSelect = false;
            dgvSalesInvoices.ReadOnly = true;
            dgvSalesInvoices.AllowUserToAddRows = false;
            dgvSalesInvoices.AllowUserToDeleteRows = false;
            dgvSalesInvoices.RowHeadersVisible = false;
            dgvSalesInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceCode",
                HeaderText = "Mã hóa đơn bán",
                DataPropertyName = "InvoiceCode",
                FillWeight = 110
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BookingCode",
                HeaderText = "Mã booking",
                DataPropertyName = "BookingCode",
                FillWeight = 90
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText = "Khách hàng",
                DataPropertyName = "CustomerName",
                FillWeight = 130
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtAmount",
                HeaderText = "Tiền sân",
                DataPropertyName = "CourtAmount",
                FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductAmount",
                HeaderText = "Tiền sản phẩm",
                DataPropertyName = "ProductAmount",
                FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiscountAmount",
                HeaderText = "Giảm giá",
                DataPropertyName = "DiscountAmount",
                FillWeight = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "Tổng tiền",
                DataPropertyName = "TotalAmount",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PaidAmount",
                HeaderText = "Đã thanh toán",
                DataPropertyName = "PaidAmount",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PaymentMethod",
                HeaderText = "Thanh toán",
                DataPropertyName = "PaymentMethod",
                FillWeight = 90
            });

            dgvSalesInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Ngày tạo",
                DataPropertyName = "CreatedAt",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        private void SetupPurchaseGrid()
        {
            dgvPurchaseInvoices.AutoGenerateColumns = false;
            dgvPurchaseInvoices.Columns.Clear();
            dgvPurchaseInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseInvoices.MultiSelect = false;
            dgvPurchaseInvoices.ReadOnly = true;
            dgvPurchaseInvoices.AllowUserToAddRows = false;
            dgvPurchaseInvoices.AllowUserToDeleteRows = false;
            dgvPurchaseInvoices.RowHeadersVisible = false;
            dgvPurchaseInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PurchaseInvoiceCode",
                HeaderText = "Mã phiếu nhập",
                DataPropertyName = "PurchaseInvoiceCode",
                FillWeight = 110
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText = "Nhà cung cấp",
                DataPropertyName = "SupplierName",
                FillWeight = 150
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SupplierPhone",
                HeaderText = "SĐT NCC",
                DataPropertyName = "SupplierPhone",
                FillWeight = 90
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "Tổng nhập",
                DataPropertyName = "TotalAmount",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ImportDate",
                HeaderText = "Ngày nhập",
                DataPropertyName = "ImportDate",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedByName",
                HeaderText = "Người tạo",
                DataPropertyName = "CreatedByName",
                FillWeight = 100
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalLine",
                HeaderText = "Số dòng hàng",
                DataPropertyName = "TotalLine",
                FillWeight = 80
            });

            dgvPurchaseInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText = "Tổng SL",
                DataPropertyName = "TotalQuantity",
                FillWeight = 80
            });
        }

        private void LoadTodayCards()
        {
            try
            {
                DateTime from = DateTime.Today;
                DateTime to = DateTime.Today.AddDays(1).AddSeconds(-1);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var salesToday = db.MInvoices
                        .Where(x => x.CreatedAt >= from && x.CreatedAt <= to)
                        .ToList();

                    var purchaseToday = db.MPurchaseInvoices
                        .Where(x => x.ImportDate >= from && x.ImportDate <= to)
                        .ToList();

                    decimal revenueToday = salesToday.Sum(x => x.TotalAmount);
                    decimal purchaseCostToday = purchaseToday.Sum(x => x.TotalAmount);
                    decimal profitToday = revenueToday - purchaseCostToday;

                    lblRevenueToday.Text = $"{revenueToday:N0} VNĐ";
                    lblPurchaseToday.Text = $"{purchaseCostToday:N0} VNĐ";
                    lblProfitToday.Text = $"{profitToday:N0} VNĐ";
                    lblOrderCountToday.Text = $"Bán: {salesToday.Count} đơn | Nhập: {purchaseToday.Count} đơn";
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi dữ liệu",
                    "Không thể tải số liệu hôm nay.",
                    ex.Message
                );
            }
        }

        private void LoadRangeData()
        {
            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var sales = db.MInvoices
                        .Include(x => x.Booking)
                        .Where(x => x.CreatedAt >= fromDate && x.CreatedAt <= toDate)
                        .OrderByDescending(x => x.CreatedAt)
                        .Select(x => new
                        {
                            x.InvoiceCode,
                            BookingCode = x.Booking != null ? x.Booking.BookingCode : "",
                            CustomerName = x.Booking != null ? x.Booking.CustomerName : "",
                            x.CourtAmount,
                            x.ProductAmount,
                            x.DiscountAmount,
                            x.TotalAmount,
                            x.PaidAmount,
                            x.PaymentMethod,
                            x.CreatedAt
                        })
                        .ToList();

                    var purchases = db.MPurchaseInvoices
                        .Include(x => x.CreatedByNavigation)
                        .Include(x => x.MPurchaseInvoiceDetails)
                        .Where(x => x.ImportDate >= fromDate && x.ImportDate <= toDate)
                        .OrderByDescending(x => x.ImportDate)
                        .Select(x => new
                        {
                            x.PurchaseInvoiceCode,
                            x.SupplierName,
                            x.SupplierPhone,
                            x.TotalAmount,
                            x.ImportDate,
                            CreatedByName = x.CreatedByNavigation.FullName,
                            TotalLine = x.MPurchaseInvoiceDetails.Count,
                            TotalQuantity = x.MPurchaseInvoiceDetails.Sum(d => (int?)d.Quantity) ?? 0
                        })
                        .ToList();

                    dgvSalesInvoices.DataSource = sales;
                    dgvPurchaseInvoices.DataSource = purchases;

                    decimal revenue = sales.Sum(x => x.TotalAmount);
                    decimal purchaseCost = purchases.Sum(x => x.TotalAmount);
                    decimal profit = revenue - purchaseCost;

                    lblRangeRevenue.Text = $"{revenue:N0} VNĐ";
                    lblRangePurchase.Text = $"{purchaseCost:N0} VNĐ";
                    lblRangeProfit.Text = $"{profit:N0} VNĐ";

                    lblRangeOrderInfo.Text =
                        $"Đơn bán: {sales.Count} | Đơn nhập: {purchases.Count} | " +
                        $"Khoảng thời gian: {fromDate:dd/MM/yyyy} - {dtpTo.Value.Date:dd/MM/yyyy}";
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi dữ liệu",
                    "Không thể tải doanh thu và lợi nhuận.",
                    ex.Message
                );
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                AppDialog.Warning(
                    "Dữ liệu không hợp lệ",
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc."
                );
                return;
            }

            LoadRangeData();
        }
    }
}