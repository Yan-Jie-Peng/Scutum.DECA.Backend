using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备实时数据30分钟聚合
/// </summary>
public partial class EqHhrAgg
{
    public int Id { get; set; }

    public int EqId { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public DateOnly StatsDate { get; set; }

    /// <summary>
    /// 统计时间（截止00:29:59）
    /// </summary>
    public DateTime StatsDateTime { get; set; }

    /// <summary>
    /// 产量
    /// </summary>
    public decimal OutputValue { get; set; }

    public decimal CycleTime { get; set; }

    public DateTime LastUpdateDateTime { get; set; }

    public virtual Eq Eq { get; set; }
}
