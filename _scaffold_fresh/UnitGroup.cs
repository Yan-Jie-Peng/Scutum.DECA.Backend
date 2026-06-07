using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class UnitGroup
{
    public int UnitGroupId { get; set; }

    public string UnitGroupCode { get; set; }

    public string UnitGroupName { get; set; }

    public bool IsFixedExchangeRate { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();

    public virtual ICollection<Unit> Unit { get; set; } = new List<Unit>();
}
