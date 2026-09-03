namespace Scutum.Erp.Models;

/// <summary>
/// 完工入库（CreateWOStockinDataRequest）明细行（sfv_file Record）。
/// 属性名与 ERP 报文 <c>&lt;Field name&gt;</c> 严格一致，值格式由调用方给出（数量为数字字符串）。
/// </summary>
public sealed class WoStockinDetail
{
    /// <summary>行序号（从 1 递增）。</summary>
    public string? SEQ { get; set; }

    /// <summary>FQC 单号（与 FQC 接口联动，示例 HWBA-260830001）。</summary>
    public string? FQCNO { get; set; }

    /// <summary>制造订单号。</summary>
    public string? MfgOrderNo { get; set; }

    /// <summary>库区编码（示例 S1C）。</summary>
    public string? StorageZoneCode { get; set; }

    /// <summary>批次号。</summary>
    public string? BatchNo { get; set; }

    /// <summary>扩展字段（无则空串）。</summary>
    public string? sfv06 { get; set; }

    /// <summary>入库数量。</summary>
    public string? QTY { get; set; }

    /// <summary>产品编号（无则空串）。</summary>
    public string? ProductID { get; set; }

    /// <summary>明细备注。</summary>
    public string? Remark { get; set; }
}
