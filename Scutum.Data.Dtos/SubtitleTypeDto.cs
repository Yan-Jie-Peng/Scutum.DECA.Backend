using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 字幕类型
/// </summary>
public partial class SubtitleTypeDto
{
    /// <summary>
    /// 字幕类型 ID
    /// </summary>
    public int SubtitleTypeId { get; set; }

    /// <summary>
    /// 字幕类型名称
    /// </summary>
    public string SubtitleTypeName { get; set; }

    /// <summary>
    /// 滚动频率
    /// </summary>
    public int Frequency { get; set; }

    /// <summary>
    /// 前景色
    /// </summary>
    public string ForeColor { get; set; }

    /// <summary>
    /// 背景色
    /// </summary>
    public string BackColor { get; set; }

    /// <summary>
    /// 是否始终显示
    /// </summary>
    public bool IsShowAlways { get; set; }

    /// <summary>
    /// 字幕集合
    /// </summary>
    public virtual ICollection<SubtitleDto> Subtitle { get; set; } = new List<SubtitleDto>();
}
