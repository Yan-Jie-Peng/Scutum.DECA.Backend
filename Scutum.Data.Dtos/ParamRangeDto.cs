using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ParamRangeDto
{
    public int ParamRangeId { get; set; }

    public int ParamId { get; set; }

    public string ParamKey { get; set; }

    public string ParamStdValue { get; set; }

    public string ParamMinValue { get; set; }

    public string ParamMaxValue { get; set; }
}
