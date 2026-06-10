using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqInspSpecDto
{
    public int EqInspSpecId { get; set; }

    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public string EqInspSpecCode { get; set; }

    public string EqInspSpecName { get; set; }

    public string EqInspSpecVersion { get; set; }

    public int EqInspSpecStatus { get; set; }

    public int InspCycleType { get; set; }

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

    public List<EqInspItemDto> EqInspItem { get; set; } = new List<EqInspItemDto>();
}
