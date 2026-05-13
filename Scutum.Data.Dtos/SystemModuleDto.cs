using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SystemModuleDto
{
    public int SystemModuleId { get; set; }

    public string SystemModuleCode { get; set; }

    public string SystemModuleName { get; set; }

    public string Description { get; set; }

    public virtual ICollection<IndicatorDto> Indicator { get; set; } = new List<IndicatorDto>();

    public virtual ICollection<SystemFunctionDto> SystemFunction { get; set; } = new List<SystemFunctionDto>();
}
