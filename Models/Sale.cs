using System;
using System.Collections.Generic;

namespace RetailStore.Models;

public partial class Sale
{
    public int SaleId { get; set; }

    public int? UserId { get; set; }

    public DateTime? SaleDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? FinalAmount { get; set; }

    public string? PaymentMethod { get; set; }

    public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();

    public virtual User? User { get; set; }
}
