using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 成品完工单
/// </summary>
public partial class ProdCpltOrder
{
    public int ProdCpltOrderId { get; set; }

    public DateOnly OrderDate { get; set; }

    public string OrderNo { get; set; }

    public int OrderStatus { get; set; }

    public int MfgOrderId { get; set; }

    public int ProductId { get; set; }

    public int AreaId { get; set; }
    public string ErpStockInOrderNo { get; set; }

    /// <summary>
    /// 产品批次
    /// </summary>
    public string BatchNo { get; set; }

    /// <summary>
    /// 成品存储区
    /// </summary>
    public int? StorageZoneId { get; set; }

    /// <summary>
    /// 网格Id
    /// </summary>
    public int? StorageCellId { get; set; }

    public decimal Qty { get; set; }

    /// <summary>
    /// 创建者
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 审核人
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    public string Memo { get; set; }
    public bool IsDelete { get; set; }

    public virtual Area Area { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual StorageCell StorageCell { get; set; }

    public virtual StorageZone StorageZone { get; set; }
}
