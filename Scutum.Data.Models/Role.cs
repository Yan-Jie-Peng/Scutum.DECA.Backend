using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 角色管理
/// </summary>
public partial class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<RoleDataRight> RoleDataRight { get; set; } = new List<RoleDataRight>();

    public virtual ICollection<UserRole> UserRole { get; set; } = new List<UserRole>();
}
