namespace Scutum.AdapterDb.Models;

public class RxProductInfo : AdapterRecordBase
{
    public string AreaCode { get; set; } = string.Empty;
    public string StorageZoneCode { get; set; } = string.Empty;
    public string MfgOrderNo { get; set; } = string.Empty;
    public string OrderBizType { get; set; } = string.Empty;
    public string OrderNo { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public decimal Qty { get; set; }
    public string Memo { get; set; } = string.Empty;
}
