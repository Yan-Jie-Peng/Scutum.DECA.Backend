using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 生产订单报表明细（达成率=已审核 WorkCpltOrder 产量/计划量；准时率=计划时间窗内 WorkCpltOrder 产量/计划量）
/// </summary>
public class MfgOrderRateReportDto
{
    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public string ProdOrderNo { get; set; }

    public int MfgOrderStatus { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public int? AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    /// <summary>计划数量（MfgOrder.Qty）</summary>
    public decimal PlanQty { get; set; }

    /// <summary>实际完工量（已审核 WorkCpltOrder.Qty 合计）</summary>
    public decimal ActualQty { get; set; }

    /// <summary>达成率（0~100），ActualQty / PlanQty</summary>
    public decimal AttainmentRate { get; set; }

    public DateTime PlanStartTime { get; set; }

    public DateTime PlanEndTime { get; set; }

    /// <summary>计划时间窗内工序完工量（WorkCpltOrder.Qty 合计）</summary>
    public decimal OnTimeQty { get; set; }

    /// <summary>准时率（0~100），OnTimeQty / PlanQty</summary>
    public decimal OnTimeRate { get; set; }
}
