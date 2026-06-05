using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AlarmSource
{
    public int AlarmSourceId { get; set; }

    /// <summary>
    /// Param\KPI\Andon
    /// </summary>
    public int AlarmSourceType { get; set; }

    public string AlarmSourceName { get; set; }

    /// <summary>
    /// 备注/说明
    /// </summary>
    public string Memo { get; set; }

    public virtual ICollection<Alarm> Alarm { get; set; } = new List<Alarm>();

    public virtual ICollection<AndonAlarmSetting> AndonAlarmSetting { get; set; } = new List<AndonAlarmSetting>();

    public virtual ICollection<IndicatorAlarmSetting> IndicatorAlarmSetting { get; set; } = new List<IndicatorAlarmSetting>();

    public virtual ICollection<ParamAlarmSetting> ParamAlarmSetting { get; set; } = new List<ParamAlarmSetting>();
}
