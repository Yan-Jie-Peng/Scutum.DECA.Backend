using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备基础表
/// 
/// 
/// 
/// </summary>
public partial class Eq
{
    public int EqId { get; set; }

    public int EqClassId { get; set; }

    public int DigitalEntityId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public string EqBrand { get; set; }

    public string EqSpec { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public virtual DigitalEntity DigitalEntity { get; set; }

    public virtual EqClass EqClass { get; set; }

    public virtual ICollection<EqGroupToEq> EqGroupToEq { get; set; } = new List<EqGroupToEq>();

    public virtual ICollection<EqHhrAgg> EqHhrAgg { get; set; } = new List<EqHhrAgg>();

    public virtual ICollection<EqInspOrder> EqInspOrder { get; set; } = new List<EqInspOrder>();

    public virtual ICollection<EqMaintOrder> EqMaintOrder { get; set; } = new List<EqMaintOrder>();

    public virtual ICollection<EqRepairOrder> EqRepairOrder { get; set; } = new List<EqRepairOrder>();

    public virtual ICollection<EqRepairReq> EqRepairReq { get; set; } = new List<EqRepairReq>();

    public virtual ICollection<EqStatusConcat> EqStatusConcat { get; set; } = new List<EqStatusConcat>();

    public virtual ICollection<EqUnitAsgmt> EqUnitAsgmt { get; set; } = new List<EqUnitAsgmt>();

    public virtual ICollection<ToolingSetupRecord> ToolingSetupRecord { get; set; } = new List<ToolingSetupRecord>();
}
