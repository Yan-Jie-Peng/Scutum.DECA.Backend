namespace Scutum.AdapterDb.Models;

public class TxOqcResult : AdapterRecordBase
{
    public string SoNo { get; set; } = string.Empty;
    public string OrderBizType { get; set; } = string.Empty;
    public string OrderNo { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string InventoryCode { get; set; } = string.Empty;
    public decimal Qty { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public decimal UnqualifiedQty { get; set; }
    public bool IsAcceptable { get; set; }
    public string Memo { get; set; } = string.Empty;
}
