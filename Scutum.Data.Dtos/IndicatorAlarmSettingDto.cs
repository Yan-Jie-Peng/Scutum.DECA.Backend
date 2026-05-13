using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class IndicatorAlarmSettingDto
{
    public int IndicatorAlarmSettingId { get; set; }

    public int AlarmSourceId { get; set; }

    public int IndicatorId { get; set; }

    public decimal UptrendThreshold { get; set; }

    public decimal DowntrendThreshold { get; set; }
}
