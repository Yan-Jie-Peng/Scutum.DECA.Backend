using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MfgOrderPropItemDto
{
    public int MfgOrderPropItemId { get; set; }

    public int MfgOrderId { get; set; }

    public int PropId { get; set; }

    public string PropName { get; set; }

    public string PropValue { get; set; }
}
