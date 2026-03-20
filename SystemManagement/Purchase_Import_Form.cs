using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Purchase_Import_Form : Form
    {
        private List<MProduct> _products = new List<MProduct>();
        private bool _isUpdatingGrid = false;

        public Purchase_Import_Form()
        {
            InitializeComponent();
            ConfigureGridStyle();
            AppAssets.ApplyFormIcon(this);
        }

        private void Purchase_Import_Form_Load(object sender, EventArgs e)
        {
            LoadFormData();
        }

        private void ConfigureGridStyle()
        {
            dgvDetails.Font = new Font("Segoe UI", 10F);
            dgvDetails.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvDetails.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dgvDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvDetails.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvDetails.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDetails.DefaultCellStyle.BackColor = Color.White;
            dgvDetails.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);

            dgvDetails.Columns["colCurrentStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDetails.Columns["colQuantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDetails.Columns["colUnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDetails.Columns["colLineTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvDetails.Columns["colCurrentStock"].DefaultCellStyle.Format = "N0";
            dgvDetails.Columns["colUnitPrice"].DefaultCellStyle.Format = "N0";
            dgvDetails.Columns["colLineTotal"].DefaultCellStyle.Format = "N0";

            DataGridViewComboBoxColumn productColumn = (DataGridViewComboBoxColumn)dgvDetails.Columns["colProduct"];
            productColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            productColumn.FlatStyle = FlatStyle.Flat;
        }

        private void LoadFormData()
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    _products = db.MProducts
                                  .Where(p => p.IsActive)
                                  .OrderBy(p => p.ProductName)
                                  .ToList();
                }

                BindProductColumn();
                txtInvoiceCode.Text = GeneratePurchaseInvoiceCode();
                dtpImportDate.Value = DateTime.Now;

                if (Session.CurrentUser != null)
                {
                    lblCreatedByValue.Text = $"{Session.CurrentUser.FullName} ({Session.CurrentUser.Username})";
                }
                else
                {
                    lblCreatedByValue.Text = "Chưa xác định người dùng";
                }

                AddEmptyRow();
                UpdateTotalAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu nhập hàng.\n\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BindProductColumn()
        {
            var productData = _products
                .Select(p => new ProductDisplayItem
                {
                    ProductId = p.ProductId,
                    DisplayText = $"{p.ProductCode} - {p.ProductName}"
                })
                .ToList();

            DataGridViewComboBoxColumn productColumn = (DataGridViewComboBoxColumn)dgvDetails.Columns["colProduct"];
            productColumn.DataSource = productData;
            productColumn.DisplayMember = "DisplayText";
            productColumn.ValueMember = "ProductId";
        }

        private string GeneratePurchaseInvoiceCode()
        {
            return "PN" + DateTime.Now.ToString("yyMMddHHmmssfff");
        }

        private void AddEmptyRow()
        {
            int rowIndex = dgvDetails.Rows.Add();
            DataGridViewRow row = dgvDetails.Rows[rowIndex];
            row.Cells["colCurrentStock"].Value = 0;
            row.Cells["colQuantity"].Value = 1;
            row.Cells["colUnitPrice"].Value = 0m;
            row.Cells["colLineTotal"].Value = 0m;
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            AddEmptyRow();
        }

        private void dgvDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDetails.IsCurrentCellDirty)
            {
                dgvDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _isUpdatingGrid) return;

            UpdateRowValues(dgvDetails.Rows[e.RowIndex]);
            UpdateTotalAmount();
        }

        private void dgvDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateTotalAmount();

            if (dgvDetails.Rows.Count == 0)
            {
                AddEmptyRow();
            }
        }

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvDetails.Columns[e.ColumnIndex].Name == "colRemove")
            {
                if (dgvDetails.Rows.Count == 1)
                {
                    ClearRow(dgvDetails.Rows[0]);
                    UpdateTotalAmount();
                    return;
                }

                dgvDetails.Rows.RemoveAt(e.RowIndex);
                UpdateTotalAmount();
            }
        }

        private void ClearRow(DataGridViewRow row)
        {
            _isUpdatingGrid = true;
            try
            {
                row.Cells["colProduct"].Value = null;
                row.Cells["colCurrentStock"].Value = 0;
                row.Cells["colQuantity"].Value = 1;
                row.Cells["colUnitPrice"].Value = 0m;
                row.Cells["colLineTotal"].Value = 0m;
            }
            finally
            {
                _isUpdatingGrid = false;
            }
        }

        private void UpdateRowValues(DataGridViewRow row)
        {
            if (row == null) return;

            _isUpdatingGrid = true;
            try
            {
                int? productId = GetNullableInt(row.Cells["colProduct"].Value);

                if (productId.HasValue)
                {
                    MProduct? product = _products.FirstOrDefault(p => p.ProductId == productId.Value);
                    if (product != null)
                    {
                        row.Cells["colCurrentStock"].Value = product.StockQuantity;

                        decimal currentUnitPrice = GetDecimalValue(row.Cells["colUnitPrice"].Value);
                        if (currentUnitPrice <= 0)
                        {
                            row.Cells["colUnitPrice"].Value = product.UnitPrice;
                        }
                    }
                }
                else
                {
                    row.Cells["colCurrentStock"].Value = 0;
                }

                int quantity = GetIntValue(row.Cells["colQuantity"].Value);
                decimal unitPrice = GetDecimalValue(row.Cells["colUnitPrice"].Value);

                if (quantity < 0) quantity = 0;
                if (unitPrice < 0) unitPrice = 0;

                row.Cells["colQuantity"].Value = quantity == 0 ? 0 : quantity;
                row.Cells["colUnitPrice"].Value = unitPrice;

                decimal lineTotal = quantity * unitPrice;
                row.Cells["colLineTotal"].Value = lineTotal;
            }
            finally
            {
                _isUpdatingGrid = false;
            }
        }

        private void UpdateTotalAmount()
        {
            decimal total = 0m;

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                total += GetDecimalValue(row.Cells["colLineTotal"].Value);
            }

            lblTotalAmount.Text = $"{total:N0} VNĐ";
        }

        private int? GetNullableInt(object? value)
        {
            if (value == null || value == DBNull.Value) return null;

            if (int.TryParse(value.ToString(), out int number))
                return number;

            return null;
        }

        private int GetIntValue(object? value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            if (value is int intValue)
                return intValue;

            int.TryParse(Convert.ToString(value), out int result);
            return result;
        }

        private decimal GetDecimalValue(object? value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            if (value is decimal decimalValue)
                return decimalValue;

            string? text = Convert.ToString(value);

            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal result))
                return result;

            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                return result;

            return 0m;
        }

        private bool ValidateBeforeSave(out List<PurchaseItemInput> items)
        {
            items = new List<PurchaseItemInput>();

            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Không tìm thấy thông tin người đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierName.Focus();
                return false;
            }

            HashSet<int> selectedProductIds = new HashSet<int>();

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                int? productId = GetNullableInt(row.Cells["colProduct"].Value);
                int quantity = GetIntValue(row.Cells["colQuantity"].Value);
                decimal unitPrice = GetDecimalValue(row.Cells["colUnitPrice"].Value);

                bool isCompletelyEmpty = !productId.HasValue && quantity <= 0 && unitPrice <= 0;
                bool isBlankRow = !productId.HasValue && quantity == 1 && unitPrice == 0;

                if (isCompletelyEmpty || isBlankRow)
                    continue;

                if (!productId.HasValue)
                {
                    MessageBox.Show("Có dòng chi tiết chưa chọn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (quantity <= 0)
                {
                    MessageBox.Show("Số lượng nhập phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (unitPrice < 0)
                {
                    MessageBox.Show("Đơn giá nhập không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!selectedProductIds.Add(productId.Value))
                {
                    MessageBox.Show("Một sản phẩm chỉ nên xuất hiện 1 lần trong hóa đơn. Vui lòng gộp số lượng vào cùng 1 dòng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                items.Add(new PurchaseItemInput
                {
                    ProductId = productId.Value,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    LineTotal = quantity * unitPrice
                });
            }

            if (items.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất 1 sản phẩm nhập hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateBeforeSave(out List<PurchaseItemInput> items))
                return;

            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    using var transaction = db.Database.BeginTransaction();

                    string invoiceCode = txtInvoiceCode.Text.Trim();

                    if (db.MPurchaseInvoices.Any(x => x.PurchaseInvoiceCode == invoiceCode))
                    {
                        invoiceCode = GeneratePurchaseInvoiceCode();
                    }

                    MPurchaseInvoice invoice = new MPurchaseInvoice
                    {
                        PurchaseInvoiceCode = invoiceCode,
                        SupplierName = txtSupplierName.Text.Trim(),
                        SupplierPhone = string.IsNullOrWhiteSpace(txtSupplierPhone.Text) ? null : txtSupplierPhone.Text.Trim(),
                        ImportDate = dtpImportDate.Value,
                        TotalAmount = items.Sum(x => x.LineTotal),
                        Status = 1,
                        CreatedBy = Session.CurrentUser!.UserId,
                        CreatedAt = DateTime.Now,
                        Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim()
                    };

                    db.MPurchaseInvoices.Add(invoice);
                    db.SaveChanges();

                    foreach (PurchaseItemInput item in items)
                    {
                        MProduct? product = db.MProducts.FirstOrDefault(p => p.ProductId == item.ProductId);
                        if (product == null)
                        {
                            throw new Exception("Không tìm thấy sản phẩm có ID = " + item.ProductId);
                        }

                        MPurchaseInvoiceDetail detail = new MPurchaseInvoiceDetail
                        {
                            PurchaseInvoiceId = invoice.PurchaseInvoiceId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            LineTotal = item.LineTotal,
                            CreatedAt = DateTime.Now
                        };

                        db.MPurchaseInvoiceDetails.Add(detail);

                        product.StockQuantity += item.Quantity;
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    MessageBox.Show(
                        $"Tạo hóa đơn nhập thành công.\nMã hóa đơn: {invoice.PurchaseInvoiceCode}",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu hóa đơn nhập.\n\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đóng form nhập hàng không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private class ProductDisplayItem
        {
            public int ProductId { get; set; }
            public string DisplayText { get; set; } = string.Empty;
        }

        private class PurchaseItemInput
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }
    }
}