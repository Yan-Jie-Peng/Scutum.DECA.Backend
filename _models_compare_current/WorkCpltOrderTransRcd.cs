using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkCpltOrderTransRcd
{
    public int Id { get; set; }

    public int WorkCpltOrderId { get; set; }

    public int WorkCpltOrderStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual WorkCpltOrder WorkCpltOrder { get; set; }
}
