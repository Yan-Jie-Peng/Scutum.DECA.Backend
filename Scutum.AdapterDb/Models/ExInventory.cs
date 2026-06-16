namespace Scutum.AdapterDb.Models;

/// <summary>
/// 第三方推送的存货主数据（ExInventory，入站）。
/// MES 同步至主库 <c>Inventory</c>。
/// </summary>
public class ExInventory : AdapterRecordBase
{
    /// <summary>物料编码</summary>
    public string InventoryCode { get; set; } = string.Empty;

    /// <summary>物料名称</summary>
    public string InventoryName { get; set; } = string.Empty;

    /// <summary>规格型号</summary>
    public string InventoryModelNo { get; set; } = string.Empty;

    /// <summary>外部编码</summary>
    public string InventoryExtCode { get; set; } = string.Empty;

    /// <summary>品牌</summary>
    public string InventoryBrand { get; set; } = string.Empty;

    /// <summary>产地</summary>
    public string InventoryOrigin { get; set; } = string.Empty;

    /// <summary>主计量单位编码</summary>
    public string MainUnit { get; set; } = string.Empty;

    /// <summary>库存单位编码</summary>
    public string StockUnit { get; set; } = string.Empty;

    /// <summary>换算率（当前同步未写入主库）</summary>
    public decimal ExchRate { get; set; }

    /// <summary>是否批次管理</summary>
    public bool HasBatch { get; set; }

    /// <summary>是否序列号管理</summary>
    public bool HasSN { get; set; }

    /// <summary>是否 GTIN 管理</summary>
    public bool HasGtin { get; set; }

    /// <summary>是否保质期管理</summary>
    public bool HasShelfLife { get; set; }

    /// <summary>保质期天数</summary>
    public int ShelfLifeDays { get; set; }

    /// <summary>是否自制</summary>
    public bool IsSelf { get; set; }

    /// <summary>是否采购</summary>
    public bool IsPurchase { get; set; }

    /// <summary>是否委外</summary>
    public bool IsOutsourcing { get; set; }

    /// <summary>是否销售</summary>
    public bool IsSale { get; set; }

    /// <summary>是否生效</summary>
    public bool IsEffective { get; set; }

    /// <summary>生效日期</summary>
    public DateTime EffectiveDate { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
