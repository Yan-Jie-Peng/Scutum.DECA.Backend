using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 生产工单
/// </summary>
public partial class WorkOrderDto
{
    /// <summary>
    /// 工单Id
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 部门编码
    /// </summary>
    public string DeptCode { get; set; }

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DeptName { get; set; }

    /// <summary>
    /// 制造订单Id
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 工单类型
    /// </summary>
    public int WorkOrderType { get; set; }

    /// <summary>
    /// 关联工单Id
    /// </summary>
    public int? LinkedWorkOrderId { get; set; }

    public int? RoutingId { get; set; }

    /// <summary>
    /// 工序Id
    /// </summary>
    public int? OperationId { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string OperationName { get; set; }

    /// <summary>
    /// 工序序号
    /// </summary>
    public int OperationSn { get; set; }

    /// <summary>
    /// 工厂Id
    /// </summary>
    public int SiteId { get; set; }

    /// <summary>
    /// 工厂编码
    /// </summary>
    public string SiteCode { get; set; }

    /// <summary>
    /// 工厂名称
    /// </summary>
    public string SiteName { get; set; }

    /// <summary>
    /// 区域Id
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

    /// <summary>
    /// 工作中心Id
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 工作中心编码
    /// </summary>
    public string WorkCenterCode { get; set; }

    /// <summary>
    /// 工作中心名称
    /// </summary>
    public string WorkCenterName { get; set; }

    /// <summary>
    /// 工单日期
    /// </summary>
    public DateOnly WorkOrderDate { get; set; }

    /// <summary>
    /// 工单号
    /// </summary>
    public string WorkOrderNo { get; set; }

    /// <summary>
    /// 工单状态
    /// </summary>
    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 产品Id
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
    /// 产品型号
    /// </summary>
    public string ProductModelNo { get; set; }

    /// <summary>
    /// 模穴数
    /// </summary>
    public decimal CavityQty { get; set; }

    /// <summary>
    /// 单位名称
    /// </summary>
    public string UnitName { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 完工合格总量
    /// </summary>
    public decimal CpltQty { get; set; }

    /// <summary>
    /// 完工待审核合格数量
    /// </summary>
    public decimal UnReviewedCpltQty { get; set; }

    /// <summary>
    /// 完工已审核合格数量
    /// </summary>
    public decimal ReviewedCpltQty { get; set; }

    /// <summary>
    /// 完工不合格总量
    /// </summary>
    public decimal CpltBadQty { get; set; }

    /// <summary>
    /// 完工待审核不合格数量
    /// </summary>
    public decimal UnReviewedCpltBadQty { get; set; }

    /// <summary>
    /// 完工审核不合格数量
    /// </summary>
    public decimal ReviewedCpltBadQty { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartAt { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 创建人Id
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// 创建人姓名
    /// </summary>
    public string CreatedByName { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 审核人Id
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 关闭人Id
    /// </summary>
    public int? ClosedBy { get; set; }

    /// <summary>
    /// 关闭人姓名
    /// </summary>
    public string ClosedByName { get; set; }

    /// <summary>
    /// 关闭时间
    /// </summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>
    /// 记录状态
    /// </summary>
    public int RcdStatus { get; set; }

    /// <summary>
    /// 记录时间戳
    /// </summary>
    public DateTime RcdTimestamp { get; set; }

    public InspOrderDto FirstArticleInspOrder { get; set; }

    public WorkOrderNonFaiDto WorkOrderNonFai { get; set; }
}
