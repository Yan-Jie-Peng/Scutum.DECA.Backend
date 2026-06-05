using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InventoryGtin
{
    public int InventoryGtinId { get; set; }

    public int InventoryId { get; set; }

    /// <summary>
    /// EAN,UPC
    /// </summary>
    public int GtinType { get; set; }

    public string GtinCode { get; set; }

    public virtual Inventory Inventory { get; set; }
}
