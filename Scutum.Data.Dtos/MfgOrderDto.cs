using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 制造订单
/// </summary>
public partial class MfgOrderDto
{
    /// <summary>
    /// 制造订单标识
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单类型标识
    /// </summary>
    public int MfgOrderTypeId { get; set; }

    /// <summary>
    /// 制造订单类型编码
    /// </summary>
    public string MfgOrderTypeCode { get; set; }

    /// <summary>
    /// 制造订单类型名称
    /// </summary>
    public string MfgOrderTypeName { get; set; }

    /// <summary>
    /// 工厂标识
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
    /// 区域标识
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
    /// 生产订单号
    /// </summary>
    public string ProdOrderNo { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// MES 内部制造订单状态：100=创建、200=下达、210=进行、300=完工、310=入库、400=关闭
    /// </summary>
    public int MfgOrderStatus { get; set; }

    /// <summary>
    /// ERP 订单状态：1=创建、2=发行、3=备料、4=发料、5=进行、6=完工、7=入库、8=关闭
    /// </summary>
    public int ErpStatus { get; set; }

    /// <summary>
    /// 制造订单日期
    /// </summary>
    public DateOnly MfgOrderDate { get; set; }

    /// <summary>
    /// 产品标识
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
    /// 产品计量单位名称
    /// </summary>
    public string ProductUnitName { get; set; }

    /// <summary>
    /// 工艺路线标识
    /// </summary>
    public int? RoutingId { get; set; }

    /// <summary>
    /// 工艺路线名称
    /// </summary>
    public string RoutingName { get; set; }

    /// <summary>
    /// 工艺路线设计号
    /// </summary>
    public string RoutingDesignNo { get; set; }

    /// <summary>
    /// 工艺路线版本
    /// </summary>
    public string RoutingVersion { get; set; }

    /// <summary>
    /// 物料清单标识
    /// </summary>
    public int? BomId { get; set; }

    /// <summary>
    /// 物料清单版本
    /// </summary>
    public string BomVersion { get; set; }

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
    /// 创建人标识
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
    /// 审核人标识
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
    /// 关闭人标识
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
    /// 未排工序任务列表（仅 UnscheduledQty &gt; 0）
    /// </summary>
    public List<WorkOrderUnscheduledDto> WorkOrderUnscheduledList { get; set; } = new List<WorkOrderUnscheduledDto>();
}
