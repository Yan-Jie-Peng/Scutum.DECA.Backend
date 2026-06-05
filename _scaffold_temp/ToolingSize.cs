using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ToolingSize
{
    public int ToolingSizeId { get; set; }

    public int ToolingId { get; set; }

    public decimal Depth { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public virtual Tooling Tooling { get; set; }
}
