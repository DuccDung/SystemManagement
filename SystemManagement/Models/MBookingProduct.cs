using System;

namespace SystemManagement.Models;

public partial class MBookingProduct
{
    public long BookingProductId { get; set; }

    public long BookingId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual MBooking Booking { get; set; } = null!;

    public virtual MProduct Product { get; set; } = null!;
}