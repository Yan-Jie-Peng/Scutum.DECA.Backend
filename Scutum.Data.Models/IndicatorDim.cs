using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标维度及粒度
/// </summary>
public partial class IndicatorDim
{
    public int IndicatorDimId { get; set; }

    public int IndicatorId { get; set; }

    public int DimensionId { get; set; }

    public int GranularityId { get; set; }

    public int CaliberId { get; set; }

    public virtual Caliber Caliber { get; set; }

    public virtual Dimension Dimension { get; set; }

    public virtual Granularity Granularity { get; set; }

    public virtual Indicator Indicator { get; set; }
}
