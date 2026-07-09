using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 打印历史
/// </summary>
public partial class PrintHistoryDto
{
    public int Id { get; set; }

    /// <summary>
    /// 打印模板 ID
    /// </summary>
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 单据类型（OrderType 枚举值）
    /// </summary>
    public int OrderType { get; set; }

    /// <summary>
    /// 单据 ID
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// 页数
    /// </summary>
    public int PageCount { get; set; }

    /// <summary>
    /// 打印时间
    /// </summary>
    public DateTime PrintedAt { get; set; }

    /// <summary>
    /// 打印人 ID
    /// </summary>
    public int PrintedBy { get; set; }

    /// <summary>
    /// 打印模板名称
    /// </summary>
    public string PrintTemplateName { get; set; }

    /// <summary>
    /// 单据类型名称
    /// </summary>
    public string OrderTypeName { get; set; }

    /// <summary>
    /// 单据编号
    /// </summary>
    public string OrderNo { get; set; }

    /// <summary>
    /// 打印人姓名
    /// </summary>
    public string PrintedByName { get; set; }
}

/// <summary>
/// 创建打印历史（打印成功后由前端提交）
/// </summary>
public partial class CreatePrintHistoryDto
{
    /// <summary>
    /// 打印模板 ID
    /// </summary>
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 单据类型（OrderType 枚举值）
    /// </summary>
    public int OrderType { get; set; }

    /// <summary>
    /// 单据 ID
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// 页数
    /// </summary>
    public int PageCount { get; set; }
}
