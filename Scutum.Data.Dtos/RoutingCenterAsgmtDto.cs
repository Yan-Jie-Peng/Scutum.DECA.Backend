using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工序与生产中心关联表
/// </summary>
public partial class RoutingCenterAsgmtDto
{
    /// <summary>
    /// 工序与生产中心关联表的主键ID
    /// </summary>
    public int Id { get; set; }

    public int AreaId { get; set; }

    public string AreaName { get; set; }

    /// <summary>
    /// 生产中心主键ID
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 生产中心名称
    /// </summary>
    public string WorkCenterName { get; set; }

    /// <summary>
    /// 工序ID
    /// </summary>
    public int OperationId { get; set; }
}
