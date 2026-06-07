using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class CrossRptPolicy
{
    public int CrossRptPolicyId { get; set; }

    public int AlarmPolicyId { get; set; }

    public int UserId { get; set; }

    public virtual AlarmPolicy AlarmPolicy { get; set; }

    public virtual User User { get; set; }
}
