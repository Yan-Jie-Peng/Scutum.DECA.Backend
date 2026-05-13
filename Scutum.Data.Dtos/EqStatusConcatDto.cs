using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 在零点进行截断
/// </summary>
public partial class EqStatusConcatDto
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
}
