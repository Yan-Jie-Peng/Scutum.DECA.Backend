using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备事实表
/// </summary>
public partial class FactEqDto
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

    public string WorkShiftName { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public int SiteId { get; set; }

    public string SiteName { get; set; }

    /// <summary>
    /// 车间
    /// </summary>
    public int AreaId { get; set; }

    public string AreaName { get; set; }

    /// <summary>
    /// 工作中心
    /// </summary>
    public int WorkCenterId { get; set; }

    public string WorkCenterName { get; set; }

    /// <summary>
    /// 工作单元
    /// </summary>
    public int WorkUnitId { get; set; }

    public string WorkUnitName { get; set; }

    /// <summary>
    /// 设备
    /// </summary>
    public int EqId { get; set; }

    public string EqName { get; set; }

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
    /// 班次内故障次数（EqRepairReq）
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// 班次内完成维修次数（EqRepairOrder.CompletedAt）
    /// </summary>
    public int RepairCount { get; set; }
}
