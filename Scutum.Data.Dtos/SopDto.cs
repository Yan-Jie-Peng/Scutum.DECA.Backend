using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 作业规程（产品级，与 Routing 独立维护）
/// </summary>
public partial class SopDto
{
    public int SopId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string SopName { get; set; }

    public int SopStatus { get; set; }

    public string SopVersion { get; set; }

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

    public virtual ICollection<WorkInstructionDto> WorkInstruction { get; set; } = new List<WorkInstructionDto>();
}
