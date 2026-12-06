using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标启用的时间粒度
/// </summary>
public partial class IndicatorTimeGranularity
{
    public int Id { get; set; }

    public int IndicatorId { get; set; }

    /// <summary>
    /// 时间粒度：YEAR / MONTH / WEEK / DAY / WORKSHIFT
    /// </summary>
    public int TimeGranularity { get; set; }

    public virtual Indicator Indicator { get; set; }
}
