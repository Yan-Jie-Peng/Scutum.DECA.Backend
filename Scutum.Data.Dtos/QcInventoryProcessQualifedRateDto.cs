using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class QcInventoryProcessQualifedRateDto
{
    public DateOnly StatisticDate { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public int ProcessStageId { get; set; }

    public string ProcessStageName { get; set; }

    public decimal Qty { get; set; }

    public decimal QualifiedQty { get; set; }

    public decimal UnqualifiedQty { get; set; }

    public decimal QualifiedRate { get; set; }
}
