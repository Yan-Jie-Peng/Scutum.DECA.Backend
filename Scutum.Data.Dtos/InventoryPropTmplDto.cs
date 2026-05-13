using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InventoryPropTmplDto
{
    public int InventoryPropTmplId { get; set; }

    public int InventoryTypeId { get; set; }

    public int PropId { get; set; }

    public bool IsKey { get; set; }
}
