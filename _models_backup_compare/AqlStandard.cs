using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// AQL标准
/// </summary>
public partial class AqlStandard
{
    public int AqlStandardId { get; set; }

    /// <summary>
    /// GB/T 2828.1-2012
    /// </summary>
    public string AqlStandardName { get; set; }

    public virtual ICollection<Aql> Aql { get; set; } = new List<Aql>();
}
