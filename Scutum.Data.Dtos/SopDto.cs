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

    /// <summary>
    /// 设计/审核/发布/验证/废止，参见 SopStatus
    /// </summary>
    public int SopStatus { get; set; }

    public string SopVersion { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<WorkInstructionDto> WorkInstruction { get; set; } = new List<WorkInstructionDto>();
}
