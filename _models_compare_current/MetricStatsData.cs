using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 度量统计数据
/// </summary>
public partial class MetricStatsData
{
    public int Id { get; set; }

    public int MetricId { get; set; }

    public decimal DataValue { get; set; }

    public virtual Metric Metric { get; set; }
}
