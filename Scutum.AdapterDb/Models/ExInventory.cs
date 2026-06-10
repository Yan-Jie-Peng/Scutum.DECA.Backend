namespace Scutum.AdapterDb.Models;

public class ExInventory : AdapterRecordBase
{
    public string InventoryCode { get; set; } = string.Empty;
    public string InventoryName { get; set; } = string.Empty;
    public string InventoryModelNo { get; set; } = string.Empty;
    public string InventoryExtCode { get; set; } = string.Empty;
    public string InventoryBrand { get; set; } = string.Empty;
    public string InventoryOrigin { get; set; } = string.Empty;
    public string MainUnit { get; set; } = string.Empty;
    public string StockUnit { get; set; } = string.Empty;
    public decimal ExchRate { get; set; }
    public bool HasBatch { get; set; }
    public bool HasSN { get; set; }
    public bool HasGtin { get; set; }
    public bool HasShelfLife { get; set; }
    public int ShelfLifeDays { get; set; }
    public bool IsSelf { get; set; }
    public bool IsPurchase { get; set; }
    public bool IsOutsourcing { get; set; }
    public bool IsSale { get; set; }
    public bool IsEffective { get; set; }
    public DateTime EffectiveDate { get; set; }
    public string Memo { get; set; } = string.Empty;
}
