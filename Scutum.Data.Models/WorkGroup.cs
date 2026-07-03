using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkGroup
{
    public int WorkGroupId { get; set; }

    public string WorkGroupCode { get; set; }

    public string WorkGroupName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<LineShiftSchedule> LineShiftSchedule { get; set; } = new List<LineShiftSchedule>();
}
