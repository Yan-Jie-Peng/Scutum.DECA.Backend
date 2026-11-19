using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备点检单
/// </summary>
public partial class EqInspOrder
{
    public int EqInspOrderId { get; set; }

    public int EqId { get; set; }

    public int EqInspSpecId { get; set; }

    public DateOnly PlanDate { get; set; }

    public string OrderNO { get; set; }

    public int EqInspOrderStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    /// <summary>
    /// 点检员
    /// </summary>
    public int? StartedBy { get; set; }

    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 审核员
    /// </summary>
    public int? ReviewedBy { get; set; }

    public string Memo { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual ICollection<EqInspDetail> EqInspDetail { get; set; } = new List<EqInspDetail>();

    public virtual EqInspSpec EqInspSpec { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual User StartedByNavigation { get; set; }
}
