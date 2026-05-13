using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class QcInspDefectItemDto
{
    public int QcInspDefectItemId { get; set; }
    
    public int QcOrderDetailId { get; set; }

    public int InspDefectId { get; set; }

    public string InspDefectCode { get; set; }

    public string InspDefectName { get; set; }

    public decimal DefectQty { get; set; }
}
