using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InspOrderDefectDetail
{
    public int InspOrderDefectDetailId { get; set; }

    public int InspOrderId { get; set; }

    public int DefectId { get; set; }

    public decimal Quantity { get; set; }

    public virtual Defect Defect { get; set; }

    public virtual InspOrder InspOrder { get; set; }
}
