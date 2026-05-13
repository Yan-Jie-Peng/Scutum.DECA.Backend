using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyDto
{
    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public string EnergyImage { get; set; }

    public int EnergyUnitId { get; set; }

    public string EnergyUnitCode { get; set; }

    public string EnergyUnitName { get; set; }

    public int ThermalUnitId { get; set; }

    public string ThermalUnitCode { get; set; }

    public string ThermalUnitName { get; set; }

    public decimal ThermalExchangeRate { get; set; }

    public int Co2eqUnitId { get; set; }

    public string Co2eqUnitCode { get; set; }

    public string Co2eqUnitName { get; set; }

    public decimal Co2eqExchageRate { get; set; }

    public string Memo { get; set; }
}

public partial class EnergyTmplDto
{
    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public string EnergyImage { get; set; }

    public string EnergyUnitCode { get; set; }

    public string EnergyUnitName { get; set; }

    public string ThermalUnitCode { get; set; }

    public string ThermalUnitName { get; set; }

    public decimal ThermalExchangeRate { get; set; }

    public string Co2eqUnitCode { get; set; }

    public string Co2eqUnitName { get; set; }

    public decimal Co2eqExchageRate { get; set; }
}
