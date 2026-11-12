using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 物料属性
/// </summary>
public partial class InventoryProp
{
    public int InventoryPropId { get; set; }

    public int InventoryId { get; set; }

    public int PropId { get; set; }

    public string PropValue { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual Prop Prop { get; set; }
}
