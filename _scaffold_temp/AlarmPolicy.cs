using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AlarmPolicy
{
    public int AlarmPolicyId { get; set; }

    public int AlarmId { get; set; }

    /// <summary>
    /// time limit exceeded;count limit exceeded;
    /// </summary>
    public int TriggerType { get; set; }

    public int TriggerThreshold { get; set; }

    public virtual Alarm Alarm { get; set; }

    public virtual ICollection<CrossRptPolicy> CrossRptPolicy { get; set; } = new List<CrossRptPolicy>();

    public virtual ICollection<HaltExecPolicy> HaltExecPolicy { get; set; } = new List<HaltExecPolicy>();
}
