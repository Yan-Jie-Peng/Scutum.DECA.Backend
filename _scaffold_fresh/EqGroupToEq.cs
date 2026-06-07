using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 
/// 
/// 
/// 
/// </summary>
public partial class EqGroupToEq
{
    public int Id { get; set; }

    public int EqGroupId { get; set; }

    public int EqId { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual EqGroup EqGroup { get; set; }
}
