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
    /// 空闲时长
    /// </summary>
    public decimal StandbyHours { get; set; }

    /// <summary>
    /// 运行时长
    /// </summary>
    public decimal ProductiveHours { get; set; }

    /// <summary>
    /// 非计划停机时长（故障）
    /// </summary>
    public decimal UnscheduledDowntimeHours { get; set; }

    /// <summary>
    /// 工程/调试时长（EqStatus.Engineering）
    /// </summary>
    public decimal EngineeringHours { get; set; }

    /// <summary>
    /// 计划停机时长
    /// </summary>
    public decimal ScheduledDowntimeHours { get; set; }

    /// <summary>
    /// 其它停机时长
    /// </summary>
    public decimal NonScheduledTimeHours { get; set; }

    /// <summary>
    /// 统计总时长
    /// </summary>
    public decimal TotalHours { get; set; }

    /// <summary>
    /// 班次内故障次数（与 UnscheduledDowntime 状态段次数对齐）
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// 班次内完成维修次数（EqRepairOrder.CompletedAt）
    /// </summary>
    public int RepairCount { get; set; }
}
