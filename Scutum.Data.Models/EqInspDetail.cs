using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqInspDetail
{
    public int EqInspDetailId { get; set; }

    public int EqInspOrderId { get; set; }

    public int EqInspItemId { get; set; }

    public string EqInspValue { get; set; }

    public int EqInspResult { get; set; }

    public string Remark { get; set; }

    public virtual EqInspItem EqInspItem { get; set; }

    public virtual EqInspOrder EqInspOrder { get; set; }
}
