using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InventoryPropItem
{
    public int InventoryPropItemId { get; set; }

    public int InventoryId { get; set; }

    public int PropId { get; set; }

    public string PropValue { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual Prop Prop { get; set; }
}
