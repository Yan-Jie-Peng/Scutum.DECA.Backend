using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class BomTransRcd
{
    public int Id { get; set; }

    public int BomId { get; set; }

    public int BomStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual Bom Bom { get; set; }
}
