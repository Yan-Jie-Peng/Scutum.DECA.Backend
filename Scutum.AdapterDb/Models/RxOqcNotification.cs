namespace Scutum.AdapterDb.Models;

/// <summary>
/// 第三方推送的 OQC 出货检验通知（RxOqcNotification，入站）。
/// MES 创建 <c>InspOrder</c>（OQC）。
/// </summary>
public class RxOqcNotification : AdapterRecordBase
{
    /// <summary>库区编码</summary>
    public string StorageZoneCode { get; set; } = string.Empty;

    /// <summary>销售订单号</summary>
    public string SoNo { get; set; } = string.Empty;

    /// <summary>客户编码</summary>
    public string CustomerNo { get; set; } = string.Empty;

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

    /// <summary>批次号</summary>
    public string BatchNo { get; set; } = string.Empty;

    /// <summary>检验数量</summary>
    public decimal Qty { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
