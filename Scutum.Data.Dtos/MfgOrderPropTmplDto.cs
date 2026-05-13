using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MfgOrderPropTmplDto
{
    public int MfgOrderPropTmplId { get; set; }

    public int MfgOrderTypeId { get; set; }

    public int PropId { get; set; }

    public string PropName { get; set; }

    public string Memo { get; set; }
}
