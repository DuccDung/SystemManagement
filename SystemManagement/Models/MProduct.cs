using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MProduct
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string? Category { get; set; }

    public decimal UnitPrice { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<MBookingProduct> MBookingProducts { get; set; } = new List<MBookingProduct>();
    public virtual ICollection<MPurchaseInvoiceDetail> MPurchaseInvoiceDetails { get; set; } = new List<MPurchaseInvoiceDetail>();
}