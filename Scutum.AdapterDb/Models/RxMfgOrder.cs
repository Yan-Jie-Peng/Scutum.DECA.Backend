namespace Scutum.AdapterDb.Models;

/// <summary>
/// 第三方下发的制造订单（RxMfgOrder，入站）。
/// </summary>
public class RxMfgOrder : AdapterRecordBase
{
    /// <summary>制造订单类型编码</summary>
    public string MfgOrderType { get; set; } = string.Empty;

    /// <summary>车间/区域编码</summary>
    public string AreaCode { get; set; } = string.Empty;

    /// <summary>生产订单号</summary>
    public string ProdOrderNo { get; set; } = string.Empty;

    /// <summary>制造订单号</summary>
    public string MfgOrderNo { get; set; } = string.Empty;

    /// <summary>订单状态（第三方码表，经映射写入 MES）</summary>
    public string MfgOrderStatus { get; set; } = string.Empty;

    /// <summary>订单日期</summary>
    public DateOnly MfgOrderDate { get; set; }

    /// <summary>产品物料编码</summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>计划数量</summary>
    public decimal Qty { get; set; }

    /// <summary>计划开工时间</summary>
    public DateTime PlanStartTime { get; set; }

    /// <summary>计划完工时间</summary>
    public DateTime PlanEndTime { get; set; }

    /// <summary>备注</summary>
    public string Memo { get; set; } = string.Empty;
}
