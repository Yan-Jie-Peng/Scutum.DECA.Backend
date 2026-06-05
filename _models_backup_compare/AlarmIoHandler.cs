using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AlarmIoHandler
{
    public int AlarmIoHandlerId { get; set; }

    public int AlarmId { get; set; }

    public int TagId { get; set; }

    public string TagValue { get; set; }

    public virtual Alarm Alarm { get; set; }

    public virtual Tag Tag { get; set; }
}
