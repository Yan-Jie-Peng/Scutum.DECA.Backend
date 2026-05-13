using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityDto
{
    public int DigitalEntityId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public string DigitalEntityTypeCode { get; set; }

    public string DigitalEntityTypeName { get; set; }

    public bool IsEnable { get; set; }

    public virtual ICollection<DigitalEntityParamItemDto> DigitalEntityParamItem { get; set; } = new List<DigitalEntityParamItemDto>();

    public virtual ICollection<DigitalEntityPropItemDto> DigitalEntityPropItem { get; set; } = new List<DigitalEntityPropItemDto>();
}
