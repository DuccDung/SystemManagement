using System;

namespace SystemManagement.Models;

public partial class MPurchaseInvoiceDetail
{
    public long PurchaseInvoiceDetailId { get; set; }

    public long PurchaseInvoiceId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual MPurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public virtual MProduct Product { get; set; } = null!;
}