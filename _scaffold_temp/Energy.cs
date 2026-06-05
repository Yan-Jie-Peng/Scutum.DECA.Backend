using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 能源介质：
/// 热能转换率，碳排放系数，采用硬编码，因为对于碳核算及能源管理系统，此维度不可缺少
/// </summary>
public partial class Energy
{
    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public string EnergyImage { get; set; }

    public int EnergyUnitId { get; set; }

    public int ThermalUnitId { get; set; }

    public decimal ThermalExchangeRate { get; set; }

    public int Co2eqUnitId { get; set; }

    public decimal Co2eqExchageRate { get; set; }

    public string Memo { get; set; }

    public virtual Unit Co2eqUnit { get; set; }

    public virtual ICollection<EnergyConsRecord> EnergyConsRecord { get; set; } = new List<EnergyConsRecord>();

    public virtual ICollection<EnergyPdConsRecord> EnergyPdConsRecord { get; set; } = new List<EnergyPdConsRecord>();

    public virtual ICollection<EnergyPrice> EnergyPrice { get; set; } = new List<EnergyPrice>();

    public virtual ICollection<EnergyPriceProp> EnergyPriceProp { get; set; } = new List<EnergyPriceProp>();

    public virtual Unit EnergyUnit { get; set; }

    public virtual ICollection<Meter> Meter { get; set; } = new List<Meter>();

    public virtual ICollection<MeterHhrAgg> MeterHhrAgg { get; set; } = new List<MeterHhrAgg>();

    public virtual Unit ThermalUnit { get; set; }
}
