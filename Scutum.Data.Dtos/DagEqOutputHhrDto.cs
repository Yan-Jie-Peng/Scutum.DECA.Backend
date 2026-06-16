using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备产出半小时统计
/// </summary>
public partial class DagEqOutputHhrDto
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
    /// 统计时段开始时间
    /// </summary>
    public DateTime StatsPeriodSt { get; set; }

    /// <summary>
    /// 统计时段结束时间
    /// </summary>
    public DateTime StatsPeriodEt { get; set; }

    /// <summary>
    /// 统计值
    /// </summary>
    public decimal StatsValue { get; set; }
}
