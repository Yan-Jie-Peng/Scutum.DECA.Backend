using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqMaintSpecDto
{
    public int EqMaintSpecId { get; set; }

    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public string EqMaintSpecCode { get; set; }

    public string EqMaintSpecName { get; set; }

    public string EqMaintSpecVersion { get; set; }

    public int EqMaintSpecStatus { get; set; }

    public int MaintCycleType { get; set; }

    public int CycleValue { get; set; }

    public string Memo { get; set; }

    public int DesignedBy { get; set; }

    public string DesignedByName { get; set; }

    public DateTime DesignedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public string ReleasedByName { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string ObsoletedByName { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public List<EqMaintItemDto> EqMaintItem { get; set; } = new List<EqMaintItemDto>();
}
