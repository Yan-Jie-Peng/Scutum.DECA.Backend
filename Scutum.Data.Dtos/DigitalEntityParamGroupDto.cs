using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityParamGroupDto
{
    public int DigitalEntityParamGroupId { get; set; }

    public int DigitalEntityParamClassId { get; set; }

    public string DigitalEntityParamGroupCode { get; set; }

    public string DigitalEntityParamGroupName { get; set; }

    public string DigitalEntityParamGroupIcon { get; set; }

    public virtual DigitalEntityParamClassDto DigitalEntityParamClass { get; set; }

    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();
}
