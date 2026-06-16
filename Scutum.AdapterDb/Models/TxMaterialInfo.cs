namespace Scutum.AdapterDb.Models;

/// <summary>
/// MES 回传物料业务单（TxMaterialInfo，出站）。
/// 当前由主库 <c>MaterialReturn</c> 退料记录驱动。
/// </summary>
public class TxMaterialInfo : AdapterRecordBase
{
    /// <summary>库区编码</summary>
    public string StorageZoneCode { get; set; } = string.Empty;

    /// <summary>制造订单号</summary>
    public string MfgOrderNo { get; set; } = string.Empty;

    /// <summary>车间/区域编码</summary>
    public string AreaCode { get; set; } = string.Empty;

    /// <summary>业务类型（如 Return）</summary>
    public string OrderBizType { get; set; } = string.Empty;

    /// <summary>单据号</summary>
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>单据状态</summary>
    public string OrderStatus { get; set; } = string.Empty;

    /// <summary>单据日期</summary>
    public DateOnly OrderDate { get; set; }

    /// <summary>物料编码</summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>批次号</summary>
    public string BatchNo { get; set; } = string.Empty;

    /// <summary>数量</summary>
    public decimal Qty { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
