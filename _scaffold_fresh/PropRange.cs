using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 范围取值
/// </summary>
public partial class PropRange
{
    public int PropRangeId { get; set; }

    public int PropId { get; set; }

    public string PropKey { get; set; }

    public string PropStdValue { get; set; }

    public string PropMinValue { get; set; }

    public string PropMaxValue { get; set; }

    public virtual Prop Prop { get; set; }
}
