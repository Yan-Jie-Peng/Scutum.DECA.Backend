namespace Scutum.Erp.Models;

/// <summary>
/// 完工入库（CreateWOStockinDataRequest）请求内容：单头（sfu_file）+ 明细（sfv_file）。
/// 属性名与 ERP 报文 <c>&lt;Field name&gt;</c> 严格一致，值格式由调用方给出（日期 yyyy/MM/dd）。
/// </summary>
public sealed class CreateWoStockinRequest
{
    /// <summary>入库类型（示例 HWAA）。</summary>
    public string? InStockType { get; set; }

    /// <summary>入库日期（yyyy/MM/dd）。</summary>
    public string? InStockDate { get; set; }

    /// <summary>部门（示例 10000000）。</summary>
    public string? dept { get; set; }

    /// <summary>操作员工号。</summary>
    public string? EmpNO { get; set; }

    /// <summary>单头备注。</summary>
    public string? Remark { get; set; }

    /// <summary>入库明细行。</summary>
    public List<WoStockinDetail> Details { get; } = new List<WoStockinDetail>();
}
