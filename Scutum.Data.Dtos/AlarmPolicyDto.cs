using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class AlarmPolicyDto
{
    public int AlarmPolicyId { get; set; }

    public int AlarmId { get; set; }

    public int TriggerType { get; set; }

    public int TriggerThreshold { get; set; }

    public virtual ICollection<CrossRptPolicyDto> CrossRptPolicy { get; set; } = new List<CrossRptPolicyDto>();

    public virtual ICollection<HaltExecPolicyDto> HaltExecPolicy { get; set; } = new List<HaltExecPolicyDto>();
}
