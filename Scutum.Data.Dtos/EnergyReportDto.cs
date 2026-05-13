using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyConsumptionAnalysisDto
{
    public decimal ComprehensiveThermalEnergyConsumption { get; set; }

    public decimal ComprehensiveCo2eqEnergyConsumption { get; set; }

    public virtual ICollection<EnergyConsumptionDto> EnergyConsumption { get; set; } = new List<EnergyConsumptionDto>();
}

public partial class AreaEnergyConsumptionAnalysisDto
{
    public virtual ICollection<ComprehensiveEnergyConsumptionDto> ComprehensiveEnergyConsumption { get; set; } = new List<ComprehensiveEnergyConsumptionDto>();
    public virtual ICollection<EnergyConsumptionDto> EnergyConsumption { get; set; } = new List<EnergyConsumptionDto>();
}

public class ComprehensiveEnergyConsumptionDto
{
    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public decimal Comsumption { get; set; }

    public int UnitId { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    public decimal ThermalExchangeRate { get; set; }

    public decimal ThermalComsumption { get; set; }

    public int ThermalUnitId { get; set; }

    public string ThermalUnitCode { get; set; }

    public string ThermalUnitName { get; set; }

    public decimal Co2eqExchageRate { get; set; }

    public decimal Co2eqComsumption { get; set; }

    public int Co2UnitId { get; set; }

    public string Co2UnitCode { get; set; }

    public string Co2UnitName { get; set; }

    public virtual ICollection<DailyEnergyConsumptionDto> DailyEnergyConsumption { get; set; } = new List<DailyEnergyConsumptionDto>();
}

public partial class DailyEnergyConsumptionDto
{
    public string Day { get; set; }

    public decimal Comsumption { get; set; }
}

public partial class DailyEnergyConsumptionAnalysisDto
{
    public string Day { get; set; }

    public decimal TotalThermalComsumption { get; set; }

    public decimal TotalCo2eqComsumption { get; set; }

    public virtual ICollection<AreaEnergyConsumptionDto> AreaEnergyConsumption { get; set; } = new List<AreaEnergyConsumptionDto>();

    public virtual ICollection<WorkCenterEnergyConsumptionDto> WorkCenterEnergyConsumption { get; set; } = new List<WorkCenterEnergyConsumptionDto>();

    public virtual ICollection<WorkUnitEnergyConsumptionDto> WorkUnitEnergyConsumption { get; set; } = new List<WorkUnitEnergyConsumptionDto>();
}

public partial class AreaEnergyConsumptionDto
{
    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public decimal ThermalComsumption { get; set; }

    public decimal Co2eqComsumption { get; set; }

    public virtual ICollection<EnergyConsumptionDto> EnergyConsumption { get; set; } = new List<EnergyConsumptionDto>();
}

public partial class WorkCenterEnergyConsumptionDto
{
    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public decimal ThermalComsumption { get; set; }

    public decimal Co2eqComsumption { get; set; }

    public virtual ICollection<EnergyConsumptionDto> EnergyConsumption { get; set; } = new List<EnergyConsumptionDto>();
}

public partial class WorkUnitEnergyConsumptionDto
{
    public int WorkUnitId { get; set; }

    public string WorkUnitCode { get; set; }

    public string WorkUnitName { get; set; }

    public decimal ThermalComsumption { get; set; }

    public decimal Co2eqComsumption { get; set; }

    public virtual ICollection<EnergyConsumptionDto> EnergyConsumption { get; set; } = new List<EnergyConsumptionDto>();
}

public class EnergyConsumptionDto
{
    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public string EnergyImage { get; set; }

    public decimal Comsumption { get; set; }

    public int UnitId { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    public decimal ThermalExchangeRate { get; set; }

    public decimal ThermalComsumption { get; set; }

    public int ThermalUnitId { get; set; }

    public string ThermalUnitCode { get; set; }

    public string ThermalUnitName { get; set; }

    public decimal Co2eqExchageRate { get; set; }

    public decimal Co2eqComsumption { get; set; }

    public int Co2eqUnitId { get; set; }

    public string Co2eqUnitCode { get; set; }

    public string Co2eqUnitName { get; set; }
}

