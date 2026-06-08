using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MfgOrderType
{
    public int MfgOrderTypeId { get; set; }

    public string MfgOrderTypeCode { get; set; }

    public string MfgOrderTypeName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();
}
