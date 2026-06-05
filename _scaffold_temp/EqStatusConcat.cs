using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备状态聚合，自然日在零点截断
/// </summary>
public partial class EqStatusConcat
{
    public int Id { get; set; }

    public int EqId { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public DateOnly StatsDate { get; set; }

    public int EqRunningStatus { get; set; }

    public DateTime PeriodBeginDt { get; set; }

    public DateTime PeriodEndDt { get; set; }

    public virtual Eq Eq { get; set; }
}
