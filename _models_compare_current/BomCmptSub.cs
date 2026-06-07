using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 物料替代料，只参与物料需求运算和运行配方计算。
/// </summary>
public partial class BomCmptSub
{
    public int BomCmptSubId { get; set; }

    public int MaterialId { get; set; }

    public int BomComponentId { get; set; }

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

    public virtual BomComponent BomComponent { get; set; }

    public virtual Inventory Material { get; set; }
}
