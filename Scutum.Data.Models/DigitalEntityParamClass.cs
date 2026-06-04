using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 参数类别、报警类别
/// </summary>
public partial class DigitalEntityParamClass
{
    public int DigitalEntityParamClassId { get; set; }

    public int DigitalEntityParamTypeId { get; set; }

    public string DigitalEntityParamClassCode { get; set; }

    public string DigitalEntityParamClassName { get; set; }

    public string DigitalEntityParamClassIcon { get; set; }

    public virtual ICollection<DigitalEntityParamAttr> DigitalEntityParamAttr { get; set; } = new List<DigitalEntityParamAttr>();

    public virtual ICollection<DigitalEntityParamGroup> DigitalEntityParamGroup { get; set; } = new List<DigitalEntityParamGroup>();

    public virtual ICollection<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmpl>();

    public virtual DigitalEntityParamType DigitalEntityParamType { get; set; }
}
