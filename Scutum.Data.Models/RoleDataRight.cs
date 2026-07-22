using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 数据权限规则表
/// </summary>
public partial class RoleDataRight
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    /// <summary>
    /// Area车间,Self仅自己
    /// </summary>
    public int DataScopeType { get; set; }

    public int DataScopeId { get; set; }

    /// <summary>
    /// WorkOrder、IPQCOrder
    /// </summary>
    public int DataEntityType { get; set; }

    public virtual Role Role { get; set; }
}
