namespace Scutum.AdapterDb.Models;

/// <summary>
/// 第三方推送的 IQC 来料检验通知（RxIqcNotification，入站）。
/// </summary>
public class RxIqcNotification : AdapterRecordBase
{
    /// <summary>库区编码（可为空字符串）</summary>
    public string StorageZoneCode { get; set; } = string.Empty;

    /// <summary>采购订单号</summary>
    public string PoNo { get; set; } = string.Empty;

    /// <summary>供应商编码</summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>业务类型</summary>
    public string OrderBizType { get; set; } = string.Empty;

    /// <summary>到货单号</summary>
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>单据状态</summary>
    public string OrderStatus { get; set; } = string.Empty;

    /// <summary>到货日期</summary>
    public DateOnly OrderDate { get; set; }

    /// <summary>物料编码</summary>
    public string InventoryCode { get; set; } = string.Empty;

    /// <summary>批次号</summary>
    public string BatchNo { get; set; } = string.Empty;

    /// <summary>数量</summary>
    public decimal Qty { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
