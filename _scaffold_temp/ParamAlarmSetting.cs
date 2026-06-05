using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ParamAlarmSetting
{
    public int ParamAlarmSettingId { get; set; }

    public int AlarmSourceId { get; set; }

    /// <summary>
    /// 枚举型：None、Equipment、Meter
    /// </summary>
    public int ParamSource { get; set; }

    public int ParamSourceId { get; set; }

    public int ParamId { get; set; }

    public int CompareMethod { get; set; }

    public string Threshold { get; set; }

    public virtual AlarmSource AlarmSource { get; set; }

    public virtual Param Param { get; set; }
}
