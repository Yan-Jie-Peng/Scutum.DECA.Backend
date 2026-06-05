using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指定主产品BOM中的子件半成品
/// </summary>
public partial class RoutingOutputAsgmt
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int OperationId { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    public virtual RoutingOperation Operation { get; set; }

    public virtual Inventory Product { get; set; }
}
