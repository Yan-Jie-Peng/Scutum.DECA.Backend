namespace Scutum.AdapterDb.Models;

public class RxIqcNotification : AdapterRecordBase
{
    public string StorageZoneCode { get; set; } = string.Empty;
    public string PoNo { get; set; } = string.Empty;
    public string SupplierCode { get; set; } = string.Empty;
    public string OrderBizType { get; set; } = string.Empty;
    public string OrderNo { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string InventoryCode { get; set; } = string.Empty;
    public string BatchNo { get; set; } = string.Empty;
    public decimal Qty { get; set; }
    public string Memo { get; set; } = string.Empty;
}
