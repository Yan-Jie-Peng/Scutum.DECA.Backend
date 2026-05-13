using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 保留：行业特点，可建立模板
/// </summary>
public partial class InventoryType
{
    public int InventoryTypeId { get; set; }

    public string InventoryTypeCode { get; set; }

    public string InventoryTypeName { get; set; }

    public string InventoryTypeIcon { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();

    public virtual ICollection<InventoryPropTmpl> InventoryPropTmpl { get; set; } = new List<InventoryPropTmpl>();
}
