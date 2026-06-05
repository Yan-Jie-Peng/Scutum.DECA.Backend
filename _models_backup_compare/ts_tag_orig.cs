using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 原始数据
/// </summary>
public partial class ts_tag_orig
{
    public int tagid { get; set; }

    public string tagvalue { get; set; }

    public DateTime timestamp { get; set; }
}
