namespace Scutum.AdapterDb.Models;

/// <summary>
/// /// ERP->MES物料信息，备料 ///
/// </summary>
public class RxMaterialInfo : AdapterRecordBase
{
    /// <summary>
        /// 仓库编码
        /// </summary>
    public string StorageZoneCode { get; set; } = string.Empty;
    /// <summary>
        /// 订单号
        /// </summary>
    public string MfgOrderNo { get; set; } = string.Empty;
    /// <summary>
        /// 车间
        /// </summary>
    public string AreaCode { get; set; } = string.Empty;
    /// <summary>
        /// 业务类型：备料；发料；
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
        /// 原料料号
        /// </summary>
    public string MaterialCode { get; set; } = string.Empty;
    /// <summary>
        /// 批次号
        /// </summary>
    public string BatchNo { get; set; } = string.Empty;
    /// <summary>
        /// 数量
        /// </summary>
    public decimal Qty { get; set; }
    public string Memo { get; set; } = string.Empty;
    public string RequestNo { get; set; } = string.Empty;
}
