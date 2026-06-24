namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// MES->ERP产成品信息：入库 ///
/// </summary>
public class TxProductInfo : AdapterRecordBase
{
    /// <summary>
        /// 车间编码/部门编码
        /// </summary>
    public string AreaCode { get; set; } = string.Empty;
    /// <summary>
        /// 仓库编码
        /// </summary>
    public string StorageZoneCode { get; set; } = string.Empty;
    /// <summary>
        /// 订单号
        /// </summary>
    public string MfgOrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 业务类型：入库
        /// </summary>
    public string OrderBizType { get; set; } = string.Empty;
    /// <summary>
        /// 单据号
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
        /// 成品料号
        /// </summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>
        /// 数量
        /// </summary>
    public decimal Qty { get; set; }
    public string Memo { get; set; } = string.Empty;
}
