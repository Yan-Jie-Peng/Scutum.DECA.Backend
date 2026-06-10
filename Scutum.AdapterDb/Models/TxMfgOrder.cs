namespace Scutum.AdapterDb.Models;

public class TxMfgOrder : AdapterRecordBase
{
    public string MfgOrderType { get; set; } = string.Empty;
    public string AreaCode { get; set; } = string.Empty;
    public string ProdOrderNo { get; set; } = string.Empty;
    public string MfgOrderNo { get; set; } = string.Empty;
    public string MfgOrderStatus { get; set; } = string.Empty;
    public DateOnly MfgOrderDate { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public decimal Qty { get; set; }
    public DateTime ActlStartTime { get; set; }
    public DateTime ActlEndTime { get; set; }
    public string Memo { get; set; } = string.Empty;
}
