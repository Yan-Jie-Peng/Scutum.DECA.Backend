namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// MES->ERP来料检验结果 ///
/// </summary>
public class TxIqcResult : AdapterRecordBase
{
    /// <summary>
        /// 采购单号
        /// </summary>
    public string PoNo { get; set; } = string.Empty;
    /// <summary>
        /// 业务类型：IQC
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
        /// 检验日期
        /// </summary>
    public DateOnly OrderDate { get; set; }
    /// <summary>
        /// 物料号
        /// </summary>
    public string InventoryCode { get; set; } = string.Empty;
    /// <summary>
        /// 检验数量
        /// </summary>
    public decimal Qty { get; set; }
    /// <summary>
        /// 批次号
        /// </summary>
    public string BatchNo { get; set; } = string.Empty;
    /// <summary>
        /// 不合格数量
        /// </summary>
    public decimal UnqualifiedQty { get; set; }
    /// <summary>
        /// 是否接收
        /// </summary>
    public bool IsAcceptable { get; set; }
    public string Memo { get; set; } = string.Empty;
}
