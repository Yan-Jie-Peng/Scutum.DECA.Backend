namespace Scutum.AdapterDb.Models;

/// <summary>
/// 第三方推送的物料收发单（RxMaterialInfo，入站）。
/// 当前实现将收料类数据写入主库 <c>MaterialRecive</c>。
/// </summary>
public class RxMaterialInfo : AdapterRecordBase
{
    /// <summary>库区编码</summary>
    public string StorageZoneCode { get; set; } = string.Empty;

    /// <summary>制造订单号</summary>
    public string MfgOrderNo { get; set; } = string.Empty;

    /// <summary>车间/区域编码</summary>
    public string AreaCode { get; set; } = string.Empty;

    /// <summary>业务类型</summary>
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
