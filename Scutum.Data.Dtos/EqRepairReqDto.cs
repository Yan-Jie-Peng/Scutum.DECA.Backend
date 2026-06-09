using System;

namespace Scutum.Data.Dtos;

public class EqRepairReqDto
{
    public int EqRepairReqId { get; set; }

    public string ReqNo { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int? EqFailureId { get; set; }

    public string FailureCode { get; set; }

    public string FailureName { get; set; }

    public string FaultDesc { get; set; }

    public int Priority { get; set; }

    public int EqRepairReqStatus { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ApprovedBy { get; set; }

    public string ApprovedByName { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }
}
