using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 物料替代料，只参与物料需求运算和运行配方计算。
/// </summary>
public partial class BomItemSub
{
    public int BomItemSubId { get; set; }

    public int BomSubId { get; set; }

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

    public virtual BomSub BomSub { get; set; }

    public virtual Inventory Material { get; set; }
}
