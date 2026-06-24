namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// ERP->MES出货检验通知 ///
/// </summary>
public class RxOqcNotification : AdapterRecordBase
{
    /// <summary>
        /// 仓库编码
        /// </summary>
    public string StorageZoneCode { get; set; } = string.Empty;
    /// <summary>
        /// 销售单号
        /// </summary>
    public string SoNo { get; set; } = string.Empty;
    /// <summary>
        /// 客户编号（可为空）
        /// </summary>
    public string CustomerNo { get; set; } = string.Empty;
    /// <summary>
        /// 业务类型：发货
        /// </summary>
    public string OrderBizType { get; set; } = string.Empty;
    /// <summary>
        /// 发货单号
        /// </summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 单据状态
        /// </summary>
    public string OrderStatus { get; set; } = string.Empty;
    /// <summary>
        /// 发货日期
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
