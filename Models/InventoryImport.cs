using System;
using System.Collections.Generic;

namespace RetailStore.Models;

public partial class InventoryImport
{
    public int ImportId { get; set; }

    public int? ProductId { get; set; }

    public int SupplierId { get; set; }

    public int Quantity { get; set; }

    public DateTime? ImportDate { get; set; }

    public string? Note { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
}
