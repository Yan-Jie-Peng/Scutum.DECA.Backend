using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class PropRangeDto
{
    public int PropRangeId { get; set; }

    public int PropId { get; set; }

    public string PropKey { get; set; }

    public string PropStdValue { get; set; }

    public string PropMinValue { get; set; }

    public string PropMaxValue { get; set; }
}
