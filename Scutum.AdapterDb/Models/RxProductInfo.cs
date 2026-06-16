namespace Scutum.AdapterDb.Models;

/// <summary>
/// 第三方推送的成品退回通知（RxProductInfo，入站）。
/// 当前仅校验关联订单与物料存在后确认接收。
/// </summary>
public class RxProductInfo : AdapterRecordBase
{
    /// <summary>车间/区域编码</summary>
    public string AreaCode { get; set; } = string.Empty;

    /// <summary>库区编码</summary>
    public string StorageZoneCode { get; set; } = string.Empty;

    /// <summary>制造订单号</summary>
    public string MfgOrderNo { get; set; } = string.Empty;

    /// <summary>业务类型</summary>
    public string OrderBizType { get; set; } = string.Empty;

    /// <summary>单据号</summary>
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>单据状态</summary>
    public string OrderStatus { get; set; } = string.Empty;

    /// <summary>单据日期</summary>
    public DateOnly OrderDate { get; set; }

    /// <summary>产品物料编码</summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>数量</summary>
    public decimal Qty { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
