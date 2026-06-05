using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 
/// 
/// 
/// 
/// </summary>
public partial class EqGroup
{
    public int EqGroupId { get; set; }

    public string EqGroupCode { get; set; }

    public string EqGroupName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EqGroupToEq> EqGroupToEq { get; set; } = new List<EqGroupToEq>();
}
