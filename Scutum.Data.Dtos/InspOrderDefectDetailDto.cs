using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InspOrderDefectDetailDto
{
    public int InspOrderDefectDetailId { get; set; }

    public int InspOrderId { get; set; }
    public int InspType { get; set; }
    public int ControlPlanStage { get; set; }
    public DateOnly InspOrderDate { get; set; }
    public string CreateByName { get; set; }
    public DateTime? CreateAt { get; set; }

    public int InventoryId { get; set; }
    public string InventoryCode { get; set; }
    public string InventoryName { get; set; }

    public int AreaId { get; set; }
    public string AreaCode { get; set; }
    public string AreaName { get; set; }

    public int DefectId { get; set; }
    public string DefectCode { get; set; }
    public string DefectName { get; set; }
    public decimal Quantity { get; set; }
}
