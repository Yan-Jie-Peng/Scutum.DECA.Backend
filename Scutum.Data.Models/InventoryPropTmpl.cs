using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InventoryPropTmpl
{
    public int InventoryPropTmplId { get; set; }

    public int InventoryTypeId { get; set; }

    public int PropId { get; set; }

    public bool IsKey { get; set; }

    public virtual InventoryType InventoryType { get; set; }

    public virtual Prop Prop { get; set; }
}
