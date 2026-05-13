using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InventoryPropItemDto
{
    public int InventoryPropItemId { get; set; }

    public int InventoryId { get; set; }

    public int PropId { get; set; }

    public string PropValue { get; set; }
}
