using System;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Booking_Start_Form : Form
    {
        private readonly int _courtId;
        private MCourt? _selectedCourt;

        public Booking_Start_Form(int courtId)
        {
            InitializeComponent();
            _courtId = courtId;
        }

        private void Booking_Start_Form_Load(object sender, EventArgs e)
        {
            LoadCourtInfo();
        }

        private void LoadCourtInfo()
        {
            using (HanakaDbContext db = new HanakaDbContext())
            {
                _selectedCourt = db.MCourts.FirstOrDefault(x => x.CourtId == _courtId);

                if (_selectedCourt == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin sân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txtCourtCode.Text = _selectedCourt.CourtCode;
                txtCourtName.Text = _selectedCourt.CourtName;
                txtHourlyRate.Text = _selectedCourt.HourlyRate.ToString("N0") + " VNĐ";
                txtBookingCode.Text = GenerateBookingCodePreview();
                txtStartTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                txtCustomerName.Text = "Khách lẻ";
            }
        }

        private string GenerateBookingCodePreview()
        {
            return "BK" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private string GenerateUniqueBookingCode(HanakaDbContext db)
        {
            string code;
            do
            {
                code = "BK" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }
            while (db.MBookings.Any(x => x.BookingCode == code));

            return code;
        }

        private string GenerateCustomerCode(HanakaDbContext db)
        {
            string code;
            do
            {
                code = "CUS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }
            while (db.MCustomers.Any(x => x.CustomerCode == code));

            return code;
        }

        private void btnStartBooking_Click(object sender, EventArgs e)
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    bool hasActiveBooking = db.MBookings.Any(b => b.CourtId == _courtId && b.Status == 1);
                    if (hasActiveBooking)
                    {
                        MessageBox.Show(
                            "Sân này đang có khách thuê. Không thể tạo thêm booking.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    string customerName = string.IsNullOrWhiteSpace(txtCustomerName.Text)
                        ? "Khách lẻ"
                        : txtCustomerName.Text.Trim();

                    string? customerPhone = string.IsNullOrWhiteSpace(txtCustomerPhone.Text)
                        ? null
                        : txtCustomerPhone.Text.Trim();

                    string? email = string.IsNullOrWhiteSpace(txtEmail.Text)
                        ? null
                        : txtEmail.Text.Trim();

                    string? address = string.IsNullOrWhiteSpace(txtAddress.Text)
                        ? null
                        : txtAddress.Text.Trim();

                    string? customerNotes = string.IsNullOrWhiteSpace(txtCustomerNotes.Text)
                        ? null
                        : txtCustomerNotes.Text.Trim();

                    MCustomer? customer = null;

                    if (!string.IsNullOrWhiteSpace(customerPhone))
                    {
                        customer = db.MCustomers.FirstOrDefault(x => x.Phone == customerPhone);

                        if (customer != null)
                        {
                            customer.FullName = customerName;
                            customer.Email = email;
                            customer.Address = address;
                            customer.Notes = customerNotes;
                        }
                        else
                        {
                            customer = new MCustomer
                            {
                                CustomerCode = GenerateCustomerCode(db),
                                FullName = customerName,
                                Phone = customerPhone,
                                Email = email,
                                Address = address,
                                Notes = customerNotes,
                                IsActive = true,
                                CreatedAt = DateTime.Now
                            };
                            db.MCustomers.Add(customer);
                        }

                        db.SaveChanges();
                    }

                    DateTime startTime = DateTime.Now;
                    string bookingCode = GenerateUniqueBookingCode(db);

                    decimal depositAmount = 0;
                    decimal.TryParse(txtDepositAmount.Text.Replace(",", "").Trim(), out depositAmount);

                    MBooking booking = new MBooking
                    {
                        BookingCode = bookingCode,
                        CustomerId = customer?.CustomerId,
                        CustomerName = customerName,
                        CustomerPhone = customerPhone,
                        CourtId = _courtId,
                        StartTime = startTime,
                        Status = 1,
                        DepositAmount = depositAmount,
                        Notes = string.IsNullOrWhiteSpace(txtBookingNotes.Text) ? null : txtBookingNotes.Text.Trim(),
                        CreatedBy = Session.CurrentUser != null ? Session.CurrentUser.UserId : 1,
                        CreatedAt = DateTime.Now
                    };

                    db.MBookings.Add(booking);
                    db.SaveChanges();

                    MessageBox.Show(
                        $"Đã nhận khách vào sân thành công.\nMã booking: {booking.BookingCode}",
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
                    "Không thể bắt đầu booking.\n\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}