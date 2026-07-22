using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备事实表
/// </summary>
public partial class FactEq
{
    public int Id { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public int StatsDate { get; set; }

    /// <summary>
    /// 班次
    /// </summary>
    public int WorkShiftId { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public int SiteId { get; set; }

    /// <summary>
    /// 车间
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 工作中心
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 工作单元
    /// </summary>
    public int WorkUnitId { get; set; }

    /// <summary>
    /// 设备
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 运行时长
    /// </summary>
    public decimal RunHours { get; set; }

    /// <summary>
    /// 故障时长
    /// </summary>
    public decimal FailureHours { get; set; }

    /// <summary>
    /// 空闲时长
    /// </summary>
    public decimal IdleHours { get; set; }

    /// <summary>
    /// 安装换型时长
    /// </summary>
    public decimal SetupHours { get; set; }

    /// <summary>
    /// 计划停机时长
    /// </summary>
    public decimal PlanDowntimeHours { get; set; }

    /// <summary>
    /// 其它停机时长
    /// </summary>
    public decimal OtherDowntimeHours { get; set; }

    /// <summary>
    /// 统计总时长
    /// </summary>
    public decimal TotalHours { get; set; }
}
