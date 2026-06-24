namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// ERP->MES来料检验通知 ///
/// </summary>
public class RxIqcNotification : AdapterRecordBase
{
    /// <summary>
        /// 仓库编码（可为空）
        /// </summary>
    public string StorageZoneCode { get; set; } = string.Empty;
    /// <summary>
        /// 采购单号
        /// </summary>
    public string PoNo { get; set; } = string.Empty;
    /// <summary>
        /// 供应商编号（可为空）
        /// </summary>
    public string SupplierCode { get; set; } = string.Empty;
    /// <summary>
        /// 业务类型：到货
        /// </summary>
    public string OrderBizType { get; set; } = string.Empty;
    /// <summary>
        /// 到货单号
        /// </summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 单据状态
        /// </summary>
    public string OrderStatus { get; set; } = string.Empty;
    /// <summary>
        /// 到货日期
        /// </summary>
    public DateOnly OrderDate { get; set; }
    /// <summary>
        /// 物料号
        /// </summary>
    public string InventoryCode { get; set; } = string.Empty;
    /// <summary>
        /// 批次号
        /// </summary>
    public string BatchNo { get; set; } = string.Empty;
    /// <summary>
        /// 数量
        /// </summary>
    public decimal Qty { get; set; }
    public string Memo { get; set; } = string.Empty;
}
