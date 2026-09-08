namespace Scutum.Erp.Models;

/// <summary>
/// 创建 FQC（CreateFQCDataRequest）请求内容。
/// 属性名与 ERP 报文 <c>&lt;Field name&gt;</c> 严格一致，值格式由调用方给出（日期 yyyy/MM/dd、时间 HH:mm、数量为数字字符串）。
/// </summary>
public sealed class CreateFqcDataRequest
{
    /// <summary>FQC 单号（前缀/单号，示例 HWBA）。</summary>
    public string? FQCNO { get; set; }

    /// <summary>制造订单号。</summary>
    public string? MfgOrderNo { get; set; }

    /// <summary>检验类型（示例 N）。</summary>
    public string? InspectType { get; set; }

    /// <summary>是否不良标记（N/Y）。</summary>
    public string? NG_Flag { get; set; }

    /// <summary>检验日期（yyyy/MM/dd）。</summary>
    public string? InspectDate { get; set; }

    /// <summary>检验时间（HH:mm）。</summary>
    public string? InspectTime { get; set; }

    /// <summary>送验量。</summary>
    public string? InspectSampleQTY { get; set; }

    /// <summary>合格量。</summary>
    public string? OKQTY { get; set; }

    /// <summary>检验结论（示例 1）。</summary>
    public string? InspectResult { get; set; }

    /// <summary>检验员工号。</summary>
    public string? InspectEmpNO { get; set; }

    /// <summary>其它原因（无则空串）。</summary>
    public string? OtherReason { get; set; }

    /// <summary>检验工时（示例 8）。</summary>
    public string? InspectHour { get; set; }

    /// <summary>确认人工号（无则空串）。</summary>
    public string? ConfirmEmpNO { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string CheckStatus { get; set; }
}
