using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验缺陷
/// </summary>
public partial class InspDefect
{
    public int InspDefectId { get; set; }

    /// <summary>
    /// 缺陷等级：1，Critical 致命缺陷（不允许），2，Major 主要缺陷（2.5），3，Minor次要缺陷（4.0）
    /// </summary>
    public int InspDefectSeverity { get; set; }

    /// <summary>
    /// 缺陷编码
    /// </summary>
    public string InspDefectCode { get; set; }

    /// <summary>
    /// 缺陷名称
    /// </summary>
    public string InspDefectName { get; set; }

    /// <summary>
    /// 建议处理方式
    /// </summary>
    public string SuggestedAction { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    public virtual ICollection<InspItemDefect> InspItemDefect { get; set; } = new List<InspItemDefect>();

    public virtual ICollection<InspOrderDefect> InspOrderDefect { get; set; } = new List<InspOrderDefect>();
}
