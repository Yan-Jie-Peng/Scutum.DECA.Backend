using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Inventory
{
    public int InventoryId { get; set; }

    public int InventoryClassId { get; set; }

    public int InventoryTypeId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public string InventoryModelNo { get; set; }

    public string InventoryExtCode { get; set; }

    public string InventoryBrand { get; set; }

    public string InventoryOrigin { get; set; }

    public int UnitGroupId { get; set; }

    public int MainUnitId { get; set; }

    public int StockUnitId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool HasBatch { get; set; }

    public int BatchMode { get; set; }

    public bool HasSN { get; set; }

    public bool HasGtin { get; set; }

    public bool HasPackSpec { get; set; }

    public bool HasShelfLife { get; set; }

    public int ShelfLifeDays { get; set; }

    public bool IsSelf { get; set; }

    public bool IsPurchase { get; set; }

    public bool IsOutsourcing { get; set; }

    public bool IsSale { get; set; }

    public bool IsParts { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Bom> Bom { get; set; } = new List<Bom>();

    public virtual ICollection<BomComponent> BomComponent { get; set; } = new List<BomComponent>();

    public virtual ICollection<BomItemSub> BomItemSub { get; set; } = new List<BomItemSub>();

    public virtual ICollection<BomOutput> BomOutput { get; set; } = new List<BomOutput>();

    public virtual ICollection<EnergyPdConsRecord> EnergyPdConsRecord { get; set; } = new List<EnergyPdConsRecord>();

    public virtual ICollection<InspOrder> InspOrder { get; set; } = new List<InspOrder>();

    public virtual InventoryClass InventoryClass { get; set; }

    public virtual ICollection<InventoryGtin> InventoryGtin { get; set; } = new List<InventoryGtin>();

    public virtual ICollection<InventoryPackSpec> InventoryPackSpec { get; set; } = new List<InventoryPackSpec>();

    public virtual ICollection<InventoryPropItem> InventoryPropItem { get; set; } = new List<InventoryPropItem>();

    public virtual InventoryType InventoryType { get; set; }

    public virtual Unit MainUnit { get; set; }

    public virtual ICollection<MaterialCallTask> MaterialCallTask { get; set; } = new List<MaterialCallTask>();

    public virtual ICollection<MaterialConsumption> MaterialConsumption { get; set; } = new List<MaterialConsumption>();

    public virtual ICollection<MaterialRecive> MaterialRecive { get; set; } = new List<MaterialRecive>();

    public virtual ICollection<MaterialRequirement> MaterialRequirement { get; set; } = new List<MaterialRequirement>();

    public virtual ICollection<MaterialReturn> MaterialReturn { get; set; } = new List<MaterialReturn>();

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();

    public virtual ICollection<OnsiteCurrentStock> OnsiteCurrentStock { get; set; } = new List<OnsiteCurrentStock>();

    public virtual ICollection<OnsiteStockRecord> OnsiteStockRecord { get; set; } = new List<OnsiteStockRecord>();

    public virtual ICollection<OnsiteStorageMateriaDef> OnsiteStorageMateriaDef { get; set; } = new List<OnsiteStorageMateriaDef>();

    public virtual ICollection<RecipeProcedure> RecipeProcedure { get; set; } = new List<RecipeProcedure>();

    public virtual ICollection<Routing> Routing { get; set; } = new List<Routing>();

    public virtual ICollection<RoutingInputAsgmt> RoutingInputAsgmt { get; set; } = new List<RoutingInputAsgmt>();

    public virtual ICollection<RoutingOutputAsgmt> RoutingOutputAsgmt { get; set; } = new List<RoutingOutputAsgmt>();

    public virtual ICollection<Sip> Sip { get; set; } = new List<Sip>();

    public virtual Unit StockUnit { get; set; }

    public virtual ICollection<TuningProduct> TuningProduct { get; set; } = new List<TuningProduct>();

    public virtual UnitGroup UnitGroup { get; set; }

    public virtual ICollection<WorkCpltOrder> WorkCpltOrder { get; set; } = new List<WorkCpltOrder>();

    public virtual ICollection<WorkOrder> WorkOrder { get; set; } = new List<WorkOrder>();
}
