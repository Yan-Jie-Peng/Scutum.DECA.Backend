using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 注塑机，CNC，模温机，EnergyMeter等
/// </summary>
public partial class DigitalEntityType
{
    public int DigitalEntityTypeId { get; set; }

    public string DigitalEntityTypeCode { get; set; }

    public string DigitalEntityTypeName { get; set; }

    public string DigitalEntityTypeIcon { get; set; }

    /// <summary>
    /// 0,Other;1,Equipment;2,Meter;3,Mold,
    /// </summary>
    public int DigitalEntityBizType { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<DigitalEntity> DigitalEntity { get; set; } = new List<DigitalEntity>();

    public virtual ICollection<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmpl>();

    public virtual ICollection<DigitalEntityPropTmpl> DigitalEntityPropTmpl { get; set; } = new List<DigitalEntityPropTmpl>();
}
