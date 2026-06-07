using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InspOrderItem
{
    public int InspOrderItemId { get; set; }

    public int InspOrderId { get; set; }

    public int InspItemId { get; set; }

    public string InspItemValue { get; set; }

    /// <summary>
    /// 0，未检，1，合格，-1不合格，默认0
    /// </summary>
    public int InspResult { get; set; }

    public virtual InspItem InspItem { get; set; }

    public virtual InspOrder InspOrder { get; set; }

    public virtual ICollection<InspOrderDefect> InspOrderDefect { get; set; } = new List<InspOrderDefect>();
}
