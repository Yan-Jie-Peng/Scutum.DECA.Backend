using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MfgOrderTransRcd
{
    public int Id { get; set; }

    public int MfgOrderId { get; set; }

    public int MfgOrderStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }
}
