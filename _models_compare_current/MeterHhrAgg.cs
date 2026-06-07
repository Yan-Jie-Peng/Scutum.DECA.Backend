using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 仪表实时数据30分钟聚合
/// </summary>
public partial class MeterHhrAgg
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public int EnergyId { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public DateOnly StatsDate { get; set; }

    /// <summary>
    /// 统计时间（截止00:29:59）
    /// </summary>
    public DateTime StatsDateTime { get; set; }

    public decimal EnergyConsValue { get; set; }

    public DateTime LastUpdateDateTime { get; set; }

    public virtual Energy Energy { get; set; }

    public virtual Meter Meter { get; set; }
}
