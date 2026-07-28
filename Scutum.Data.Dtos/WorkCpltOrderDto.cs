using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工单完工记录
/// </summary>
public partial class WorkCpltOrderDto
{
    /// <summary>
    /// 工单完工记录Id
    /// </summary>
    public int WorkCpltOrderId { get; set; }

    /// <summary>
    /// 订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 工单Id
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 工单号
    /// </summary>
    public string WorkOrderNo { get; set; }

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
    /// 完工日期
    /// </summary>
    public DateOnly WorkCpltOrderDate { get; set; }

    /// <summary>
    /// 完工数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 不良数量
    /// </summary>
    public decimal BadQty { get; set; }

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
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 操作人Id
    /// </summary>
    public int OpUserId { get; set; }

    /// <summary>
    /// 操作人姓名
    /// </summary>
    public string OpUserName { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OpDateTime { get; set; }
}
