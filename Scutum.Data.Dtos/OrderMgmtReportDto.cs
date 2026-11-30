using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 生产订单报表明细（达成率=已审核 WorkCpltOrder 产量/计划量；准时率=计划时间窗内 WorkCpltOrder 产量/计划量）
/// </summary>
public class MfgOrderRateReportDto
{
    /// <summary>
    /// 制造订单 ID
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 生产订单号
    /// </summary>
    public string ProdOrderNo { get; set; }

    /// <summary>
    /// 制造订单状态
    /// </summary>
    public int MfgOrderStatus { get; set; }

    /// <summary>
    /// ERP 订单状态：1=创建、2=发行、3=备料、4=发料、5=进行、6=完工、7=入库、8=关闭
    /// </summary>
    public int ErpStatus { get; set; }

    /// <summary>
    /// 产品 ID
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 生产中心名称（订单下有效工单中心，多个用逗号分隔）
    /// </summary>
    public string WorkCenterName { get; set; }

    /// <summary>
    /// 区域 ID
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 区域编码
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 区域名称
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>计划数量（MfgOrder.Qty）</summary>
    public decimal PlanQty { get; set; }

    /// <summary>实际完工量（已审核 WorkCpltOrder.Qty 合计）</summary>
    public decimal ActualQty { get; set; }

    /// <summary>达成率（0~100），ActualQty / PlanQty</summary>
    public decimal AttainmentRate { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartTime { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndTime { get; set; }

    /// <summary>计划时间窗内工序完工量（WorkCpltOrder.Qty 合计）</summary>
    public decimal OnTimeQty { get; set; }

    /// <summary>准时率（0~100），OnTimeQty / PlanQty</summary>
    public decimal OnTimeRate { get; set; }
}
