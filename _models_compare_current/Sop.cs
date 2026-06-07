using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 作业规程
/// </summary>
public partial class Sop
{
    public int SopId { get; set; }

    public int ProductId { get; set; }

    public string SopName { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-验证Validation-废止Obsolete
    /// </summary>
    public int SopStatus { get; set; }

    public string SopVersion { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual ICollection<WorkInstruction> WorkInstruction { get; set; } = new List<WorkInstruction>();
}
