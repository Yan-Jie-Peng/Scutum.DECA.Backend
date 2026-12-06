using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标定义
/// </summary>
public partial class Indicator
{
    public int IndicatorId { get; set; }

    /// <summary>
    /// 指标类别：LABOR/MACHINE/INVENTORY/ENERGY
    /// </summary>
    public int IndicatorType { get; set; }
    /// <summary>
    /// 指标编码
    /// </summary>
    public string IndicatorCode { get; set; }

    /// <summary>
    /// 指标名称
    /// </summary>
    public string IndicatorName { get; set; }

    /// <summary>
    /// 是否关键绩效指标
    /// </summary>
    public bool IsKpi { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<IndicatorArea> IndicatorArea { get; set; } = new List<IndicatorArea>();

    public virtual ICollection<IndicatorCube> IndicatorCube { get; set; } = new List<IndicatorCube>();

    public virtual ICollection<IndicatorDef> IndicatorDef { get; set; } = new List<IndicatorDef>();

    public virtual ICollection<IndicatorTimeGranularity> IndicatorTimeGranularity { get; set; } = new List<IndicatorTimeGranularity>();
}
