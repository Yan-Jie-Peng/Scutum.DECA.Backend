using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 日/周/月
/// </summary>
public partial class Granularity
{
    public int GranularityId { get; set; }

    public int DimensionId { get; set; }

    public string GranularityName { get; set; }

    public virtual Dimension Dimension { get; set; }

    public virtual ICollection<IndicatorDim> IndicatorDim { get; set; } = new List<IndicatorDim>();

    public virtual ICollection<MetricDim> MetricDim { get; set; } = new List<MetricDim>();
}
