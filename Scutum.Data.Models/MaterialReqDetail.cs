using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialReqDetail
{
    public int MaterialReqDetailId { get; set; }

    public int MaterialReqId { get; set; }

    public int WorkOrderId { get; set; }

    public int MaterialId { get; set; }

    public string BatchNo { get; set; }

    public decimal Qty { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Material { get; set; }

    public virtual MaterialReq MaterialReq { get; set; }

    public virtual ICollection<MaterialReqToOsr> MaterialReqToOsr { get; set; } = new List<MaterialReqToOsr>();

    public virtual WorkOrder WorkOrder { get; set; }
}
