using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设定、运行、报警等
/// </summary>
public partial class DigitalEntityParamType
{
    public int DigitalEntityParamTypeId { get; set; }

    public string DigitalEntityParamTypeCode { get; set; }

    public string DigitalEntityParamTypeName { get; set; }

    public string DigitalEntityParamTypeIcon { get; set; }

    public virtual ICollection<DigitalEntityParamClass> DigitalEntityParamClass { get; set; } = new List<DigitalEntityParamClass>();

    public virtual ICollection<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmpl>();
}
