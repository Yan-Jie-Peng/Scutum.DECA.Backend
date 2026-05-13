using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialReq
{
    public int MaterialReqId { get; set; }

    public int WorkCenterId { get; set; }

    public int MfgOrderId { get; set; }

    public virtual ICollection<MaterialReqDetail> MaterialReqDetail { get; set; } = new List<MaterialReqDetail>();

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
