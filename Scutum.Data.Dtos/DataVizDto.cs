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
    /// 当前在制工单（有且仅有一个；无则为默认值）
    /// </summary>
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 关联制造订单（ERP工单）
    /// </summary>
    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public decimal Qty { get; set; }

    /// <summary>
    /// 报工数量（WorkCpltOrder.Qty 合计）
    /// </summary>
    public decimal CpltQty { get; set; }

    public DateTime PlanStartAt { get; set; }

    public DateTime PlanEndAt { get; set; }

    /// <summary>
    /// 主设备（IsHost，有且仅有一个；无则为默认值）
    /// </summary>
    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    /// <summary>
    /// 主机规格（Eq.EqSpec）
    /// </summary>
    public string EqSpec { get; set; }

    /// <summary>
    /// 主设备图片（Attachment.ServerPath）
    /// </summary>
    public string WorkCenterImage { get; set; }

    /// <summary>
    /// 主设备当前状态（Eq.EqStatus，由状态时间轴维护）
    /// </summary>
    public int EqStatus { get; set; }

    /// <summary>
    /// 主机当前报警（Alarming 参数实时值为真）
    /// </summary>
    public List<WorkCenterActiveAlarmDto> ActiveAlarms { get; set; } = new();

    /// <summary>
    /// 节拍时间（IndicatorCode = CycleTime）
    /// </summary>
    public decimal CycleTime { get; set; }

    /// <summary>
    /// 标准节拍时间
    /// </summary>
    public decimal StandardTime { get; set; }

    /// <summary>
    /// 可用率（IndicatorCode = AvailabilityRate）
    /// </summary>
    public decimal AvailabilityRate { get; set; }

    /// <summary>
    /// 性能率（IndicatorCode = PerformanceRate）
    /// </summary>
    public decimal PerformanceRate { get; set; }

    /// <summary>
    /// 设备综合效率（IndicatorCode = Oee）
    /// </summary>
    public decimal Oee { get; set; }

    /// <summary>
    /// 生产达成率（IndicatorCode = ProdAchvRate）
    /// </summary>
    public decimal ProdAchvRate { get; set; }

    /// <summary>
    /// 生产准时率（IndicatorCode = ProdOnTimeRate）
    /// </summary>
    public decimal ProdOnTimeRate { get; set; }

    /// <summary>
    /// 生产综合效率（IndicatorCode = Ope）
    /// </summary>
    public decimal Ope { get; set; }

    /// <summary>
    /// 每小时产出件数（IndicatorCode = Pph）
    /// </summary>
    public decimal Pph { get; set; }

    /// <summary>
    /// 首件合格率（IndicatorCode = Fapr）
    /// </summary>
    public decimal Fapr { get; set; }

    /// <summary>
    /// 过程合格率（IndicatorCode = Ppr）
    /// </summary>
    public decimal Ppr { get; set; }

    /// <summary>
    /// 平均故障间隔时间（IndicatorCode = Mtbf）
    /// </summary>
    public decimal Mtbf { get; set; }

    /// <summary>
    /// 平均修复时间（IndicatorCode = Mttr）
    /// </summary>
    public decimal Mttr { get; set; }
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

    public int DeptId { get; set; }

    public string DeptName { get; set; }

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

    /// <summary>
    /// 理论单位时产能 StdQty / StdHours
    /// </summary>
    public decimal StdUph { get; set; }

    /// <summary>
    /// 预计完成时间（进行中：优先按剩余量/Uph，否则按标准工时剩余比例）
    /// </summary>
    public DateTime? EstCompleteAt { get; set; }
}

/// <summary>
/// 主机台当前报警项（设备监控用）
/// </summary>
public class WorkCenterActiveAlarmDto
{
    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public string ParamClassCode { get; set; }

    public int TagId { get; set; }

    public string RealtimeValue { get; set; }
}
