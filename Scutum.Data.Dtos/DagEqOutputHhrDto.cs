using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DagEqOutputHhrDto
{
    public int Id { get; set; }

    public int EqId { get; set; }

    public DateTime StatsDate { get; set; }

    public DateTime StatsPeriodSt { get; set; }

    public DateTime StatsPeriodEt { get; set; }

    public decimal StatsValue { get; set; }
}
