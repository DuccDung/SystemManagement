using System;
using System.Collections.Generic;

namespace SystemManagement.Models;

public partial class MPurchaseInvoice
{
    public long PurchaseInvoiceId { get; set; }

    public string PurchaseInvoiceCode { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string? SupplierPhone { get; set; }

    public DateTime ImportDate { get; set; }

    public decimal TotalAmount { get; set; }

    public byte Status { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Notes { get; set; }

    public virtual MUser CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MPurchaseInvoiceDetail> MPurchaseInvoiceDetails { get; set; } = new List<MPurchaseInvoiceDetail>();
}