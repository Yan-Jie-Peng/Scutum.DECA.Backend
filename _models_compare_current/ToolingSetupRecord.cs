using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Setup、Teardown记录
/// </summary>
public partial class ToolingSetupRecord
{
    public int ToolingOpRecordId { get; set; }

    public int ToolingId { get; set; }

    /// <summary>
    /// Setup、Teardown
    /// </summary>
    public int ToolingSetupType { get; set; }

    public int OpUserId { get; set; }

    public int EqId { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual User OpUser { get; set; }

    public virtual Tooling Tooling { get; set; }
}
