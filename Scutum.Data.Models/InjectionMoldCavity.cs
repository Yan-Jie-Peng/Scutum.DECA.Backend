using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InjectionMoldCavity
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int InjectionMoldId { get; set; }

    /// <summary>
    /// 穴数
    /// </summary>
    public decimal CavityQty { get; set; }

    /// <summary>
    /// 可用穴数
    /// </summary>
    public decimal UsefulCavityQty { get; set; }

    public virtual InjectionMold InjectionMold { get; set; }

    public virtual Inventory Inventory { get; set; }
}
