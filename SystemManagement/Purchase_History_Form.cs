using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Purchase_History_Form : Form
    {
        public Purchase_History_Form()
        {
            InitializeComponent();
            AppAssets.ApplyFormIcon(this);
        }

        private void Purchase_History_Form_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;

            SetupInvoiceGrid();
            SetupDetailGrid();
            LoadPurchaseInvoices();
        }

        private void SetupInvoiceGrid()
        {
            dgvInvoices.AutoGenerateColumns = false;
            dgvInvoices.Columns.Clear();
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.ReadOnly = true;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.AllowUserToDeleteRows = false;
            dgvInvoices.RowHeadersVisible = false;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PurchaseInvoiceId",
                HeaderText = "ID",
                DataPropertyName = "PurchaseInvoiceId",
                FillWeight = 50
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PurchaseInvoiceCode",
                HeaderText = "Mã phiếu nhập",
                DataPropertyName = "PurchaseInvoiceCode",
                FillWeight = 120
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText = "Nhà cung cấp",
                DataPropertyName = "SupplierName",
                FillWeight = 150
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SupplierPhone",
                HeaderText = "SĐT NCC",
                DataPropertyName = "SupplierPhone",
                FillWeight = 100
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ImportDate",
                HeaderText = "Thời gian nhập",
                DataPropertyName = "ImportDate",
                FillWeight = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedByName",
                HeaderText = "Người tạo",
                DataPropertyName = "CreatedByName",
                FillWeight = 100
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalItems",
                HeaderText = "Số dòng hàng",
                DataPropertyName = "TotalItems",
                FillWeight = 80
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText = "Tổng SL",
                DataPropertyName = "TotalQuantity",
                FillWeight = 80
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "Tổng tiền",
                DataPropertyName = "TotalAmount",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        private void SetupDetailGrid()
        {
            dgvDetails.AutoGenerateColumns = false;
            dgvDetails.Columns.Clear();
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetails.MultiSelect = false;
            dgvDetails.ReadOnly = true;
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.AllowUserToDeleteRows = false;
            dgvDetails.RowHeadersVisible = false;
            dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "STT",
                DataPropertyName = "STT",
                FillWeight = 45
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductCode",
                HeaderText = "Mã SP",
                DataPropertyName = "ProductCode",
                FillWeight = 90
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "ProductName",
                FillWeight = 170
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Loại",
                DataPropertyName = "Category",
                FillWeight = 90
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Số lượng",
                DataPropertyName = "Quantity",
                FillWeight = 70
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "UnitPrice",
                FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LineTotal",
                HeaderText = "Thành tiền",
                DataPropertyName = "LineTotal",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Thời gian thêm",
                DataPropertyName = "CreatedAt",
                FillWeight = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        private void LoadPurchaseInvoices()
        {
            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var invoices = db.MPurchaseInvoices
                        .Include(x => x.CreatedByNavigation)
                        .Include(x => x.MPurchaseInvoiceDetails)
                        .Where(x => x.ImportDate >= fromDate && x.ImportDate <= toDate)
                        .OrderByDescending(x => x.ImportDate)
                        .Select(x => new
                        {
                            x.PurchaseInvoiceId,
                            x.PurchaseInvoiceCode,
                            x.SupplierName,
                            x.SupplierPhone,
                            x.ImportDate,
                            CreatedByName = x.CreatedByNavigation.FullName,
                            TotalItems = x.MPurchaseInvoiceDetails.Count,
                            TotalQuantity = x.MPurchaseInvoiceDetails.Sum(d => (int?)d.Quantity) ?? 0,
                            x.TotalAmount,
                            x.Notes
                        })
                        .ToList();

                    dgvInvoices.DataSource = invoices;

                    lblSummary.Text =
                        $"Tổng số phiếu nhập: {invoices.Count}    |    " +
                        $"Tổng tiền nhập: {invoices.Sum(x => x.TotalAmount):N0} VNĐ";

                    if (invoices.Count > 0)
                    {
                        dgvInvoices.Rows[0].Selected = true;
                        long invoiceId = Convert.ToInt64(dgvInvoices.Rows[0].Cells["PurchaseInvoiceId"].Value);
                        LoadInvoiceDetails(invoiceId);
                    }
                    else
                    {
                        dgvDetails.DataSource = null;
                        lblInvoiceInfo.Text = "Chưa có dữ liệu hóa đơn trong khoảng thời gian đã chọn.";
                    }
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi tải dữ liệu",
                    "Không thể tải lịch sử nhập hàng.",
                    ex.Message
                );
            }
        }

        private void LoadInvoiceDetails(long purchaseInvoiceId)
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var invoice = db.MPurchaseInvoices
                        .Include(x => x.CreatedByNavigation)
                        .Include(x => x.MPurchaseInvoiceDetails)
                            .ThenInclude(d => d.Product)
                        .FirstOrDefault(x => x.PurchaseInvoiceId == purchaseInvoiceId);

                    if (invoice == null)
                    {
                        dgvDetails.DataSource = null;
                        lblInvoiceInfo.Text = "Không tìm thấy hóa đơn.";
                        return;
                    }

                    var detailData = invoice.MPurchaseInvoiceDetails
                        .OrderBy(x => x.PurchaseInvoiceDetailId)
                        .Select((x, index) => new
                        {
                            STT = index + 1,
                            ProductCode = x.Product?.ProductCode ?? "",
                            ProductName = x.Product?.ProductName ?? "",
                            Category = x.Product?.Category ?? "",
                            x.Quantity,
                            x.UnitPrice,
                            x.LineTotal,
                            x.CreatedAt
                        })
                        .ToList();

                    dgvDetails.DataSource = detailData;

                    lblInvoiceInfo.Text =
                        $"Phiếu nhập: {invoice.PurchaseInvoiceCode}   |   " +
                        $"Nhà cung cấp: {invoice.SupplierName}   |   " +
                        $"SĐT: {invoice.SupplierPhone}   |   " +
                        $"Ngày nhập: {invoice.ImportDate:dd/MM/yyyy HH:mm}\n" +
                        $"Người tạo: {invoice.CreatedByNavigation?.FullName}   |   " +
                        $"Số dòng hàng: {detailData.Count}   |   " +
                        $"Tổng SL: {invoice.MPurchaseInvoiceDetails.Sum(x => x.Quantity)}   |   " +
                        $"Tổng tiền: {invoice.TotalAmount:N0} VNĐ   |   " +
                        $"Ghi chú: {(string.IsNullOrWhiteSpace(invoice.Notes) ? "Không có" : invoice.Notes)}";
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi tải chi tiết",
                    "Không thể tải chi tiết hóa đơn nhập.",
                    ex.Message
                );
            }
        }

        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow == null) return;

            object value = dgvInvoices.CurrentRow.Cells["PurchaseInvoiceId"].Value;
            if (value == null) return;

            long purchaseInvoiceId = Convert.ToInt64(value);
            LoadInvoiceDetails(purchaseInvoiceId);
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

            LoadPurchaseInvoices();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var invoices = db.MPurchaseInvoices
                        .Include(x => x.CreatedByNavigation)
                        .Include(x => x.MPurchaseInvoiceDetails)
                            .ThenInclude(d => d.Product)
                        .Where(x => x.ImportDate >= fromDate && x.ImportDate <= toDate)
                        .OrderByDescending(x => x.ImportDate)
                        .ToList();

                    if (invoices.Count == 0)
                    {
                        AppDialog.Warning(
                            "Không có dữ liệu",
                            "Không có dữ liệu để xuất Excel."
                        );
                        return;
                    }

                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                        sfd.FileName = $"LichSuNhapHang_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                        if (sfd.ShowDialog() != DialogResult.OK)
                            return;

                        using (XLWorkbook wb = new XLWorkbook())
                        {
                            var ws = wb.Worksheets.Add("LichSuNhapHang");

                            int row = 1;
                            ws.Cell(row, 1).Value = "LỊCH SỬ NHẬP HÀNG";
                            ws.Range(row, 1, row, 10).Merge().Style
                                .Font.SetBold()
                                .Font.SetFontSize(16)
                                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            row++;

                            ws.Cell(row, 1).Value = $"Từ ngày: {dtpFrom.Value:dd/MM/yyyy}";
                            ws.Cell(row, 4).Value = $"Đến ngày: {dtpTo.Value:dd/MM/yyyy}";
                            row += 2;

                            foreach (var invoice in invoices)
                            {
                                ws.Cell(row, 1).Value = "Mã phiếu nhập";
                                ws.Cell(row, 2).Value = invoice.PurchaseInvoiceCode;
                                ws.Cell(row, 4).Value = "Nhà cung cấp";
                                ws.Cell(row, 5).Value = invoice.SupplierName;
                                row++;

                                ws.Cell(row, 1).Value = "SĐT NCC";
                                ws.Cell(row, 2).Value = invoice.SupplierPhone;
                                ws.Cell(row, 4).Value = "Ngày nhập";
                                ws.Cell(row, 5).Value = invoice.ImportDate.ToString("dd/MM/yyyy HH:mm");
                                row++;

                                ws.Cell(row, 1).Value = "Người tạo";
                                ws.Cell(row, 2).Value = invoice.CreatedByNavigation?.FullName;
                                ws.Cell(row, 4).Value = "Tổng tiền";
                                ws.Cell(row, 5).Value = invoice.TotalAmount;
                                ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
                                row++;

                                ws.Cell(row, 1).Value = "Ghi chú";
                                ws.Cell(row, 2).Value = string.IsNullOrWhiteSpace(invoice.Notes) ? "Không có" : invoice.Notes;
                                row++;

                                ws.Cell(row, 1).Value = "STT";
                                ws.Cell(row, 2).Value = "Mã SP";
                                ws.Cell(row, 3).Value = "Tên sản phẩm";
                                ws.Cell(row, 4).Value = "Loại";
                                ws.Cell(row, 5).Value = "Số lượng";
                                ws.Cell(row, 6).Value = "Đơn giá";
                                ws.Cell(row, 7).Value = "Thành tiền";
                                ws.Cell(row, 8).Value = "Thời gian thêm";

                                ws.Range(row, 1, row, 8).Style
                                    .Font.SetBold()
                                    .Fill.SetBackgroundColor(XLColor.LightGray);

                                row++;

                                int stt = 1;
                                foreach (var detail in invoice.MPurchaseInvoiceDetails.OrderBy(x => x.PurchaseInvoiceDetailId))
                                {
                                    ws.Cell(row, 1).Value = stt++;
                                    ws.Cell(row, 2).Value = detail.Product?.ProductCode ?? "";
                                    ws.Cell(row, 3).Value = detail.Product?.ProductName ?? "";
                                    ws.Cell(row, 4).Value = detail.Product?.Category ?? "";
                                    ws.Cell(row, 5).Value = detail.Quantity;
                                    ws.Cell(row, 6).Value = detail.UnitPrice;
                                    ws.Cell(row, 7).Value = detail.LineTotal;
                                    ws.Cell(row, 8).Value = detail.CreatedAt.ToString("dd/MM/yyyy HH:mm");

                                    ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
                                    ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
                                    row++;
                                }

                                row++;
                                ws.Cell(row, 6).Value = "Tổng hóa đơn:";
                                ws.Cell(row, 7).Value = invoice.TotalAmount;
                                ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
                                ws.Range(row, 6, row, 7).Style.Font.SetBold();
                                row += 2;
                            }

                            ws.Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }

                        AppDialog.Success(
                            "Xuất Excel thành công",
                            "Đã xuất file Excel lịch sử nhập hàng thành công."
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi xuất Excel",
                    "Không thể xuất file Excel.",
                    ex.Message
                );
            }
        }

        private void lblInvoiceInfo_Click(object sender, EventArgs e)
        {

        }
    }
}