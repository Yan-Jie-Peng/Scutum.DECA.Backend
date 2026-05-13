using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InspOrderTransRcd
{
    public int Id { get; set; }

    public int InspOrderId { get; set; }

    public int InspOrderStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual InspOrder InspOrder { get; set; }
}
