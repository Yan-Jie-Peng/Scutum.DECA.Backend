using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InspOrderDefectDetailDto
{
    public int InspOrderDefectDetailId { get; set; }

    public int InspOrderId { get; set; }

    public int DefectId { get; set; }
    public string DefectCode { get; set; }
    public string DefectName { get; set; }
    public decimal Quantity { get; set; }
}
