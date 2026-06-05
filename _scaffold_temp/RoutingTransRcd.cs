using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RoutingTransRcd
{
    public int Id { get; set; }

    public int RoutingId { get; set; }

    public int RoutingStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual Routing Routing { get; set; }
}
