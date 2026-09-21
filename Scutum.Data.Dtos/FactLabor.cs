using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 劳动力事实表
/// </summary>
public partial class FactLaborDto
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
    /// 班组
    /// </summary>
    public int WorkGroupId { get; set; }

    public string WorkGroupName { get; set; }

    /// <summary>
    /// 计划人员数
    /// </summary>
    public int PlanHeadCount { get; set; }

    /// <summary>
    /// 实际人员数
    /// </summary>
    public int ActualHeadCount { get; set; }

    /// <summary>
    /// 计划工时
    /// </summary>
    public decimal PlanManHours { get; set; }

    /// <summary>
    /// 时机工时
    /// </summary>
    public decimal ActualManHours { get; set; }

    /// <summary>
    /// 加班工时
    /// </summary>
    public decimal OvertimeHours { get; set; }
}
