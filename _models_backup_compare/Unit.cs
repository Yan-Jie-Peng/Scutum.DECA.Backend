using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Unit
{
    public int UnitId { get; set; }

    public int UnitGroupId { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    public bool IsBasicUnit { get; set; }

    public decimal ExchangeRate { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Energy> EnergyCo2eqUnit { get; set; } = new List<Energy>();

    public virtual ICollection<Energy> EnergyEnergyUnit { get; set; } = new List<Energy>();

    public virtual ICollection<Energy> EnergyThermalUnit { get; set; } = new List<Energy>();

    public virtual ICollection<Inventory> InventoryMainUnit { get; set; } = new List<Inventory>();

    public virtual ICollection<Inventory> InventoryStockUnit { get; set; } = new List<Inventory>();

    public virtual UnitGroup UnitGroup { get; set; }
}
