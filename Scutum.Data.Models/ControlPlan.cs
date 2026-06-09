using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ControlPlan
{
    public int ControlPlanId { get; set; }

    public int ProductId { get; set; }

    /// <summary>
    /// 样件阶段控制计划（Prototype Control Plan）试生产阶段控制计划（Pre-launch Control Plan）量产阶段控制计划（Production Control Plan）
    /// </summary>
    public int ControlPlanType { get; set; }

    /// <summary>
    /// 控制计划名称
    /// </summary>
    public string ControlPlanName { get; set; }

    /// <summary>
    /// 控制计划状态：设计Design-审核Review-发布Release-废止Obsolete
    /// </summary>
    public int ControlPlanStatus { get; set; }

    /// <summary>
    /// 控制计划版本
    /// </summary>
    public string ControlPlanVersion { get; set; }

    public DateTime DesignedAt { get; set; }

    public int DesignedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<ControlPlanItem> ControlPlanItem { get; set; } = new List<ControlPlanItem>();

    public virtual User DesignedByNavigation { get; set; }

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual User ReleasedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }
}
