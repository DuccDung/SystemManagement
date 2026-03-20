using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MBooking
{
    public long BookingId { get; set; }

    public string BookingCode { get; set; } = null!;

    public int? CustomerId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string? CustomerPhone { get; set; }

    public int CourtId { get; set; }

    public int? CourtPriceId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public byte Status { get; set; }

    public decimal DepositAmount { get; set; }

    public string? Notes { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual MCustomer? Customer { get; set; }

    public virtual MCourt Court { get; set; } = null!;

    public virtual MCourtPrice? CourtPrice { get; set; }

    public virtual MUser CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MBookingProduct> MBookingProducts { get; set; } = new List<MBookingProduct>();

    public virtual ICollection<MInvoice> MInvoices { get; set; } = new List<MInvoice>();
}