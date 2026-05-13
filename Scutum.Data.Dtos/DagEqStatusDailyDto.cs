using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DagEqStatusDailyDto
{
    public int Id { get; set; }

    public int EqId { get; set; }

    public DateTime StatsDate { get; set; }

    public int EqRunningStatus { get; set; }

    public decimal ContinuousDuration { get; set; }
}
