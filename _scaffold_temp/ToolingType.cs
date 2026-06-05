using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工装Fixture；夹具Jig；量检具Measuring Instrument?；刀具Cutting Tool；注塑模具Injection Mold；冲压模具Stamping Die；限度样品Limit Sample；
/// </summary>
public partial class ToolingType
{
    public int ToolingTypeId { get; set; }

    public string ToolingTypeCode { get; set; }

    public string ToolingTypeName { get; set; }

    public bool HasStorage { get; set; }

    public bool HasLifetime { get; set; }

    public bool NeedSetup { get; set; }

    public bool NeedMaint { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<RoutingToolingAsgmt> RoutingToolingAsgmt { get; set; } = new List<RoutingToolingAsgmt>();

    public virtual ICollection<Tooling> Tooling { get; set; } = new List<Tooling>();

    public virtual ICollection<ToolingStorageZone> ToolingStorageZone { get; set; } = new List<ToolingStorageZone>();
}
