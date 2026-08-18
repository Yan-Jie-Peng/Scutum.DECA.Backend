using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Setup、Teardown记录
/// </summary>
public partial class ToolingSetupRecord
{
    public int ToolingOpRecordId { get; set; }
    public int WorkOrderId { get; set; }
    public int ToolingId { get; set; }

    /// <summary>
    /// Setup、Teardown
    /// </summary>
    public int ToolingSetupType { get; set; }

    public int WorkUnitId { get; set; }

    public int BeginBy { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime BeginAt { get; set; }

    public int? EndBy { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime? EndAt { get; set; }

    public string Memo { get; set; }

    public virtual User BeginByNavigation { get; set; }

    public virtual User EndByNavigation { get; set; }

    public virtual Tooling Tooling { get; set; }

    public virtual WorkUnit WorkUnit { get; set; }
}
