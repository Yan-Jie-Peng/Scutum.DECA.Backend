using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 报警记录
/// </summary>
public partial class ts_alarm
{
    public int alarmid { get; set; }

    public bool alarmon { get; set; }

    public DateTime timestamp { get; set; }
}
