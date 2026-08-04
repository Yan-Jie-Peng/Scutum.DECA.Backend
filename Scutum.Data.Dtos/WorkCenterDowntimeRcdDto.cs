using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkCenterDowntimeRcdDto
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public int AreaId { get; set; }
    public string AreaCode { get; set; }
    public string AreaName { get; set; }

    public int WorkCenterId { get; set; }
    public string WorkCenterCode { get; set; }
    public string WorkCenterName { get; set; }

    public DateTime BeginAt { get; set; }

    public int CreatedBy { get; set; }
    public string CreateUserName { get; set; }

    public DateTime? EndAt { get; set; }

    public int? ClosedBy { get; set; }
    public string CloseUserName { get; set; }

    public bool IsScheduled { get; set; }

    public string DowntimeReason { get; set; }

    public string Memo { get; set; }
}
