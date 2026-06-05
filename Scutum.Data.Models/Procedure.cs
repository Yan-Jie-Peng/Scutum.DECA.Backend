using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Procedure
{
    public int ProcedureId { get; set; }

    public int WorkCenterId { get; set; }

    public string ProcedureName { get; set; }

    public string Memo { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
