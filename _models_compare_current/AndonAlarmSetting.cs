using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AndonAlarmSetting
{
    public int AndonAlarmSettingId { get; set; }

    public int AlarmSourceId { get; set; }

    public int ParamSource { get; set; }

    public int ParamSourceId { get; set; }

    public int ParamId { get; set; }

    public int CompareMethod { get; set; }

    public string Threshold { get; set; }

    public int AndonTypeId { get; set; }

    public virtual AlarmSource AlarmSource { get; set; }

    public virtual AndonType AndonType { get; set; }

    public virtual Param Param { get; set; }
}
