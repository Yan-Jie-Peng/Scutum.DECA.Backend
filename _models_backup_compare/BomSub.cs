using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 替代料Substitute
/// </summary>
public partial class BomSub
{
    public int BomSubId { get; set; }

    public int BomId { get; set; }

    /// <summary>
    /// Full Replace/Ratio Replace
    /// </summary>
    public int BomSubMode { get; set; }

    public virtual Bom Bom { get; set; }

    public virtual ICollection<BomItemSel> BomItemSel { get; set; } = new List<BomItemSel>();

    public virtual ICollection<BomItemSub> BomItemSub { get; set; } = new List<BomItemSub>();
}
