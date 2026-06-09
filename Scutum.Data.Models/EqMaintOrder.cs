using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备保养单
/// </summary>
public partial class EqMaintOrder
{
    public int EqMaintOrderId { get; set; }

    public string OrderNo { get; set; }

    public int EqId { get; set; }

    public int EqMaintSpecId { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqMaintOrderStatus { get; set; }

    public int? ExecutorId { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public string Memo { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual ICollection<EqMaintOrderDetail> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetail>();

    public virtual EqMaintSpec EqMaintSpec { get; set; }

    public virtual User Executor { get; set; }
}
