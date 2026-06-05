using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ProcedureTag
{
    public int ProcedureTagId { get; set; }

    /// <summary>
    /// Procedure/Unit Procedure/Operation/Phase
    /// </summary>
    public int ProcedureModelType { get; set; }

    /// <summary>
    /// Equipment Unit/Equipment Module/Control Module
    /// </summary>
    public int ProcedureModelId { get; set; }

    public int TagId { get; set; }

    public int ParamId { get; set; }

    public virtual Param Param { get; set; }

    public virtual Tag Tag { get; set; }
}
