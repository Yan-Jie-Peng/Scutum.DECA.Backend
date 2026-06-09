using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqRepairOrder
{
    public int EqRepairOrderId { get; set; }

    public int EqRepairReqId { get; set; }

    public string EqRepairOrderNO { get; set; }

    public int EqRepairOrderStatus { get; set; }

    public int? AssignTo { get; set; }

    public string RootCause { get; set; }

    public string Solution { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public string Memo { get; set; }

    public virtual User AssignToNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual EqRepairReq EqRepairReq { get; set; }
}
