using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工艺路线
/// </summary>
public partial class Routing
{
    public int RoutingId { get; set; }

    public int ProductId { get; set; }

    public string RoutingCode { get; set; }

    public string RoutingName { get; set; }

    public string RoutingDesignNo { get; set; }

    /// <summary>
    /// Standard Routing标准，详细Detailed Routing?
    /// </summary>
    public int RoutingType { get; set; }

    /// <summary>
    /// 试生产Pilot Production/批量生产Mass Production?
    /// </summary>
    public int RoutingScope { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-验证Validation-废止Obsolete
    /// </summary>
    public int RoutingStatus { get; set; }

    public string RoutingVersion { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<ControlPlanItem> ControlPlanItem { get; set; } = new List<ControlPlanItem>();

    public virtual Inventory Product { get; set; }

    public virtual ICollection<RoutingOperation> RoutingOperation { get; set; } = new List<RoutingOperation>();

    public virtual ICollection<RoutingTransRcd> RoutingTransRcd { get; set; } = new List<RoutingTransRcd>();
}
