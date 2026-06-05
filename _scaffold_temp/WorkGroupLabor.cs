using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkGroupLabor
{
    public int Id { get; set; }

    public int WorkGroupId { get; set; }

    public int IsTeamLeader { get; set; }

    public int LaborId { get; set; }

    public virtual Employee Labor { get; set; }

    public virtual WorkGroup WorkGroup { get; set; }
}
