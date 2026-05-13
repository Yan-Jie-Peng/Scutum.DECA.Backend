using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkCenter
{
    public int WorkCenterId { get; set; }

    public int AreaId { get; set; }

    /// <summary>
    /// 工作中心类别，单工作单元SingleUnit，多工作单元MultipleUnit
    /// </summary>
    public int WorkCenterType { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public string Memo { get; set; }

    public virtual Area Area { get; set; }

    public virtual ICollection<MaterialReq> MaterialReq { get; set; } = new List<MaterialReq>();

    public virtual ICollection<MeterCenterAsgmt> MeterCenterAsgmt { get; set; } = new List<MeterCenterAsgmt>();

    public virtual ICollection<OnsiteStorageZone> OnsiteStorageZone { get; set; } = new List<OnsiteStorageZone>();

    public virtual ICollection<Procedure> Procedure { get; set; } = new List<Procedure>();

    public virtual ICollection<RecipeProcedure> RecipeProcedure { get; set; } = new List<RecipeProcedure>();

    public virtual ICollection<RoutingCenterAsgmt> RoutingCenterAsgmt { get; set; } = new List<RoutingCenterAsgmt>();

    public virtual ICollection<TuningOrder> TuningOrder { get; set; } = new List<TuningOrder>();

    public virtual ICollection<WorkCpltOrder> WorkCpltOrder { get; set; } = new List<WorkCpltOrder>();

    public virtual ICollection<WorkOrderCenterAsgmt> WorkOrderCenterAsgmt { get; set; } = new List<WorkOrderCenterAsgmt>();

    public virtual ICollection<WorkUnit> WorkUnit { get; set; } = new List<WorkUnit>();
}
