using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标
/// </summary>
public partial class Indicator
{
    public int IndicatorId { get; set; }

    public int SystemModuleId { get; set; }

    public string IndicatorName { get; set; }

    /// <summary>
    /// Nominal Data,Ordinal Data,Interval Data,Ratio Data
    /// </summary>
    public int StatsDataType { get; set; }

    /// <summary>
    /// 计算表达式（针对Metric度量及Weight权重）
    /// </summary>
    public string CalcExpression { get; set; }

    /// <summary>
    /// 低阈值
    /// </summary>
    public decimal LowestThreshold { get; set; }

    /// <summary>
    /// 高阈值
    /// </summary>
    public decimal HighestThreshold { get; set; }

    public virtual ICollection<IndicatorAlarmSetting> IndicatorAlarmSetting { get; set; } = new List<IndicatorAlarmSetting>();

    public virtual ICollection<IndicatorDim> IndicatorDim { get; set; } = new List<IndicatorDim>();

    public virtual SystemModule SystemModule { get; set; }
}
