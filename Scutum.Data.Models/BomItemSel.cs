using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class BomItemSel
{
    public int BomItemSelId { get; set; }

    public int BomSubId { get; set; }

    public int BomItemId { get; set; }

    public virtual BomComponent BomItem { get; set; }

    public virtual BomSub BomSub { get; set; }
}
