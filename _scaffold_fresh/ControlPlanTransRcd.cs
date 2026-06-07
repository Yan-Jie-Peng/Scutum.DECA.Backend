using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ControlPlanTransRcd
{
    public int Id { get; set; }

    /// <summary>
    /// 控制计划状态：设计Design-审核Review-发布Release-验证Validation-废止Obsolete
    /// </summary>
    public int ControlPlanStatus { get; set; }

    public int ControlPlanId { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual ControlPlan ControlPlan { get; set; }
}
