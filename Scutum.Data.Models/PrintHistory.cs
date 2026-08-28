using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 打印历史
/// </summary>
public partial class PrintHistory
{
    public int Id { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 单据来源
    /// </summary>
    public int OrderType { get; set; }

    /// <summary>
    /// 单据Id
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// 页数
    /// </summary>
    public int PageCount { get; set; }

    /// <summary>
    /// 动态字段快照（JSON 对象字符串，最大 500 字符）
    /// </summary>
    public string DynamicFields { get; set; }

    /// <summary>
    /// 打印时间
    /// </summary>
    public DateTime PrintedAt { get; set; }

    /// <summary>
    /// 打印人
    /// </summary>
    public int PrintedBy { get; set; }

    public virtual PrintTemplate PrintTemplate { get; set; }

    public virtual User PrintedByNavigation { get; set; }
}
