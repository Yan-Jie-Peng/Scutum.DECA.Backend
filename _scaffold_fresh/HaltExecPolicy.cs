using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class HaltExecPolicy
{
    public int HaltExecPolicyId { get; set; }

    public int AlarmPolicyId { get; set; }

    public int TagId { get; set; }

    public string TagValue { get; set; }

    public virtual AlarmPolicy AlarmPolicy { get; set; }

    public virtual Tag Tag { get; set; }
}
