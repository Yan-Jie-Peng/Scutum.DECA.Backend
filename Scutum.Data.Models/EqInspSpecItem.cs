using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备点检规程项目
/// </summary>
public partial class EqInspSpecItem
{
    public int EqInspSpecItemId { get; set; }

    public int EqInspSpecId { get; set; }

    public int InspItemType { get; set; }

    public int InspItemSn { get; set; }

    public string InspItemName { get; set; }

    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string NominalValue { get; set; }

    public string LslValue { get; set; }

    public string UslValue { get; set; }

    public string InspMethodDesc { get; set; }

    public bool IsRequired { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EqInspOrderDetail> EqInspOrderDetail { get; set; } = new List<EqInspOrderDetail>();

    public virtual EqInspSpec EqInspSpec { get; set; }
}
