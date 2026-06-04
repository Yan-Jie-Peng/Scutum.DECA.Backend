using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 参数分组
/// </summary>
public partial class DigitalEntityParamGroup
{
    public int DigitalEntityParamGroupId { get; set; }

    public int DigitalEntityParamClassId { get; set; }

    public string DigitalEntityParamGroupCode { get; set; }

    public string DigitalEntityParamGroupName { get; set; }

    public string DigitalEntityParamGroupIcon { get; set; }

    public virtual DigitalEntityParamClass DigitalEntityParamClass { get; set; }

    public virtual ICollection<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmpl>();
}
