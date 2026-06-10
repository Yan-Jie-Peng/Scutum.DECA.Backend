using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工艺路线
/// </summary>
public partial class RoutingDto
{
    public int RoutingId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public string RoutingName { get; set; }

    public string RoutingDesignNo { get; set; }

    public int RoutingType { get; set; }

    public int RoutingScope { get; set; }

    public int RoutingStatus { get; set; }

    public string RoutingVersion { get; set; }

    public string Memo { get; set; }

    public int DesignedBy { get; set; }

    public string DesignedByName { get; set; }

    public DateTime DesignedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public string ReleasedByName { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string ObsoletedByName { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public virtual ICollection<RoutingOperationDto> RoutingOperation { get; set; } = new List<RoutingOperationDto>();
}
