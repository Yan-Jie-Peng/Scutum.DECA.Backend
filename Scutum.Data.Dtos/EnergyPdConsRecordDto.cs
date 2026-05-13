using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyPdConsRecordDto
{
    public int EnergyPdConsRecordId { get; set; }

    public int PhysicalModelType { get; set; }

    public int PhysicalModelId { get; set; }

    public string PhysicalModelName { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public decimal ProdQty { get; set; }

    public int EnergyId { get; set; }

    public string EnergyName { get; set; }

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
