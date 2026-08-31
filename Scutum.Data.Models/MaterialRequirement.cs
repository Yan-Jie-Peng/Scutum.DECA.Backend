using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialRequirement
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int MfgOrderId { get; set; }

    public string BatchNo { get; set; }

    public decimal RequestQty { get; set; }

    public int RequestBy { get; set; }

    public DateTime RequestAt { get; set; }

    public string Memo { get; set; }

    public bool IsRecived { get; set; }
    public string RequestNo { get; set; }
    public string RequestBiz { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual User RequestByNavigation { get; set; }
}
