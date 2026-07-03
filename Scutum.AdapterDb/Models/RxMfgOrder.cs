namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// ERP工单-&gt;MES制造订单 ///
/// </summary>
public class RxMfgOrder : AdapterRecordBase
{
    /// <summary>
        /// 订单类型
        /// </summary>
    public string MfgOrderType { get; set; } = string.Empty;
    /// <summary>
        /// 车间编码
        /// </summary>
    public string AreaCode { get; set; } = string.Empty;
    /// <summary>
        /// ERP订单号/客户订单号
        /// </summary>
    public string ProdOrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 订单号
        /// </summary>
    public string MfgOrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 订单状态
        /// </summary>
    public string MfgOrderStatus { get; set; } = string.Empty;
    /// <summary>
        /// 制单日期
        /// </summary>
    public DateOnly MfgOrderDate { get; set; }
    /// <summary>
        /// 料号
        /// </summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>
        /// 数量
        /// </summary>
    public decimal Qty { get; set; }
    /// <summary>
        /// 预计开始
        /// </summary>
    public DateTime PlanStartTime { get; set; }
    /// <summary>
        /// 预计结束
        /// </summary>
    public DateTime PlanEndTime { get; set; }
    public string Memo { get; set; } = string.Empty;
    /// <summary>
        /// 部门编码
        /// </summary>
    public string DeptCode { get; set; } = string.Empty;
}
