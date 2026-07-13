using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数据权限规则表
/// </summary>
public partial class RoleDataRightDto
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    /// <summary>
    /// Area车间,Self仅自己
    /// </summary>
    public int DataScopeType { get; set; }

    public int DataScopeId { get; set; }

    /// <summary>
    /// WorkOrder工单
    /// </summary>
    public int DataEntityType { get; set; }
}
