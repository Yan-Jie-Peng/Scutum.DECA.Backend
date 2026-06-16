namespace Scutum.AdapterDb.Models;

/// <summary>
/// MES 回传 OQC 检验结果（TxOqcResult，出站）。
/// 由已审核的 OQC <c>InspOrder</c> 驱动。
/// </summary>
public class TxOqcResult : AdapterRecordBase
{
    /// <summary>销售订单号</summary>
    public string SoNo { get; set; } = string.Empty;

    /// <summary>业务类型</summary>
    public string OrderBizType { get; set; } = string.Empty;

    /// <summary>检验单号</summary>
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>单据状态</summary>
    public string OrderStatus { get; set; } = string.Empty;

    /// <summary>单据日期</summary>
    public DateOnly OrderDate { get; set; }

    /// <summary>物料编码</summary>
    public string InventoryCode { get; set; } = string.Empty;

    /// <summary>检验数量</summary>
    public decimal Qty { get; set; }

    /// <summary>批次号</summary>
    public string BatchNo { get; set; } = string.Empty;

    /// <summary>不合格数量</summary>
    public decimal UnqualifiedQty { get; set; }

    /// <summary>是否合格</summary>
    public bool IsAcceptable { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
