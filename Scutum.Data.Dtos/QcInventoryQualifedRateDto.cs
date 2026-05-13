using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;


public partial class QcInventoryQualifedRateDto
{
    public DateOnly StatisticDate { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public decimal Qty { get; set; }

    public decimal QualifiedQty { get; set; }

    public decimal UnqualifiedQty { get; set; }

    public decimal QualifiedRate { get; set; }
}
