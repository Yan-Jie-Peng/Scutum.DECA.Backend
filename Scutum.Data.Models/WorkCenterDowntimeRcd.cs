using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkCenterDowntimeRcd
{
    public int Id { get; set; }

    public int WorkCenterId { get; set; }

    public DateTime BeginAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? EndAt { get; set; }

    public int? ClosedBy { get; set; }

    public bool IsScheduled { get; set; }

    public string DowntimeReason { get; set; }

    public string Memo { get; set; }

    public virtual User ClosedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
