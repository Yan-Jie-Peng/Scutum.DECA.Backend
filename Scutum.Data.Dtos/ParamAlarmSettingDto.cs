using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ParamAlarmSettingDto
{
    public int ParamAlarmSettingId { get; set; }

    public int AlarmSourceId { get; set; }

    public int AlarmSourceType { get; set; }

    public string AlarmSourceName { get; set; }

    public int AlarmId { get; set; }

    public int AlarmType { get; set; }

    public int CountDuration { get; set; }

    public string Memo { get; set; }

    public int ParamSource { get; set; }

    public int ParamSourceId { get; set; }

    public int ParamDigitalEntityId { get; set; }

    public string ParamSourceName { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public int CompareMethod { get; set; }

    public string Threshold { get; set; }

    public int TagId { get; set; }
}
