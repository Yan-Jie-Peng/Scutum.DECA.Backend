using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ParamDict
{
    public int ParamDictId { get; set; }

    public int ParamId { get; set; }

    public string ParamKey { get; set; }

    public string ParamValue { get; set; }

    public virtual Param Param { get; set; }
}
