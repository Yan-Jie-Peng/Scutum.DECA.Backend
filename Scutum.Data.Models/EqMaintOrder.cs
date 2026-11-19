using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqMaintOrder
{
    public int EqMaintOrderId { get; set; }

    public string OrderNO { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqMaintOrderStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    /// <summary>
    /// 保养员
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

    public int EqId { get; set; }

    public int EqMaintSpecId { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual ICollection<EqMaintOrderDetail> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetail>();

    public virtual EqMaintSpec EqMaintSpec { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual User StartedByNavigation { get; set; }
}
