using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备故障
/// </summary>
public partial class EqFailure
{
    public int EqFailureId { get; set; }

    public int EqClassId { get; set; }

    public string EqFailureCode { get; set; }

    public string EqFailureName { get; set; }

    /// <summary>
    /// 等级
    /// </summary>
    public int EqFailureSeverity { get; set; }

    public string Memo { get; set; }

    public virtual EqClass EqClass { get; set; }

    public virtual ICollection<EqRepairReq> EqRepairReq { get; set; } = new List<EqRepairReq>();
}
