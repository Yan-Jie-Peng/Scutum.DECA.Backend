using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class TuningTooling
{
    public int Id { get; set; }

    public int TuningOrderId { get; set; }

    public int ToolingId { get; set; }

    public virtual Tooling Tooling { get; set; }

    public virtual TuningOrder TuningOrder { get; set; }
}
