using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备保养规程项目
/// </summary>
public partial class EqMaintSpecItem
{
    public int EqMaintSpecItemId { get; set; }

    public int EqMaintSpecId { get; set; }

    public int MaintItemSn { get; set; }

    public string MaintItemName { get; set; }

    public string MaintStandard { get; set; }

    public decimal EstHours { get; set; }

    public string ToolMaterialDesc { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EqMaintOrderDetail> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetail>();

    public virtual EqMaintSpec EqMaintSpec { get; set; }
}
