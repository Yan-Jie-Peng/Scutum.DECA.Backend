using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 字幕/滚动文字
/// </summary>
public partial class SubtitleDto
{
    /// <summary>
    /// 字幕 ID
    /// </summary>
    public int SubtitleId { get; set; }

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
    /// 字幕序号
    /// </summary>
    public int SubtitleSN { get; set; }

    /// <summary>
    /// 字幕内容
    /// </summary>
    public string SubtitleContext { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }
}
