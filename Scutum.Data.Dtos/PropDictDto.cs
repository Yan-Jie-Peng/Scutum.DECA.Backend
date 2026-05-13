using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class PropDictDto
{
    public int PropDictId { get; set; }

    public int PropId { get; set; }

    public string PropKey { get; set; }

    public string PropValue { get; set; }
}
