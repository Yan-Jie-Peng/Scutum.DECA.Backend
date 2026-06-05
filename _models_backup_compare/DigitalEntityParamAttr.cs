using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 参数性质：温度、压力、级别
/// </summary>
public partial class DigitalEntityParamAttr
{
    public int DigitalEntityParamAttrId { get; set; }

    public int DigitalEntityParamClassId { get; set; }

    public string DigitalEntityParamAttrCode { get; set; }

    public string DigitalEntityParamAttrName { get; set; }

    public string DigitalEntityParamAttrIcon { get; set; }

    public virtual DigitalEntityParamClass DigitalEntityParamClass { get; set; }

    public virtual ICollection<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmpl>();
}
