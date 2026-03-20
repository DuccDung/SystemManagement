using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MCourtPrice
{
    public int CourtPriceId { get; set; }

    public int CourtId { get; set; }

    public string PriceType { get; set; } = null!;

    public decimal PriceAmount { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual MCourt Court { get; set; } = null!;

    public virtual ICollection<MBooking> MBookings { get; set; } = new List<MBooking>();

    public virtual ICollection<MInvoice> MInvoices { get; set; } = new List<MInvoice>();
}