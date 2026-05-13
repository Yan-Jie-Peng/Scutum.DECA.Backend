using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class NavItemDto
{
    public int NavItemId { get; set; }

    public string SystemClient { get; set; }

    public int SystemModuleId { get; set; }

    public int SystemEdition { get; set; }

    public int NavItemType { get; set; }

    public string NavItemName { get; set; }

    public int NavItemSN { get; set; }

    public string NavItemIcon { get; set; }

    public string NavItemAddress { get; set; }

    public string NavItemParams { get; set; }

    public bool IsVisible { get; set; }

    public int ParentId { get; set; }
}
