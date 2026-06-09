using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqInspItem
{
    public int EqInspItemId { get; set; }

    public int EqInspSpecId { get; set; }

    public int EqInspItemSn { get; set; }

    public string EqInspItemName { get; set; }

    /// <summary>
    /// 值类型
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 值精度
    /// </summary>
    public int ValuePrecision { get; set; }

    /// <summary>
    /// 目标值
    /// </summary>
    public string NominalValue { get; set; }

    /// <summary>
    /// 下限LSL
    /// </summary>
    public string LslValue { get; set; }

    /// <summary>
    /// 上限USL
    /// </summary>
    public string UslValue { get; set; }

    public string InspMethodDesc { get; set; }

    /// <summary>
    /// 必须检查项默认为true
    /// </summary>
    public bool IsRequired { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EqInspDetail> EqInspDetail { get; set; } = new List<EqInspDetail>();

    public virtual EqInspSpec EqInspSpec { get; set; }
}
