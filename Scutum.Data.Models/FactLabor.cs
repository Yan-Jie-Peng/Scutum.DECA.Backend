using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 劳动力事实表
/// </summary>
public partial class FactLabor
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
    /// 班组
    /// </summary>
    public int WorkGroupId { get; set; }

    /// <summary>
    /// 员工
    /// </summary>
    public int LaborId { get; set; }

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
