using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityParamTypeDto
{
    public int DigitalEntityParamTypeId { get; set; }

    public string DigitalEntityParamTypeCode { get; set; }

    public string DigitalEntityParamTypeName { get; set; }

    public string DigitalEntityParamTypeIcon { get; set; }

    public virtual ICollection<DigitalEntityParamClassDto> DigitalEntityParamClass { get; set; } = new List<DigitalEntityParamClassDto>();

    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();
}
