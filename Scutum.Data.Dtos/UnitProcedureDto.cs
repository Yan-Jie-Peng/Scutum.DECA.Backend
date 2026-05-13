using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class UnitProcedureDto
{
    public int UnitProcedureId { get; set; }

    public int WorkUnitId { get; set; }

    public string WorkUnitCode { get; set; }

    public string WorkUnitName { get; set; }

    public string UnitProcedureName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<ProcedureTagDto> ProcedureTag { get; set; } = new List<ProcedureTagDto>();
}
