using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqRepairOrder
{
    public int EqRepairOrderId { get; set; }

    public int EqRepairReqId { get; set; }

    public string EqRepairOrderNO { get; set; }

    public int EqRepairOrderStatus { get; set; }

    public int? AssignTo { get; set; }

    public string RootCause { get; set; }

    public string Solution { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    /// <summary>
    /// 审核人
    /// </summary>
    public int? ApprovedBy { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// 确认人
    /// </summary>
    public int? ClosedBy { get; set; }

    /// <summary>
    /// 维修结果：true 成功，false 失败；确认前为空
    /// </summary>
    public bool? RepairResult { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public string Memo { get; set; }

    public virtual User ApprovedByNavigation { get; set; }

    public virtual User AssignToNavigation { get; set; }

    public virtual User ClosedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual EqRepairReq EqRepairReq { get; set; }
}
