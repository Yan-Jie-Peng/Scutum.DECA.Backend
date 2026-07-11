using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 导航，包括App的功能，Web的菜单
/// </summary>
public partial class NavItem
{
    public int NavItemId { get; set; }

    /// <summary>
    /// Web,App,Hmi,TV
    /// </summary>
    public string SystemClient { get; set; }

    public int SystemModuleId { get; set; }

    public int? SystemFunctionId { get; set; }

    /// <summary>
    /// ESS\STD\PRO
    /// </summary>
    public int SystemEdition { get; set; }

    /// <summary>
    /// Folder,Function
    /// </summary>
    public int NavItemType { get; set; }

    public string NavItemName { get; set; }

    public int NavItemSN { get; set; }

    public string NavItemIcon { get; set; }

    public string NavItemAddress { get; set; }

    public string NavItemParams { get; set; }

    public bool IsVisible { get; set; }

    public int ParentId { get; set; }

    public virtual SystemFunction SystemFunction { get; set; }

    public virtual SystemModule SystemModule { get; set; }
}
