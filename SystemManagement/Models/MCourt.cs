using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MCourt
{
    public int CourtId { get; set; }

    public string CourtCode { get; set; } = null!;

    public string CourtName { get; set; } = null!;

    public decimal HourlyRate { get; set; }

    public byte Status { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<MBooking> MBookings { get; set; } = new List<MBooking>();

    public virtual ICollection<MCourtPrice> MCourtPrices { get; set; } = new List<MCourtPrice>();
}