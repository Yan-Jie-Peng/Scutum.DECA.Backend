using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class IndicatorDimDto
{
    public int IndicatorDimId { get; set; }

    public int IndicatorId { get; set; }

    public int DimensionId { get; set; }

    public int GranularityId { get; set; }

    public virtual string DimensionName { get; set; }

    public virtual string GranularityName { get; set; }

    public virtual string IndicatorName { get; set; }

    public virtual string SystemModuleCode { get; set; }

    public virtual string SystemModuleName { get; set; }
}
