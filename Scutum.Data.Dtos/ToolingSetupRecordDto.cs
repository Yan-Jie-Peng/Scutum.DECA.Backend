using System;

namespace Scutum.Data.Dtos;

public partial class ToolingSetupRecordDto
{
    public int ToolingOpRecordId { get; set; }

    public int ToolingId { get; set; }

    public string ToolingCode { get; set; }

    public string ToolingName { get; set; }

    public int ToolingSetupType { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int OperatedBy { get; set; }

    public string OperatedByName { get; set; }

    public DateTime OperatedAt { get; set; }

    public string Memo { get; set; }
}
