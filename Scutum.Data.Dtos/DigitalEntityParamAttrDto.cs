using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityParamAttrDto
{
    public int DigitalEntityParamAttrId { get; set; }

    public int DigitalEntityParamClassId { get; set; }

    public string DigitalEntityParamAttrCode { get; set; }

    public string DigitalEntityParamAttrName { get; set; }

    public string DigitalEntityParamAttrIcon { get; set; }

    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();
}
