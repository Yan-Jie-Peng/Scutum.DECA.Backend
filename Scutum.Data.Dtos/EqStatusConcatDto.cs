using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 在零点进行截断
/// </summary>
public partial class EqStatusConcatDto
{
    /// <summary>
    /// 主键标识
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 设备标识
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public DateOnly StatsDate { get; set; }

    /// <summary>
    /// 设备运行状态
    /// </summary>
    public int EqRunningStatus { get; set; }

    /// <summary>
    /// 时段开始时间
    /// </summary>
    public DateTime PeriodBeginDt { get; set; }

    /// <summary>
    /// 时段结束时间
    /// </summary>
    public DateTime PeriodEndDt { get; set; }
}
