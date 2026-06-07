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

    public string Memo { get; set; }

    public virtual ICollection<ControlPlanItem> ControlPlanItem { get; set; } = new List<ControlPlanItem>();

    public virtual ICollection<ControlPlanTransRcd> ControlPlanTransRcd { get; set; } = new List<ControlPlanTransRcd>();

    public virtual Inventory Product { get; set; }
}
