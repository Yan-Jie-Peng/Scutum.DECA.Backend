using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验项目缺陷
/// </summary>
public partial class InspItemDefect
{
    public int Id { get; set; }

    public int InspItemId { get; set; }

    public int InspDefectId { get; set; }

    public virtual InspDefect InspDefect { get; set; }

    public virtual InspItem InspItem { get; set; }
}
