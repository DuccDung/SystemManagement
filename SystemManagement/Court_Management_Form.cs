using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Court_Management_Form : Form
    {
        private int? selectedCourtId = null;
        private int? selectedCourtPriceId = null;

        public Court_Management_Form()
        {
            InitializeComponent();
            AppAssets.ApplyFormIcon(this);
        }

        private void Court_Management_Form_Load(object sender, EventArgs e)
        {
            SetupStatusComboBox();
            SetupPriceStatusComboBox();
            SetupCourtGrid();
            SetupCourtPriceGrid();
            ClearCourtForm();
            ClearPriceForm();
            LoadCourts();
        }

        private void SetupStatusComboBox()
        {
            cboStatus.Items.Clear();
            cboStatus.Items.Add(new ComboBoxItem("Đang hoạt động", (byte)1));
            cboStatus.Items.Add(new ComboBoxItem("Tạm ngưng", (byte)0));
            cboStatus.SelectedIndex = 0;
        }

        private void SetupPriceStatusComboBox()
        {
            cboPriceIsActive.Items.Clear();
            cboPriceIsActive.Items.Add(new ComboBoxBoolItem("Đang áp dụng", true));
            cboPriceIsActive.Items.Add(new ComboBoxBoolItem("Ngưng áp dụng", false));
            cboPriceIsActive.SelectedIndex = 0;
        }

        private void SetupCourtGrid()
        {
            dgvCourts.AutoGenerateColumns = false;
            dgvCourts.Columns.Clear();
            dgvCourts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourts.MultiSelect = false;
            dgvCourts.ReadOnly = true;
            dgvCourts.AllowUserToAddRows = false;
            dgvCourts.AllowUserToDeleteRows = false;
            dgvCourts.RowHeadersVisible = false;
            dgvCourts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourts.BackgroundColor = Color.White;
            dgvCourts.BorderStyle = BorderStyle.None;

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtId",
                HeaderText = "ID",
                DataPropertyName = "CourtId",
                FillWeight = 45
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtCode",
                HeaderText = "Mã sân",
                DataPropertyName = "CourtCode",
                FillWeight = 80
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtName",
                HeaderText = "Tên sân",
                DataPropertyName = "CourtName",
                FillWeight = 130
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HourlyRate",
                HeaderText = "Giá cơ bản",
                DataPropertyName = "HourlyRate",
                FillWeight = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StatusText",
                HeaderText = "Trạng thái",
                DataPropertyName = "StatusText",
                FillWeight = 85
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText = "Ghi chú",
                DataPropertyName = "Notes",
                FillWeight = 120
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Ngày tạo",
                DataPropertyName = "CreatedAt",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        private void SetupCourtPriceGrid()
        {
            dgvCourtPrices.AutoGenerateColumns = false;
            dgvCourtPrices.Columns.Clear();
            dgvCourtPrices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourtPrices.MultiSelect = false;
            dgvCourtPrices.ReadOnly = true;
            dgvCourtPrices.AllowUserToAddRows = false;
            dgvCourtPrices.AllowUserToDeleteRows = false;
            dgvCourtPrices.RowHeadersVisible = false;
            dgvCourtPrices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourtPrices.BackgroundColor = Color.White;
            dgvCourtPrices.BorderStyle = BorderStyle.None;

            dgvCourtPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtPriceId",
                HeaderText = "ID",
                DataPropertyName = "CourtPriceId",
                FillWeight = 45
            });

            dgvCourtPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PriceType",
                HeaderText = "Loại giá",
                DataPropertyName = "PriceType",
                FillWeight = 120
            });

            dgvCourtPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PriceAmount",
                HeaderText = "Giá / giờ",
                DataPropertyName = "PriceAmount",
                FillWeight = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvCourtPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IsActiveText",
                HeaderText = "Áp dụng",
                DataPropertyName = "IsActiveText",
                FillWeight = 80
            });

            dgvCourtPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Mô tả",
                DataPropertyName = "Description",
                FillWeight = 150
            });

            dgvCourtPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Ngày tạo",
                DataPropertyName = "CreatedAt",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        private void LoadCourts()
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var data = db.MCourts
                        .OrderBy(x => x.CourtCode)
                        .Select(x => new
                        {
                            x.CourtId,
                            x.CourtCode,
                            x.CourtName,
                            x.HourlyRate,
                            StatusText = x.Status == 1 ? "Đang hoạt động" : "Tạm ngưng",
                            x.Notes,
                            x.CreatedAt
                        })
                        .ToList();

                    dgvCourts.DataSource = data;
                    lblTotalCourts.Text = $"Tổng số sân: {data.Count}";
                }

                if (selectedCourtId.HasValue)
                {
                    LoadCourtPrices(selectedCourtId.Value);
                }
                else
                {
                    dgvCourtPrices.DataSource = null;
                    lblSelectedCourt.Text = "Chưa chọn sân";
                    lblTotalPrices.Text = "Tổng số loại giá: 0";
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi tải dữ liệu",
                    "Không thể tải danh sách sân.",
                    ex.Message
                );
            }
        }

        private void LoadCourtPrices(int courtId)
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var court = db.MCourts.FirstOrDefault(x => x.CourtId == courtId);
                    if (court == null)
                    {
                        dgvCourtPrices.DataSource = null;
                        lblSelectedCourt.Text = "Chưa chọn sân";
                        lblTotalPrices.Text = "Tổng số loại giá: 0";
                        return;
                    }

                    lblSelectedCourt.Text = $"Đang quản lý giá cho: {court.CourtCode} - {court.CourtName}";

                    var data = db.MCourtPrices
                        .Where(x => x.CourtId == courtId)
                        .OrderBy(x => x.PriceType)
                        .Select(x => new
                        {
                            x.CourtPriceId,
                            x.PriceType,
                            x.PriceAmount,
                            IsActiveText = x.IsActive ? "Đang áp dụng" : "Ngưng áp dụng",
                            x.Description,
                            x.CreatedAt
                        })
                        .ToList();

                    dgvCourtPrices.DataSource = data;
                    lblTotalPrices.Text = $"Tổng số loại giá: {data.Count}";
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi tải dữ liệu",
                    "Không thể tải danh sách giá của sân.",
                    ex.Message
                );
            }
        }

        private void ClearCourtForm()
        {
            selectedCourtId = null;
            txtCourtCode.Clear();
            txtCourtName.Clear();
            txtHourlyRate.Clear();
            txtCourtNotes.Clear();
            cboStatus.SelectedIndex = 0;
            dgvCourts.ClearSelection();
            txtCourtCode.Focus();

            ClearPriceForm();
            dgvCourtPrices.DataSource = null;
            lblSelectedCourt.Text = "Chưa chọn sân";
            lblTotalPrices.Text = "Tổng số loại giá: 0";
        }

        private void ClearPriceForm()
        {
            selectedCourtPriceId = null;
            txtPriceType.Clear();
            txtPriceAmount.Clear();
            txtPriceDescription.Clear();
            cboPriceIsActive.SelectedIndex = 0;
            dgvCourtPrices.ClearSelection();
        }

        private bool ValidateCourtInput()
        {
            if (string.IsNullOrWhiteSpace(txtCourtCode.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập mã sân.");
                txtCourtCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCourtName.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập tên sân.");
                txtCourtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHourlyRate.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập giá cơ bản theo giờ.");
                txtHourlyRate.Focus();
                return false;
            }

            if (!decimal.TryParse(txtHourlyRate.Text.Trim(), out decimal rate) || rate < 0)
            {
                AppDialog.Warning("Dữ liệu không hợp lệ", "Giá cơ bản theo giờ phải là số hợp lệ và không âm.");
                txtHourlyRate.Focus();
                return false;
            }

            if (cboStatus.SelectedItem == null)
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng chọn trạng thái.");
                cboStatus.Focus();
                return false;
            }

            return true;
        }

        private bool ValidatePriceInput()
        {
            if (!selectedCourtId.HasValue)
            {
                AppDialog.Warning("Chưa chọn sân", "Vui lòng chọn sân trước khi quản lý loại giá.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPriceType.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập loại giá.");
                txtPriceType.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPriceAmount.Text))
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập giá theo giờ.");
                txtPriceAmount.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPriceAmount.Text.Trim(), out decimal priceAmount) || priceAmount < 0)
            {
                AppDialog.Warning("Dữ liệu không hợp lệ", "Giá theo giờ phải là số hợp lệ và không âm.");
                txtPriceAmount.Focus();
                return false;
            }

            if (cboPriceIsActive.SelectedItem == null)
            {
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng chọn trạng thái áp dụng.");
                cboPriceIsActive.Focus();
                return false;
            }

            return true;
        }

        private void btnAddCourt_Click(object sender, EventArgs e)
        {
            if (!ValidateCourtInput())
                return;

            try
            {
                string courtCode = txtCourtCode.Text.Trim();
                string courtName = txtCourtName.Text.Trim();
                decimal hourlyRate = decimal.Parse(txtHourlyRate.Text.Trim());
                byte status = ((ComboBoxItem)cboStatus.SelectedItem).Value;
                string? notes = string.IsNullOrWhiteSpace(txtCourtNotes.Text) ? null : txtCourtNotes.Text.Trim();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    bool codeExists = db.MCourts.Any(x => x.CourtCode == courtCode);
                    if (codeExists)
                    {
                        AppDialog.Warning(
                            "Dữ liệu bị trùng",
                            "Mã sân đã tồn tại.",
                            "Vui lòng nhập mã sân khác."
                        );
                        txtCourtCode.Focus();
                        return;
                    }

                    MCourt court = new MCourt
                    {
                        CourtCode = courtCode,
                        CourtName = courtName,
                        HourlyRate = hourlyRate,
                        Status = status,
                        Notes = notes,
                        CreatedAt = DateTime.Now
                    };

                    db.MCourts.Add(court);
                    db.SaveChanges();

                    MCourtPrice defaultPrice = new MCourtPrice
                    {
                        CourtId = court.CourtId,
                        PriceType = "Giá thường",
                        PriceAmount = hourlyRate,
                        Description = "Khởi tạo mặc định từ giá cơ bản của sân",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    db.MCourtPrices.Add(defaultPrice);
                    db.SaveChanges();

                    selectedCourtId = court.CourtId;
                }

                AppDialog.Success(
                    "Thêm thành công",
                    "Đã thêm sân mới và tạo loại giá mặc định thành công."
                );

                LoadCourts();
                LoadSelectedCourtToForm();
                LoadCourtPrices(selectedCourtId.Value);
                ClearPriceForm();
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi thêm dữ liệu",
                    "Không thể thêm sân mới.",
                    ex.Message
                );
            }
        }

        private void btnUpdateCourt_Click(object sender, EventArgs e)
        {
            if (selectedCourtId == null)
            {
                AppDialog.Warning(
                    "Chưa chọn dữ liệu",
                    "Vui lòng chọn sân cần cập nhật."
                );
                return;
            }

            if (!ValidateCourtInput())
                return;

            try
            {
                string courtCode = txtCourtCode.Text.Trim();
                string courtName = txtCourtName.Text.Trim();
                decimal hourlyRate = decimal.Parse(txtHourlyRate.Text.Trim());
                byte status = ((ComboBoxItem)cboStatus.SelectedItem).Value;
                string? notes = string.IsNullOrWhiteSpace(txtCourtNotes.Text) ? null : txtCourtNotes.Text.Trim();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var court = db.MCourts.FirstOrDefault(x => x.CourtId == selectedCourtId.Value);
                    if (court == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Sân cần cập nhật không tồn tại.");
                        return;
                    }

                    bool codeExists = db.MCourts.Any(x => x.CourtCode == courtCode && x.CourtId != court.CourtId);
                    if (codeExists)
                    {
                        AppDialog.Warning(
                            "Dữ liệu bị trùng",
                            "Mã sân đã tồn tại.",
                            "Vui lòng nhập mã sân khác."
                        );
                        txtCourtCode.Focus();
                        return;
                    }

                    court.CourtCode = courtCode;
                    court.CourtName = courtName;
                    court.HourlyRate = hourlyRate;
                    court.Status = status;
                    court.Notes = notes;

                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Cập nhật thành công",
                    "Đã cập nhật thông tin sân."
                );

                LoadCourts();
                LoadSelectedCourtToForm();
                LoadCourtPrices(selectedCourtId.Value);
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi cập nhật dữ liệu",
                    "Không thể cập nhật sân.",
                    ex.Message
                );
            }
        }

        private void btnDeleteCourt_Click(object sender, EventArgs e)
        {
            if (selectedCourtId == null)
            {
                AppDialog.Warning(
                    "Chưa chọn dữ liệu",
                    "Vui lòng chọn sân cần xóa."
                );
                return;
            }

            DialogResult confirm = AppDialog.Confirm(
                "Xác nhận xóa",
                "Bạn có chắc muốn xóa sân này không?",
                "Thao tác này không thể hoàn tác."
            );

            if (confirm != DialogResult.OK && confirm != DialogResult.Yes)
                return;

            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var court = db.MCourts.FirstOrDefault(x => x.CourtId == selectedCourtId.Value);
                    if (court == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Sân cần xóa không tồn tại.");
                        return;
                    }

                    bool hasBooking = db.MBookings.Any(x => x.CourtId == court.CourtId);
                    if (hasBooking)
                    {
                        AppDialog.Warning(
                            "Không thể xóa",
                            "Sân này đã phát sinh booking.",
                            "Bạn nên chuyển trạng thái sang 'Tạm ngưng' thay vì xóa."
                        );
                        return;
                    }

                    var courtPrices = db.MCourtPrices.Where(x => x.CourtId == court.CourtId).ToList();
                    if (courtPrices.Count > 0)
                    {
                        db.MCourtPrices.RemoveRange(courtPrices);
                    }

                    db.MCourts.Remove(court);
                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Xóa thành công",
                    "Đã xóa sân và toàn bộ loại giá khỏi hệ thống."
                );

                ClearCourtForm();
                LoadCourts();
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi xóa dữ liệu",
                    "Không thể xóa sân.",
                    ex.Message
                );
            }
        }

        private void btnRefreshCourt_Click(object sender, EventArgs e)
        {
            ClearCourtForm();
            LoadCourts();
        }

        private void dgvCourts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCourts.Rows[e.RowIndex].Cells["CourtId"].Value == null)
                return;

            try
            {
                int courtId = Convert.ToInt32(dgvCourts.Rows[e.RowIndex].Cells["CourtId"].Value);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var court = db.MCourts.FirstOrDefault(x => x.CourtId == courtId);
                    if (court == null)
                        return;

                    selectedCourtId = court.CourtId;
                    txtCourtCode.Text = court.CourtCode;
                    txtCourtName.Text = court.CourtName;
                    txtHourlyRate.Text = court.HourlyRate.ToString("0.##");
                    txtCourtNotes.Text = court.Notes ?? "";

                    for (int i = 0; i < cboStatus.Items.Count; i++)
                    {
                        if (((ComboBoxItem)cboStatus.Items[i]).Value == court.Status)
                        {
                            cboStatus.SelectedIndex = i;
                            break;
                        }
                    }
                }

                ClearPriceForm();
                LoadCourtPrices(courtId);
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi chọn dữ liệu",
                    "Không thể hiển thị thông tin sân.",
                    ex.Message
                );
            }
        }

        private void btnAddPrice_Click(object sender, EventArgs e)
        {
            if (!ValidatePriceInput())
                return;

            try
            {
                string priceType = txtPriceType.Text.Trim();
                decimal priceAmount = decimal.Parse(txtPriceAmount.Text.Trim());
                bool isActive = ((ComboBoxBoolItem)cboPriceIsActive.SelectedItem).Value;
                string? description = string.IsNullOrWhiteSpace(txtPriceDescription.Text) ? null : txtPriceDescription.Text.Trim();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    bool exists = db.MCourtPrices.Any(x =>
                        x.CourtId == selectedCourtId.Value &&
                        x.PriceType == priceType);

                    if (exists)
                    {
                        AppDialog.Warning(
                            "Dữ liệu bị trùng",
                            "Loại giá này đã tồn tại cho sân đã chọn.",
                            "Vui lòng nhập tên loại giá khác."
                        );
                        txtPriceType.Focus();
                        return;
                    }

                    MCourtPrice courtPrice = new MCourtPrice
                    {
                        CourtId = selectedCourtId.Value,
                        PriceType = priceType,
                        PriceAmount = priceAmount,
                        Description = description,
                        IsActive = isActive,
                        CreatedAt = DateTime.Now
                    };

                    db.MCourtPrices.Add(courtPrice);
                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Thêm thành công",
                    "Đã thêm loại giá cho sân."
                );

                ClearPriceForm();
                LoadCourtPrices(selectedCourtId.Value);
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi thêm dữ liệu",
                    "Không thể thêm loại giá.",
                    ex.Message
                );
            }
        }

        private void btnUpdatePrice_Click(object sender, EventArgs e)
        {
            if (selectedCourtId == null)
            {
                AppDialog.Warning("Chưa chọn sân", "Vui lòng chọn sân trước.");
                return;
            }

            if (selectedCourtPriceId == null)
            {
                AppDialog.Warning("Chưa chọn loại giá", "Vui lòng chọn loại giá cần cập nhật.");
                return;
            }

            if (!ValidatePriceInput())
                return;

            try
            {
                string priceType = txtPriceType.Text.Trim();
                decimal priceAmount = decimal.Parse(txtPriceAmount.Text.Trim());
                bool isActive = ((ComboBoxBoolItem)cboPriceIsActive.SelectedItem).Value;
                string? description = string.IsNullOrWhiteSpace(txtPriceDescription.Text) ? null : txtPriceDescription.Text.Trim();

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var courtPrice = db.MCourtPrices.FirstOrDefault(x => x.CourtPriceId == selectedCourtPriceId.Value);
                    if (courtPrice == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Loại giá cần cập nhật không tồn tại.");
                        return;
                    }

                    bool exists = db.MCourtPrices.Any(x =>
                        x.CourtId == selectedCourtId.Value &&
                        x.PriceType == priceType &&
                        x.CourtPriceId != courtPrice.CourtPriceId);

                    if (exists)
                    {
                        AppDialog.Warning(
                            "Dữ liệu bị trùng",
                            "Loại giá này đã tồn tại cho sân đã chọn.",
                            "Vui lòng nhập tên loại giá khác."
                        );
                        txtPriceType.Focus();
                        return;
                    }

                    courtPrice.PriceType = priceType;
                    courtPrice.PriceAmount = priceAmount;
                    courtPrice.Description = description;
                    courtPrice.IsActive = isActive;

                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Cập nhật thành công",
                    "Đã cập nhật loại giá."
                );

                ClearPriceForm();
                LoadCourtPrices(selectedCourtId.Value);
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi cập nhật dữ liệu",
                    "Không thể cập nhật loại giá.",
                    ex.Message
                );
            }
        }

        private void btnDeletePrice_Click(object sender, EventArgs e)
        {
            if (selectedCourtPriceId == null)
            {
                AppDialog.Warning("Chưa chọn loại giá", "Vui lòng chọn loại giá cần xóa.");
                return;
            }

            DialogResult confirm = AppDialog.Confirm(
                "Xác nhận xóa",
                "Bạn có chắc muốn xóa loại giá này không?",
                "Thao tác này không thể hoàn tác."
            );

            if (confirm != DialogResult.OK && confirm != DialogResult.Yes)
                return;

            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var courtPrice = db.MCourtPrices.FirstOrDefault(x => x.CourtPriceId == selectedCourtPriceId.Value);
                    if (courtPrice == null)
                    {
                        AppDialog.Error("Không tìm thấy dữ liệu", "Loại giá cần xóa không tồn tại.");
                        return;
                    }

                    bool usedInBooking = db.MBookings.Any(x => x.CourtPriceId == courtPrice.CourtPriceId);
                    bool usedInInvoice = db.MInvoices.Any(x => x.CourtPriceId == courtPrice.CourtPriceId);

                    if (usedInBooking || usedInInvoice)
                    {
                        AppDialog.Warning(
                            "Không thể xóa",
                            "Loại giá này đã phát sinh dữ liệu booking hoặc hóa đơn.",
                            "Bạn nên chuyển trạng thái sang 'Ngưng áp dụng' thay vì xóa."
                        );
                        return;
                    }

                    db.MCourtPrices.Remove(courtPrice);
                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Xóa thành công",
                    "Đã xóa loại giá."
                );

                ClearPriceForm();
                LoadCourtPrices(selectedCourtId.Value);
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi xóa dữ liệu",
                    "Không thể xóa loại giá.",
                    ex.Message
                );
            }
        }

        private void btnRefreshPrice_Click(object sender, EventArgs e)
        {
            ClearPriceForm();

            if (selectedCourtId.HasValue)
                LoadCourtPrices(selectedCourtId.Value);
        }

        private void dgvCourtPrices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCourtPrices.Rows[e.RowIndex].Cells["CourtPriceId"].Value == null)
                return;

            try
            {
                int courtPriceId = Convert.ToInt32(dgvCourtPrices.Rows[e.RowIndex].Cells["CourtPriceId"].Value);

                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var courtPrice = db.MCourtPrices.FirstOrDefault(x => x.CourtPriceId == courtPriceId);
                    if (courtPrice == null)
                        return;

                    selectedCourtPriceId = courtPrice.CourtPriceId;
                    txtPriceType.Text = courtPrice.PriceType;
                    txtPriceAmount.Text = courtPrice.PriceAmount.ToString("0.##");
                    txtPriceDescription.Text = courtPrice.Description ?? "";

                    for (int i = 0; i < cboPriceIsActive.Items.Count; i++)
                    {
                        if (((ComboBoxBoolItem)cboPriceIsActive.Items[i]).Value == courtPrice.IsActive)
                        {
                            cboPriceIsActive.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi chọn dữ liệu",
                    "Không thể hiển thị thông tin loại giá.",
                    ex.Message
                );
            }
        }

        private void LoadSelectedCourtToForm()
        {
            if (!selectedCourtId.HasValue)
                return;

            using (HanakaDbContext db = new HanakaDbContext())
            {
                var court = db.MCourts.FirstOrDefault(x => x.CourtId == selectedCourtId.Value);
                if (court == null)
                    return;

                txtCourtCode.Text = court.CourtCode;
                txtCourtName.Text = court.CourtName;
                txtHourlyRate.Text = court.HourlyRate.ToString("0.##");
                txtCourtNotes.Text = court.Notes ?? "";

                for (int i = 0; i < cboStatus.Items.Count; i++)
                {
                    if (((ComboBoxItem)cboStatus.Items[i]).Value == court.Status)
                    {
                        cboStatus.SelectedIndex = i;
                        break;
                    }
                }
            }
        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public byte Value { get; set; }

        public ComboBoxItem(string text, byte value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }

    public class ComboBoxBoolItem
    {
        public string Text { get; set; }
        public bool Value { get; set; }

        public ComboBoxBoolItem(string text, bool value)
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