using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class IndicatorAlarmSetting
{
    public int IndicatorAlarmSettingId { get; set; }

    public int AlarmSourceId { get; set; }

    public int IndicatorId { get; set; }

    public decimal DowntrendThreshold { get; set; }

    public decimal UptrendThreshold { get; set; }

    public virtual AlarmSource AlarmSource { get; set; }

    public virtual Indicator Indicator { get; set; }
}
