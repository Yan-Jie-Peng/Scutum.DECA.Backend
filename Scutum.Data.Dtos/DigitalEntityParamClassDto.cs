using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityParamClassDto
{
    public int DigitalEntityParamClassId { get; set; }

    public int DigitalEntityParamTypeId { get; set; }

    public string DigitalEntityParamClassCode { get; set; }

    public string DigitalEntityParamClassName { get; set; }

    public string DigitalEntityParamClassIcon { get; set; }

    public virtual ICollection<DigitalEntityParamAttrDto> DigitalEntityParamAttr { get; set; } = new List<DigitalEntityParamAttrDto>();

    public virtual ICollection<DigitalEntityParamGroupDto> DigitalEntityParamGroup { get; set; } = new List<DigitalEntityParamGroupDto>();

    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();

    public virtual DigitalEntityParamTypeDto DigitalEntityParamType { get; set; }
}
