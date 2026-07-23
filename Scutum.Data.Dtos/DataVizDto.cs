using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// Area 下工作中心可视化概要
/// </summary>
public class WorkCenterOverviewDto
{
    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int WorkCenterType { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    /// <summary>
    /// 当前正在执行的工单（有且仅有一个，无则为 null）
    /// </summary>
    public ActiveWorkOrderItemDto ActiveWorkOrder { get; set; }

    /// <summary>
    /// 主设备及当日运行时长（IsHost，有且仅有一个，无则为 null）
    /// </summary>
    public HostEqItemDto HostEq { get; set; }

    /// <summary>
    /// 工作中心 KPI（来自 IndicatorCube，IsKpi）
    /// </summary>
    public List<WorkCenterKpiItemDto> Kpis { get; set; } = new();
}

/// <summary>
/// 工作中心在制工单摘要
/// </summary>
public class ActiveWorkOrderItemDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public decimal Qty { get; set; }

    public DateTime PlanStartAt { get; set; }

    public DateTime PlanEndAt { get; set; }
}

/// <summary>
/// 工作中心主设备运行概要
/// </summary>
public class HostEqItemDto
{
    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    /// <summary>
    /// 统计日运行小时
    /// </summary>
    public decimal RunHours { get; set; }
}

/// <summary>
/// 工作中心 KPI 项
/// </summary>
public class WorkCenterKpiItemDto
{
    public int IndicatorId { get; set; }

    public string IndicatorCode { get; set; }

    public string IndicatorName { get; set; }

    public decimal IndicatorValue { get; set; }

    public decimal? TargetValue { get; set; }

    public decimal? WarringValue { get; set; }

    public decimal? CriticalValue { get; set; }
}

/// <summary>
/// Area 下工单可视化概要
/// </summary>
public class WorkOrderOverviewDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    public int WorkOrderType { get; set; }

    public DateOnly WorkOrderDate { get; set; }

    public int? OperationId { get; set; }

    public string OperationName { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public string UnitName { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Qty { get; set; }

    public DateTime PlanStartAt { get; set; }

    public DateTime PlanEndAt { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int MfgOrderStatus { get; set; }

    public decimal MfgOrderQty { get; set; }

    public DateTime MfgOrderPlanStartAt { get; set; }

    public DateTime MfgOrderPlanEndAt { get; set; }

    /// <summary>
    /// 理论工时（小时）
    /// </summary>
    public decimal StdHours { get; set; }

    /// <summary>
    /// 实际工时（小时）
    /// </summary>
    public decimal ActualHours { get; set; }

    /// <summary>
    /// 理论产量
    /// </summary>
    public decimal StdQty { get; set; }

    /// <summary>
    /// 实际产量（合格 + 不合格）
    /// </summary>
    public decimal OutputQty { get; set; }

    /// <summary>
    /// 合格量
    /// </summary>
    public decimal GoodQty { get; set; }

    /// <summary>
    /// 合格率 GoodQty / OutputQty
    /// </summary>
    public decimal QualityRate { get; set; }

    /// <summary>
    /// 单位时产能 OutputQty / ActualHours
    /// </summary>
    public decimal Uph { get; set; }
}
