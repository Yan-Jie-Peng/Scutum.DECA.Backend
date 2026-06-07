using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 数字孪生体
/// 
/// </summary>
public partial class DigitalEntity
{
    public int DigitalEntityId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public bool IsEnable { get; set; }

    public virtual ICollection<DigitalEntityParamItem> DigitalEntityParamItem { get; set; } = new List<DigitalEntityParamItem>();

    public virtual ICollection<DigitalEntityPropItem> DigitalEntityPropItem { get; set; } = new List<DigitalEntityPropItem>();

    public virtual DigitalEntityType DigitalEntityType { get; set; }

    public virtual ICollection<Eq> Eq { get; set; } = new List<Eq>();

    public virtual ICollection<Meter> Meter { get; set; } = new List<Meter>();
}
