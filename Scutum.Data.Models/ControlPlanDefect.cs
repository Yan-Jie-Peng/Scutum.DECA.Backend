using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ControlPlanDefect
{
    public int Id { get; set; }

    public int DefectId { get; set; }

    public int ControlPlanItemId { get; set; }

    /// <summary>
    /// 缺陷等级：1，致命缺陷（不允许），2，主要缺陷（2.5），3，次要缺陷（4.0）
    /// </summary>
    public int DefectSeverity { get; set; }

    public virtual ControlPlanItem ControlPlanItem { get; set; }

    public virtual Defect Defect { get; set; }
}
