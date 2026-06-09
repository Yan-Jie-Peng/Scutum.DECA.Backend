using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqMaintSpecDto
{
    public int EqMaintSpecId { get; set; }

    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public string SpecCode { get; set; }

    public string SpecName { get; set; }

    public string SpecVersion { get; set; }

    public int MaintCycleType { get; set; }

    public int CycleValue { get; set; }

    public int EqMaintSpecStatus { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public List<EqMaintSpecItemDto> EqMaintSpecItem { get; set; } = new List<EqMaintSpecItemDto>();
}
