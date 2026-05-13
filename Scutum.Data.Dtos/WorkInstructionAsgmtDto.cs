using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkInstructionAsgmtDto
{
    public int WorkInstructionAsgmtId { get; set; }

    public int WorkInstructionId { get; set; }

    public int ProcessStageId { get; set; }

    public int WorkUnitId { get; set; }

    public int InstructionSn { get; set; }
}
