using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SubtitleType
{
    public int SubtitleTypeId { get; set; }

    public string SubtitleTypeName { get; set; }

    /// <summary>
    /// 循环频率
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

    public bool IsShowAlways { get; set; }

    public virtual ICollection<Subtitle> Subtitle { get; set; } = new List<Subtitle>();
}
