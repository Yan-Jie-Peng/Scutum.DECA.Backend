using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class OrderNoCfg
{
    public int OrderNoCfgId { get; set; }

    public int OrderType { get; set; }

    public string PrefixFormat { get; set; }

    public string SuffixFormat { get; set; }

    public int SequenceNo { get; set; }

    public int OrderNoStep { get; set; }

    public string OrderNoPeriod { get; set; }

    public bool IsPreix { get; set; }

    public bool IsSuffix { get; set; }

    public bool IsDate { get; set; }

    public DateTime CurrentDateTime { get; set; }

    public int CurrentValue { get; set; }

    public string Memo { get; set; }
}
