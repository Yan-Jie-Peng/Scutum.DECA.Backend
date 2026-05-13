using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityPropTmplDto
{
    public int DigitalEntityPropTmplId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public int PropId { get; set; }

    public bool IsKey { get; set; }

    public virtual DigitalEntityTypeDto DigitalEntityType { get; set; }

    public virtual PropDto Prop { get; set; }
}
