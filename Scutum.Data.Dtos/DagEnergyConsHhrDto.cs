using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DagEnergyConsHhrDto
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public DateOnly StatsDate { get; set; }

    public DateTime StatsPeriodSt { get; set; }

    public DateTime StatsPeriodEt { get; set; }

    public decimal StatsValue { get; set; }
}
