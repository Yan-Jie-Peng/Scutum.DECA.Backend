namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// MES->ERP出货检验结果 ///
/// </summary>
public class TxOqcResult : AdapterRecordBase
{
    /// <summary>
        /// 销售单号
        /// </summary>
    public string SoNo { get; set; } = string.Empty;
    /// <summary>
        /// 业务类型：OQC
        /// </summary>
    public string OrderBizType { get; set; } = string.Empty;
    /// <summary>
        /// 检验单号
        /// </summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 单据状态
        /// </summary>
    public string OrderStatus { get; set; } = string.Empty;
    /// <summary>
        /// 单据日期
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
    /// <summary>
        /// 不合格数量
        /// </summary>
    public decimal UnqualifiedQty { get; set; }
    /// <summary>
        /// 是否允许发货
        /// </summary>
    public bool IsAcceptable { get; set; }
    public string Memo { get; set; } = string.Empty;
}
