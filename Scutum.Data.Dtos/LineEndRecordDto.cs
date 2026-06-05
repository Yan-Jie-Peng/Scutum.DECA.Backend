using System;

namespace Scutum.Data.Dtos;

public partial class LineEndRecordDto
{
    public int Id { get; set; }

    public int StartRecordId { get; set; }

    public int AreaId { get; set; }

    public int WorkShiftId { get; set; }

    public int LeaderUserId { get; set; }

    public DateTime EndAt { get; set; }

    public string ShiftSummary { get; set; }

    public string IssueNotes { get; set; }

    public string Memo { get; set; }

    public DateTime CreatedAt { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public string LeaderUserCode { get; set; }

    public string LeaderUserName { get; set; }

    public DateTime StartAt { get; set; }
}
