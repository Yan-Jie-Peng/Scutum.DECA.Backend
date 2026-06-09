using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备故障代码
/// </summary>
public partial class EqFailure
{
    public int EqFailureId { get; set; }

    public string FailureCode { get; set; }

    public string FailureName { get; set; }

    public int? EqClassId { get; set; }

    public int Severity { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public virtual EqClass EqClass { get; set; }

    public virtual ICollection<EqRepairReq> EqRepairReq { get; set; } = new List<EqRepairReq>();
}
