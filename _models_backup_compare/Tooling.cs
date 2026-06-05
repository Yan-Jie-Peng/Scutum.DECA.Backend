using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Tooling
{
    public int ToolingId { get; set; }

    public int ToolingTypeId { get; set; }

    public string ToolingCode { get; set; }

    public string ToolingName { get; set; }

    public string Manufacturer { get; set; }

    public DateTime? MfdDate { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InjectionMold> InjectionMold { get; set; } = new List<InjectionMold>();

    public virtual ICollection<RoutingToolingAsgmt> RoutingToolingAsgmt { get; set; } = new List<RoutingToolingAsgmt>();

    public virtual ICollection<SipToolingAsgmt> SipToolingAsgmt { get; set; } = new List<SipToolingAsgmt>();

    public virtual ICollection<ToolingCurrentStock> ToolingCurrentStock { get; set; } = new List<ToolingCurrentStock>();

    public virtual ICollection<ToolingLifetime> ToolingLifetime { get; set; } = new List<ToolingLifetime>();

    public virtual ICollection<ToolingSetupRecord> ToolingSetupRecord { get; set; } = new List<ToolingSetupRecord>();

    public virtual ICollection<ToolingSize> ToolingSize { get; set; } = new List<ToolingSize>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();

    public virtual ToolingType ToolingType { get; set; }

    public virtual ICollection<TuningTooling> TuningTooling { get; set; } = new List<TuningTooling>();

    public virtual ICollection<WorkOrderToolingAsgmt> WorkOrderToolingAsgmt { get; set; } = new List<WorkOrderToolingAsgmt>();
}
