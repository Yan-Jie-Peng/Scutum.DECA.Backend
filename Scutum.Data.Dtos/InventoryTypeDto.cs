using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InventoryTypeDto
{
    public int InventoryTypeId { get; set; }

    public string InventoryTypeCode { get; set; }

    public string InventoryTypeName { get; set; }

    public string InventoryTypeIcon { get; set; }

    public string Memo { get; set; }
}
