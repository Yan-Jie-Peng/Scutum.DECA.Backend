using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 成品完工单 DTO
/// </summary>
public class ProdCpltOrderDto
{
    /// <summary>
    /// 成品完工单 ID
    /// </summary>
    public int ProdCpltOrderId { get; set; }

    /// <summary>
    /// 制造订单 ID
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    public string ErpStockInOrderNo { get; set; }
    public string ErpInspOrderNo { get; set; }

    /// <summary>
    /// 产品批次
    /// </summary>
    public string BatchNo { get; set; }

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

    public string ProductModelNo { get; set; }

    public string DeptCode { get; set; }
    public string DeptName { get; set; }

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

    /// <summary>
    /// 存储区域 ID
    /// </summary>
    public int? StorageZoneId { get; set; }

    public int? StorageCellId { get; set; }

    /// <summary>
    /// 存储区域编码
    /// </summary>
    public string StorageZoneCode { get; set; }

    /// <summary>
    /// 存储区域名称
    /// </summary>
    public string StorageZoneName { get; set; }
    public string StorageCellName { get; set; }

    /// <summary>
    /// 完工日期
    /// </summary>
    public DateOnly OrderDate { get; set; }
    public string OrderNo { get; set; }
    public int OrderStatus { get; set; }
    /// <summary>
    /// 完工数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 创建人 ID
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
    /// 审核人 ID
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

    public int FqcOrderId { get; set; }
    /// <summary>
    /// FQC质检单状态
    /// </summary>
    public int FqcOrderStatus { get; set; }
    /// <summary>
    /// FQC质检单结果
    /// </summary>
    public int FqcOrderResult { get; set; }

    public decimal FqcUnQualifiedQty { get; set; }

    public bool IsDelete { get; set; }
}
