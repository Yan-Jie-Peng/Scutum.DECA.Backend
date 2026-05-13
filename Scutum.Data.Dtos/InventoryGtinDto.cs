using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InventoryGtinDto
{
    public int InventoryGtinId { get; set; }

    public int InventoryId { get; set; }

    public int GtinType { get; set; }

    public string GtinCode { get; set; }
}
