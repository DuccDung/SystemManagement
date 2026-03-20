using System;

namespace SystemManagement.Models;

public partial class MInvoice
{
    public long InvoiceId { get; set; }

    public string InvoiceCode { get; set; } = null!;

    public long BookingId { get; set; }

    public int? CourtPriceId { get; set; }

    public decimal CourtAmount { get; set; }

    public decimal ProductAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal DepositAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public byte Status { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? Notes { get; set; }

    public virtual MBooking Booking { get; set; } = null!;

    public virtual MCourtPrice? CourtPrice { get; set; }

    public virtual MUser CreatedByNavigation { get; set; } = null!;
}