namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// ERP->MES存货档案 ///
/// </summary>
public class ExInventory : AdapterRecordBase
{
    /// <summary>
        /// 编码
        /// </summary>
    public string InventoryCode { get; set; } = string.Empty;
    /// <summary>
        /// 名称
        /// </summary>
    public string InventoryName { get; set; } = string.Empty;
    /// <summary>
        /// 型号
        /// </summary>
    public string InventoryModelNo { get; set; } = string.Empty;
    /// <summary>
        /// 扩展编码
        /// </summary>
    public string InventoryExtCode { get; set; } = string.Empty;
    /// <summary>
        /// 厂家
        /// </summary>
    public string InventoryBrand { get; set; } = string.Empty;
    /// <summary>
        /// 产地
        /// </summary>
    public string InventoryOrigin { get; set; } = string.Empty;
    /// <summary>
        /// 生产单位
        /// </summary>
    public string MainUnit { get; set; } = string.Empty;
    /// <summary>
        /// 库存单位
        /// </summary>
    public string StockUnit { get; set; } = string.Empty;
    /// <summary>
        /// 换算率：默认1
        /// </summary>
    public decimal ExchRate { get; set; }
    /// <summary>
        /// 批次管理
        /// </summary>
    public bool HasBatch { get; set; }
    /// <summary>
        /// 序列号管理
        /// </summary>
    public bool HasSN { get; set; }
    /// <summary>
        /// GTIN
        /// </summary>
    public bool HasGtin { get; set; }
    /// <summary>
        /// 有效期管理
        /// </summary>
    public bool HasShelfLife { get; set; }
    /// <summary>
        /// 有效期天数
        /// </summary>
    public int ShelfLifeDays { get; set; }
    /// <summary>
        /// 自制件
        /// </summary>
    public bool IsSelf { get; set; }
    /// <summary>
        /// 采购件
        /// </summary>
    public bool IsPurchase { get; set; }
    /// <summary>
        /// 外协件
        /// </summary>
    public bool IsOutsourcing { get; set; }
    /// <summary>
        /// 销售件
        /// </summary>
    public bool IsSale { get; set; }
    /// <summary>
        /// 是否生效
        /// </summary>
    public bool IsEffective { get; set; }
    /// <summary>
        /// 生效日期：默认TimeZero
        /// </summary>
    public DateTime EffectiveDate { get; set; }
    public string Memo { get; set; } = string.Empty;
    public string InventoryClass { get; set; } = string.Empty;
}
