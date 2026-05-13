using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 生产计划DTO
/// </summary>
public partial class ProdPlanDto
{
    /// <summary>
    /// 生产计划Id，自增
    /// </summary>
    public int ProdPlanId { get; set; }

    /// <summary>
    /// 生成计划号
    /// </summary>
    public string ProdPlanNo { get; set; }

    /// <summary>
    /// 生产计划制定日期
    /// </summary>
    public DateOnly ProdPlanDate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    public int LastUpdatedBy { get; set; }

    public string LastUpdatedUserName { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdatedDateTime { get; set; }

    /// <summary>
    /// 生产计划输入的生产订单项
    /// </summary>
    public List<ProdPlanInputDto> ProdPlanInputItems { get; set; }

    /// <summary>
    /// 生产计划排产因子
    /// </summary>
    public List<ApsFactorItemDto> ApsFactorItems { get; set; }

    /// <summary>
    /// 生产计划输出工单项
    /// </summary>
    public List<ProdPlanOutputDto> ProdPlanOutputItems { get; set; }
}

/// <summary>
/// 生产计划输入项DTO
/// </summary>
public partial class ProdPlanInputDto
{
    /// <summary>
    /// 自增Id
    /// </summary>
    public int ProdPlanInputId { get; set; }

    /// <summary>
    /// 生产计划Id
    /// </summary>
    public int ProdPlanId { get; set; }

    /// <summary>
    /// 参与排产的生产订单优先级
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// 参与排产的生产订单Id
    /// </summary>
    public int MfgOrderId { get; set; }

    public int MfgOrderTypeId { get; set; }

    public string MfgOrderTypeCode { get; set; }

    public string MfgOrderTypeName { get; set; }

    public int SiteId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

    public string MfgOrderNo { get; set; }

    public int MfgOrderStatus { get; set; }

    public DateOnly MfgOrderDate { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public string ProductUnitName { get; set; }

    public int? RoutingId { get; set; }

    public string RoutingCode { get; set; }

    public string RoutingName { get; set; }

    public string RoutingDesignNo { get; set; }

    public decimal Qty { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Memo { get; set; }
}

/// <summary>
/// 排产因子DTO
/// </summary>
public partial class ApsFactorItemDto
{
    /// <summary>
    /// 自增Id
    /// </summary>
    public int ApsFactorItemId { get; set; }

    /// <summary>
    /// 生产计划Id
    /// </summary>
    public int ProductionPlanId { get; set; }

    /// <summary>
    /// 排产因子Id
    /// </summary>
    public int ApsFactor { get; set; }

    /// <summary>
    /// 排产因子优先级
    /// </summary>
    public int Priority { get; set; }
}

/// <summary>
/// 生产计划输出工单DTO
/// </summary>
public partial class ProdPlanOutputDto
{
    /// <summary>
    /// 自增Id
    /// </summary>
    public int ProdPlanOutputId { get; set; }

    /// <summary>
    /// 生产计划Id
    /// </summary>
    public int ProdPlanId { get; set; }

    public int MfgOrderId { get; set; }

    /// <summary>
    /// 生成的工单Id
    /// </summary>
    public int WorkOrderId { get; set; }

    public int WorkOrderTypeId { get; set; }

    public int? OperationId { get; set; }

    public string OperationName { get; set; }

    public int OperationSn { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public DateOnly WorkOrderDate { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public string UnitName { get; set; }

    public decimal Qty { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Memo { get; set; }
}

