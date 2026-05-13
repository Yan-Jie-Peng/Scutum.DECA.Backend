using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyConsRecordDto
{
    public int EnergyConsRecordId { get; set; }

    public int EnergyId { get; set; }

    public string EnergyName { get; set; }

    public int PhysicalModelType { get; set; }

    public int PhysicalModelId { get; set; }

    public string PhysicalModelName { get; set; }

    public DateTime StatsDate { get; set; }

    public int UnitId { get; set; }

    public string UnitName { get; set; }

    public decimal StatsValue { get; set; }

    public int DataCategory { get; set; }

    public string DataSource { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }
}
