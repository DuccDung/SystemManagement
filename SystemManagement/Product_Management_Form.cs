using System;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Product_Management_Form : Form
    {
        private int? selectedProductId = null;

        public Product_Management_Form()
        {
            InitializeComponent();
            AppAssets.ApplyFormIcon(this);
        }

        private void Product_Management_Form_Load(object sender, EventArgs e)
        {
            SetupStatusComboBox();
            SetupGrid();
            ClearForm();
            LoadProducts();
        }

        private void SetupStatusComboBox()
        {
            cboIsActive.Items.Clear();
            cboIsActive.Items.Add(new ProductStatusItem("Đang hoạt động", true));
            cboIsActive.Items.Add(new ProductStatusItem("Ngừng kinh doanh", false));
            cboIsActive.SelectedIndex = 0;
        }

        private void SetupGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductId",
                HeaderText = "ID",
                DataPropertyName = "ProductId",
                FillWeight = 50
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductCode",
                HeaderText = "Mã SP",
                DataPropertyName = "ProductCode",
                FillWeight = 90
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "ProductName",
                FillWeight = 140
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Danh mục",
                DataPropertyName = "Category",
                FillWeight = 100
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "UnitPrice",
                FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StockQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = "StockQuantity",
                FillWeight = 70
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StatusText",
                HeaderText = "Trạng thái",
                DataPropertyName = "StatusText",
                FillWeight = 90
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText = "Ghi chú",
                DataPropertyName = "Notes",
                FillWeight = 120
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Ngày tạo",
                DataPropertyName = "CreatedAt",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        private void LoadProducts()
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var data = db.MProducts
                        .OrderBy(x => x.ProductCode)
                        .Select(x => new
                        {
                            x.ProductId,
                            x.ProductCode,
                            x.ProductName,
                            x.Category,
                            x.UnitPrice,
                            x.StockQuantity,
                            StatusText = x.IsActive ? "Đang hoạt động" : "Ngừng kinh doanh",
                            x.Notes,
                            x.CreatedAt
                        })
                        .ToList();

                    dgvProducts.DataSource = data;
                    lblTotal.Text = $"Tổng số sản phẩm: {data.Count}";
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi tải dữ liệu",
                    "Không thể tải danh sách sản phẩm.",
                    ex.Message
                );
            }
        }

        private void ClearForm()
        {
            selectedProductId = null;
            txtProductCode.Clear();
            txtProductName.Clear();
            txtCategory.Clear();
            txtUnitPrice.Clear();
            txtStockQuantity.Clear();
            txtNotes.Clear();
            cboIsActive.SelectedIndex = 0;
            dgvProducts.ClearSelection();
            txtProductCode.Focus();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập mã sản phẩm.");
                txtProductCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập tên sản phẩm.");
                txtProductName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUnitPrice.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập đơn giá.");
                txtUnitPrice.Focus();
                return false;
            }

            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal unitPrice) || unitPrice < 0)
            {
                AppDialog.Warning("Dữ liệu không hợp lệ", "Đơn giá phải là số hợp lệ và không âm.");
                txtUnitPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStockQuantity.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập số lượng tồn.");
                txtStockQuantity.Focus();
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text.Trim(), out int stockQty) || stockQty < 0)
            {
                AppDialog.Warning("Dữ liệu không hợp lệ", "Số lượng tồn phải là số nguyên không âm.");
                txtStockQuantity.Focus();
                return false;
            }

            if (cboIsActive.SelectedItem == null)
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng chọn trạng thái.");
                cboIsActive.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string productCode = txtProductCode.Text.Trim();
                string productName = txtProductName.Text.Trim();
                string? category = string.IsNullOrWhiteSpace(txtCategory.Text) ? null : txtCategory.Text.Trim();
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text.Trim());
                int stockQuantity = int.Parse(txtStockQuantity.Text.Trim());
                bool isActive = ((ProductStatusItem)cboIsActive.SelectedItem).Value;
                string? notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    bool codeExists = db.MProducts.Any(x => x.ProductCode == productCode);
                    if (codeExists)
                    {
                        AppDialog.Warning(
                            "Dữ liệu bị trùng",
                            "Mã sản phẩm đã tồn tại.",
                            "Vui lòng nhập mã sản phẩm khác."
                        );
                        txtProductCode.Focus();
                        return;
                    }

                    MProduct product = new MProduct
                    {
                        ProductCode = productCode,
                        ProductName = productName,
                        Category = category,
                        UnitPrice = unitPrice,
                        StockQuantity = stockQuantity,
                        IsActive = isActive,
                        Notes = notes,
                        CreatedAt = DateTime.Now
                    };

                    db.MProducts.Add(product);
                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Thêm thành công",
                    "Đã thêm sản phẩm mới thành công."
                );

                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi thêm dữ liệu",
                    "Không thể thêm sản phẩm mới.",
                    ex.Message
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                AppDialog.Warning(
                    "Chưa chọn dữ liệu",
                    "Vui lòng chọn sản phẩm cần cập nhật."
                );
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string productCode = txtProductCode.Text.Trim();
                string productName = txtProductName.Text.Trim();
                string? category = string.IsNullOrWhiteSpace(txtCategory.Text) ? null : txtCategory.Text.Trim();
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text.Trim());
                int stockQuantity = int.Parse(txtStockQuantity.Text.Trim());
                bool isActive = ((ProductStatusItem)cboIsActive.SelectedItem).Value;
                string? notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var product = db.MProducts.FirstOrDefault(x => x.ProductId == selectedProductId.Value);
                    if (product == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Sản phẩm cần cập nhật không tồn tại.");
                        return;
                    }

                    bool codeExists = db.MProducts.Any(x => x.ProductCode == productCode && x.ProductId != product.ProductId);
                    if (codeExists)
                    {
                        AppDialog.Warning(
                            "Dữ liệu bị trùng",
                            "Mã sản phẩm đã tồn tại.",
                            "Vui lòng nhập mã sản phẩm khác."
                        );
                        txtProductCode.Focus();
                        return;
                    }

                    product.ProductCode = productCode;
                    product.ProductName = productName;
                    product.Category = category;
                    product.UnitPrice = unitPrice;
                    product.StockQuantity = stockQuantity;
                    product.IsActive = isActive;
                    product.Notes = notes;

                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Cập nhật thành công",
                    "Đã cập nhật thông tin sản phẩm."
                );

                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi cập nhật dữ liệu",
                    "Không thể cập nhật sản phẩm.",
                    ex.Message
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                AppDialog.Warning(
                    "Chưa chọn dữ liệu",
                    "Vui lòng chọn sản phẩm cần xóa."
                );
                return;
            }

            DialogResult confirm = AppDialog.Confirm(
                "Xác nhận xóa",
                "Bạn có chắc muốn xóa sản phẩm này không?",
                "Thao tác này không thể hoàn tác."
            );

            if (confirm != DialogResult.OK && confirm != DialogResult.Yes)
                return;

            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var product = db.MProducts.FirstOrDefault(x => x.ProductId == selectedProductId.Value);
                    if (product == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Sản phẩm cần xóa không tồn tại.");
                        return;
                    }

                    bool hasBookingProduct = db.MBookingProducts.Any(x => x.ProductId == product.ProductId);
                    bool hasPurchaseDetail = db.MPurchaseInvoiceDetails.Any(x => x.ProductId == product.ProductId);

                    if (hasBookingProduct || hasPurchaseDetail)
                    {
                        AppDialog.Warning(
                            "Không thể xóa",
                            "Sản phẩm này đã phát sinh dữ liệu nhập hàng hoặc bán hàng.",
                            "Bạn nên chuyển trạng thái sang 'Ngừng kinh doanh' thay vì xóa."
                        );
                        return;
                    }

                    db.MProducts.Remove(product);
                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Xóa thành công",
                    "Đã xóa sản phẩm khỏi hệ thống."
                );

                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi xóa dữ liệu",
                    "Không thể xóa sản phẩm.",
                    ex.Message
                );
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadProducts();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].Cells["ProductId"].Value == null)
                return;

            try
            {
                int productId = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells["ProductId"].Value);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var product = db.MProducts.FirstOrDefault(x => x.ProductId == productId);
                    if (product == null)
                        return;

                    selectedProductId = product.ProductId;
                    txtProductCode.Text = product.ProductCode;
                    txtProductName.Text = product.ProductName;
                    txtCategory.Text = product.Category ?? "";
                    txtUnitPrice.Text = product.UnitPrice.ToString("0.##");
                    txtStockQuantity.Text = product.StockQuantity.ToString();
                    txtNotes.Text = product.Notes ?? "";

                    for (int i = 0; i < cboIsActive.Items.Count; i++)
                    {
                        if (((ProductStatusItem)cboIsActive.Items[i]).Value == product.IsActive)
                        {
                            cboIsActive.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi chọn dữ liệu",
                    "Không thể hiển thị thông tin sản phẩm.",
                    ex.Message
                );
            }
        }
    }

    public class ProductStatusItem
    {
        public string Text { get; set; }
        public bool Value { get; set; }

        public ProductStatusItem(string text, bool value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}