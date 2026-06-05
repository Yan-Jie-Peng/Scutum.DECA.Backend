using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Metric量度
/// </summary>
public partial class Metric
{
    public int MetricId { get; set; }

    public string MetricName { get; set; }

    /// <summary>
    /// Nominal Data,Ordinal Data,Interval Data,Ratio Data
    /// </summary>
    public int StatsDataType { get; set; }

    public virtual ICollection<MetricDim> MetricDim { get; set; } = new List<MetricDim>();

    public virtual ICollection<MetricStatsData> MetricStatsData { get; set; } = new List<MetricStatsData>();
}
