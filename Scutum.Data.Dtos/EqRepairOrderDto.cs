using System;

namespace Scutum.Data.Dtos;

public class EqRepairOrderDto
{
    public int EqRepairOrderId { get; set; }

    public string EqRepairOrderNO { get; set; }

    public int EqRepairReqId { get; set; }

    public string EqRepairReqNO { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int? AssignTo { get; set; }

    public string AssignToName { get; set; }

    public string RootCause { get; set; }

    public string Solution { get; set; }

    public int EqRepairOrderStatus { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }
}
