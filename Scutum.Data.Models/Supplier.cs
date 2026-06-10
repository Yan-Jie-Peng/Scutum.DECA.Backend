using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string SupplierCode { get; set; }

    public string SupplierName { get; set; }

    public string SupplierShortName { get; set; }

    /// <summary>
    /// 0,Other;1,Common;2,Energy
    /// </summary>
    public int SupplierType { get; set; }

    public string Memo { get; set; }
}
