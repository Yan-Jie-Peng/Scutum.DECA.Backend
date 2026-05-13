using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ParamDictDto
{
    public int ParamDictId { get; set; }

    public int ParamId { get; set; }

    public string ParamKey { get; set; }

    public string ParamValue { get; set; }
}
