namespace Scutum.AdapterDb.Models;

public class RxMaterialInfo : AdapterRecordBase
{
    public string StorageZoneCode { get; set; } = string.Empty;
    public string MfgOrderNo { get; set; } = string.Empty;
    public string AreaCode { get; set; } = string.Empty;
    public string OrderBizType { get; set; } = string.Empty;
    public string OrderNo { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string MaterialCode { get; set; } = string.Empty;
    public string BatchNo { get; set; } = string.Empty;
    public decimal Qty { get; set; }
    public string Memo { get; set; } = string.Empty;
}
