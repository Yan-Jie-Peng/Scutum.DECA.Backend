using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备保养项目
/// </summary>
public partial class EqMaintItem
{
    public int EqMaintItemId { get; set; }

    public int EqMaintSpecId { get; set; }

    public int EqMaintItemSn { get; set; }

    public string EqMaintItemName { get; set; }

    /// <summary>
    /// 维护标准
    /// </summary>
    public string MaintStandard { get; set; }

    /// <summary>
    /// 预估时间
    /// </summary>
    public decimal EstHours { get; set; }

    /// <summary>
    /// 工具物料描述
    /// </summary>
    public string ToolMaterialDesc { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EqMaintOrderDetail> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetail>();

    public virtual EqMaintSpec EqMaintSpec { get; set; }
}
