using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class BomComponent
{
    public int BomComponentId { get; set; }

    public int BomId { get; set; }

    public int MaterialId { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    /// <summary>
    /// None,Fixed,Ratio
    /// </summary>
    public int ToleranceCtl { get; set; }

    public decimal LowerLimit { get; set; }

    public decimal UpperLimit { get; set; }

    public decimal WastageRate { get; set; }

    public string Memo { get; set; }

    public virtual Bom Bom { get; set; }

    public virtual ICollection<BomItemSel> BomItemSel { get; set; } = new List<BomItemSel>();

    public virtual Inventory Material { get; set; }
}
