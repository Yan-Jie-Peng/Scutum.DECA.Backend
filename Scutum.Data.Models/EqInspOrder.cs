using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备点检单
/// </summary>
public partial class EqInspOrder
{
    public int EqInspOrderId { get; set; }

    public string OrderNo { get; set; }

    public int EqId { get; set; }

    public int EqInspSpecId { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqInspOrderStatus { get; set; }

    public int? ExecutorId { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public string Memo { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual ICollection<EqInspOrderDetail> EqInspOrderDetail { get; set; } = new List<EqInspOrderDetail>();

    public virtual EqInspSpec EqInspSpec { get; set; }

    public virtual User Executor { get; set; }
}
