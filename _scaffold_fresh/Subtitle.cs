using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 系统广播-滚动字幕
/// </summary>
public partial class Subtitle
{
    public int SubtitleId { get; set; }

    public int SubtitleTypeId { get; set; }

    /// <summary>
    /// 序号
    /// </summary>
    public int SubtitleSN { get; set; }

    /// <summary>
    /// 内容
    /// </summary>
    public string SubtitleContext { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    public virtual SubtitleType SubtitleType { get; set; }
}
