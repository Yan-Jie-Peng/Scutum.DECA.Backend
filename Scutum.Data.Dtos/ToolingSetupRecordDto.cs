using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ToolingSetupRecordDto
{
    public int ToolingOpRecordId { get; set; }

    public int ToolingId { get; set; }

    public int ToolingSetupType { get; set; }

    public int OpUserId { get; set; }

    public int EqId { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }
}
