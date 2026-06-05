using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Alarm
{
    public int AlarmId { get; set; }

    public int AlarmSourceId { get; set; }

    /// <summary>
    ///  OneTime;Continuous;
    /// </summary>
    public int AlarmType { get; set; }

    public virtual ICollection<AlarmIoHandler> AlarmIoHandler { get; set; } = new List<AlarmIoHandler>();

    public virtual ICollection<AlarmMsgHandler> AlarmMsgHandler { get; set; } = new List<AlarmMsgHandler>();

    public virtual ICollection<AlarmPolicy> AlarmPolicy { get; set; } = new List<AlarmPolicy>();

    public virtual AlarmSource AlarmSource { get; set; }
}
