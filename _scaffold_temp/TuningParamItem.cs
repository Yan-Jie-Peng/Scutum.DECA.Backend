using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class TuningParamItem
{
    public int TuningParamItemId { get; set; }

    public int TuningOrderId { get; set; }

    public int ParamId { get; set; }

    public string ParamValue { get; set; }

    public virtual Param Param { get; set; }

    public virtual TuningOrder TuningOrder { get; set; }
}
