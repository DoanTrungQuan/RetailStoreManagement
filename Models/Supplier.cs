using System;
using System.Collections.Generic;

namespace RetailStore.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<InventoryImport> InventoryImports { get; set; } = new List<InventoryImport>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
