using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MUser
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Role { get; set; } = null!;
    public virtual ICollection<MBooking> MBookings { get; set; } = new List<MBooking>();
    public virtual ICollection<MInvoice> MInvoices { get; set; } = new List<MInvoice>();
    public virtual ICollection<MPurchaseInvoice> MPurchaseInvoices { get; set; } = new List<MPurchaseInvoice>();
}
