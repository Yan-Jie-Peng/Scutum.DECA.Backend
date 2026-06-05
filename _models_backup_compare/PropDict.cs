using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 字典取值
/// </summary>
public partial class PropDict
{
    public int PropDictId { get; set; }

    public int PropId { get; set; }

    public string PropKey { get; set; }

    public string PropValue { get; set; }

    public virtual Prop Prop { get; set; }
}
