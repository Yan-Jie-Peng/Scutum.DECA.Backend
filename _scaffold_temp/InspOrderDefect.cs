using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验项目缺陷
/// </summary>
public partial class InspOrderDefect
{
    public int InspOrderDefectId { get; set; }

    public int InspOrderItemId { get; set; }

    public int InspDefectId { get; set; }

    public decimal InspDefectQty { get; set; }

    public virtual InspDefect InspDefect { get; set; }

    public virtual InspOrderItem InspOrderItem { get; set; }
}
