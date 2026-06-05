using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 权限管理
/// </summary>
public partial class Acl
{
    public int AclId { get; set; }

    /// <summary>
    /// User,Role
    /// </summary>
    public string VisitorType { get; set; }

    public int VisitorId { get; set; }

    public int AccessRightId { get; set; }

    public virtual SystemRight AccessRight { get; set; }
}
