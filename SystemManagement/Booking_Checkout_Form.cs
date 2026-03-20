using System;
using System.Linq;
using System.Windows.Forms;
using SystemManagement.Models;

namespace SystemManagement
{
    public partial class Booking_Checkout_Form : Form
    {
        private readonly long _bookingId;
        private MBooking? _booking;
        private MCourt? _court;

        public Booking_Checkout_Form(long bookingId)
        {
            InitializeComponent();
            _bookingId = bookingId;
            AppAssets.ApplyFormIcon(this);
        }

        private void Booking_Checkout_Form_Load(object sender, EventArgs e)
        {
            LoadBookingInfo();
            CalculatePaymentPreview();
        }

        private void LoadBookingInfo()
        {
            using (HanakaDbContext db = new HanakaDbContext())
            {
                _booking = db.MBookings.FirstOrDefault(x => x.BookingId == _bookingId);

                if (_booking == null)
                {
                    MessageBox.Show("Không tìm thấy booking.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                _court = db.MCourts.FirstOrDefault(x => x.CourtId == _booking.CourtId);

                if (_court == null)
                {
                    MessageBox.Show("Không tìm thấy sân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txtBookingCode.Text = _booking.BookingCode;
                txtCourtCode.Text = _court.CourtCode;
                txtCourtName.Text = _court.CourtName;
                txtHourlyRate.Text = _court.HourlyRate.ToString("N0") + " VNĐ";
                txtCustomerName.Text = string.IsNullOrWhiteSpace(_booking.CustomerName) ? "Khách lẻ" : _booking.CustomerName;
                txtCustomerPhone.Text = _booking.CustomerPhone ?? "";
                txtStartTime.Text = _booking.StartTime.ToString("dd/MM/yyyy HH:mm:ss");
                txtCheckoutTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                txtDepositAmount.Text = _booking.DepositAmount.ToString("N0");
            }
        }

        private void CalculatePaymentPreview()
        {
            if (_booking == null || _court == null)
                return;

            DateTime checkoutTime = DateTime.Now;
            TimeSpan duration = checkoutTime - _booking.StartTime;

            if (duration.TotalMinutes < 1)
                duration = TimeSpan.FromMinutes(1);

            decimal totalHours = (decimal)duration.TotalMinutes / 60m;
            decimal totalAmount = totalHours * _court.HourlyRate;
            decimal deposit = _booking.DepositAmount;
            decimal finalAmount = totalAmount - deposit;

            if (finalAmount < 0)
                finalAmount = 0;

            txtDurationMinutes.Text = Math.Round(duration.TotalMinutes, 0).ToString("N0") + " phút";
            txtDurationHours.Text = Math.Round(totalHours, 2).ToString("N2") + " giờ";
            txtTotalAmount.Text = totalAmount.ToString("N0") + " VNĐ";
            txtFinalAmount.Text = finalAmount.ToString("N0") + " VNĐ";
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                using (HanakaDbContext db = new HanakaDbContext())
                {
                    var booking = db.MBookings.FirstOrDefault(x => x.BookingId == _bookingId);
                    if (booking == null)
                    {
                        MessageBox.Show("Booking không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var court = db.MCourts.FirstOrDefault(x => x.CourtId == booking.CourtId);
                    if (court == null)
                    {
                        MessageBox.Show("Sân không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DateTime endTime = DateTime.Now;
                    TimeSpan duration = endTime - booking.StartTime;
                    if (duration.TotalMinutes < 1)
                        duration = TimeSpan.FromMinutes(1);

                    decimal totalHours = (decimal)duration.TotalMinutes / 60m;
                    decimal totalAmount = totalHours * court.HourlyRate;
                    decimal finalAmount = totalAmount - booking.DepositAmount;
                    if (finalAmount < 0)
                        finalAmount = 0;

                    DialogResult confirm = MessageBox.Show(
                        $"Xác nhận trả sân?\n\n" +
                        $"Khách: {booking.CustomerName}\n" +
                        $"Giờ vào: {booking.StartTime:dd/MM/yyyy HH:mm:ss}\n" +
                        $"Giờ ra: {endTime:dd/MM/yyyy HH:mm:ss}\n" +
                        $"Tổng giờ: {Math.Round(totalHours, 2):N2} giờ\n" +
                        $"Tổng tiền: {totalAmount:N0} VNĐ\n" +
                        $"Tiền cọc: {booking.DepositAmount:N0} VNĐ\n" +
                        $"Cần thanh toán: {finalAmount:N0} VNĐ",
                        "Xác nhận thanh toán",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                        return;

                    booking.EndTime = endTime;
                    booking.Status = 2;

                    db.SaveChanges();

                    MessageBox.Show(
                        $"Thanh toán thành công.\nSố tiền khách thanh toán: {finalAmount:N0} VNĐ",
                        "Hoàn tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thanh toán / trả sân.\n\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRefreshNow_Click(object sender, EventArgs e)
        {
            txtCheckoutTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            CalculatePaymentPreview();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}