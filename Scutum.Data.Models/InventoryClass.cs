using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InventoryClass
{
    public int InventoryClassId { get; set; }

    public string InventoryClassCode { get; set; }

    public string InventoryClassName { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();
}
