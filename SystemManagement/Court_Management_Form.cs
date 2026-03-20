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

        public Court_Management_Form()
        {
            InitializeComponent();
        }

        private void Court_Management_Form_Load(object sender, EventArgs e)
        {
            SetupStatusComboBox();
            SetupGrid();
            ClearForm();
            LoadCourts();
        }

        private void SetupStatusComboBox()
        {
            cboStatus.Items.Clear();
            cboStatus.Items.Add(new ComboBoxItem("Đang hoạt động", (byte)1));
            cboStatus.Items.Add(new ComboBoxItem("Tạm ngưng", (byte)0));
            cboStatus.SelectedIndex = 0;
        }

        private void SetupGrid()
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

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtId",
                HeaderText = "ID",
                DataPropertyName = "CourtId",
                FillWeight = 50
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtCode",
                HeaderText = "Mã sân",
                DataPropertyName = "CourtCode",
                FillWeight = 90
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourtName",
                HeaderText = "Tên sân",
                DataPropertyName = "CourtName",
                FillWeight = 150
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HourlyRate",
                HeaderText = "Giá / giờ",
                DataPropertyName = "HourlyRate",
                FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StatusText",
                HeaderText = "Trạng thái",
                DataPropertyName = "StatusText",
                FillWeight = 90
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText = "Ghi chú",
                DataPropertyName = "Notes",
                FillWeight = 140
            });

            dgvCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "Ngày tạo",
                DataPropertyName = "CreatedAt",
                FillWeight = 110,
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
                    lblTotal.Text = $"Tổng số sân: {data.Count}";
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

        private void ClearForm()
        {
            selectedCourtId = null;
            txtCourtCode.Clear();
            txtCourtName.Clear();
            txtHourlyRate.Clear();
            txtNotes.Clear();
            cboStatus.SelectedIndex = 0;
            dgvCourts.ClearSelection();
            txtCourtCode.Focus();
        }

        private bool ValidateInput()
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
                AppDialog.Warning("Thiếu dữ liệu", "Vui lòng nhập giá theo giờ.");
                txtHourlyRate.Focus();
                return false;
            }

            if (!decimal.TryParse(txtHourlyRate.Text.Trim(), out decimal rate) || rate < 0)
            {
                AppDialog.Warning("Dữ liệu không hợp lệ", "Giá theo giờ phải là số hợp lệ và không âm.");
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string courtCode = txtCourtCode.Text.Trim();
                string courtName = txtCourtName.Text.Trim();
                decimal hourlyRate = decimal.Parse(txtHourlyRate.Text.Trim());
                byte status = ((ComboBoxItem)cboStatus.SelectedItem).Value;
                string? notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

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
                }

                AppDialog.Success(
                    "Thêm thành công",
                    "Đã thêm sân mới thành công."
                );

                ClearForm();
                LoadCourts();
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCourtId == null)
            {
                AppDialog.Warning(
                    "Chưa chọn dữ liệu",
                    "Vui lòng chọn sân cần cập nhật."
                );
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string courtCode = txtCourtCode.Text.Trim();
                string courtName = txtCourtName.Text.Trim();
                decimal hourlyRate = decimal.Parse(txtHourlyRate.Text.Trim());
                byte status = ((ComboBoxItem)cboStatus.SelectedItem).Value;
                string? notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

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

                ClearForm();
                LoadCourts();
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

        private void btnDelete_Click(object sender, EventArgs e)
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

                    db.MCourts.Remove(court);
                    db.SaveChanges();
                }

                AppDialog.Success(
                    "Xóa thành công",
                    "Đã xóa sân khỏi hệ thống."
                );

                ClearForm();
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearForm();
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
                    txtNotes.Text = court.Notes ?? "";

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
            catch (Exception ex)
            {
                AppDialog.Error(
                    "Lỗi chọn dữ liệu",
                    "Không thể hiển thị thông tin sân.",
                    ex.Message
                );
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
}