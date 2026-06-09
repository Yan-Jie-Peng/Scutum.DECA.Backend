using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备维修申请
/// </summary>
public partial class EqRepairReq
{
    public int EqRepairReqId { get; set; }

    public int EqId { get; set; }

    public string EqRepairReqNO { get; set; }

    public int EqFailureId { get; set; }

    public string EqFailureDesc { get; set; }

    public int EqRepairReqStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public int? ApprovedBy { get; set; }

    public string Memo { get; set; }

    public virtual User ApprovedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual EqFailure EqFailure { get; set; }

    public virtual ICollection<EqRepairOrder> EqRepairOrder { get; set; } = new List<EqRepairOrder>();
}
