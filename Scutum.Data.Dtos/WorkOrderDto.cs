using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkOrderDto
{
    public int WorkOrderId { get; set; }

    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int WorkOrderType { get; set; }

    public int? LinkedWorkOrderId { get; set; }

    public int? OperationId { get; set; }

    public string OperationName { get; set; }

    public int OperationSn { get; set; }

    public int SiteId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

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

    public int CavityQty { get; set; }

    public string UnitName { get; set; }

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

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }

    public int RcdStatus { get; set; }

    public DateTime RcdTimestamp { get; set; }
}
