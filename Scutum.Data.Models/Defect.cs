using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验缺陷
/// </summary>
public partial class Defect
{
    public int DefectId { get; set; }

    /// <summary>
    /// 缺陷编码
    /// </summary>
    public string DefectCode { get; set; }

    /// <summary>
    /// 缺陷名称
    /// </summary>
    public string DefectName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    public string DefectClass { get; set; }

    public virtual ICollection<ControlPlanDefect> ControlPlanDefect { get; set; } = new List<ControlPlanDefect>();

    public virtual ICollection<InspOrderDefectDetail> InspOrderDefectDetail { get; set; } = new List<InspOrderDefectDetail>();
}
