using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备运行状态日统计
/// </summary>
public partial class DagEqStatusDailyDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 设备 ID
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public DateTime StatsDate { get; set; }

    /// <summary>
    /// 设备运行状态
    /// </summary>
    public int EqRunningStatus { get; set; }

    /// <summary>
    /// 持续时长
    /// </summary>
    public decimal ContinuousDuration { get; set; }
}
