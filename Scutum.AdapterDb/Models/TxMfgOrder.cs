namespace Scutum.AdapterDb.Models;

/// <summary>
/// MES 回传制造订单执行状态（TxMfgOrder，出站）。
/// </summary>
public class TxMfgOrder : AdapterRecordBase
{
    /// <summary>制造订单类型编码</summary>
    public string MfgOrderType { get; set; } = string.Empty;

    /// <summary>车间/区域编码</summary>
    public string AreaCode { get; set; } = string.Empty;

    /// <summary>生产订单号</summary>
    public string ProdOrderNo { get; set; } = string.Empty;

    /// <summary>制造订单号</summary>
    public string MfgOrderNo { get; set; } = string.Empty;

    /// <summary>订单状态</summary>
    public string MfgOrderStatus { get; set; } = string.Empty;

    /// <summary>订单日期</summary>
    public DateOnly MfgOrderDate { get; set; }

    /// <summary>产品物料编码</summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>数量</summary>
    public decimal Qty { get; set; }

    /// <summary>实际开工时间</summary>
    public DateTime ActlStartTime { get; set; }

    /// <summary>实际完工时间</summary>
    public DateTime ActlEndTime { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
