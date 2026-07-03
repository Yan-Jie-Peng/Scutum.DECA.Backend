using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 部门车间对应关系表
/// </summary>
public partial class DeptArea
{
    public int Id { get; set; }

    public int DeptId { get; set; }

    public int AreaId { get; set; }

    /// <summary>
    /// 默认管理车间
    /// </summary>
    public bool IsDefault { get; set; }

    public virtual Area Area { get; set; }

    public virtual Department Dept { get; set; }
}
