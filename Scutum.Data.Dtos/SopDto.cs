using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 作业规程（产品级，与 Routing 独立维护）
/// </summary>
public partial class SopDto
{
    /// <summary>
    /// 作业规程 ID
    /// </summary>
    public int SopId { get; set; }

    /// <summary>
    /// 产品 ID
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 作业规程名称
    /// </summary>
    public string SopName { get; set; }

    /// <summary>
    /// 作业规程状态
    /// </summary>
    public int SopStatus { get; set; }

    /// <summary>
    /// 作业规程版本
    /// </summary>
    public string SopVersion { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人 ID
    /// </summary>
    public int DesignedBy { get; set; }

    /// <summary>
    /// 设计人姓名
    /// </summary>
    public string DesignedByName { get; set; }

    /// <summary>
    /// 设计时间
    /// </summary>
    public DateTime DesignedAt { get; set; }

    /// <summary>
    /// 审核人 ID
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 发布人 ID
    /// </summary>
    public int? ReleasedBy { get; set; }

    /// <summary>
    /// 发布人姓名
    /// </summary>
    public string ReleasedByName { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// 废止人 ID
    /// </summary>
    public int? ObsoletedBy { get; set; }

    /// <summary>
    /// 废止人姓名
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 废止时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 作业指导书集合
    /// </summary>
    public virtual ICollection<WorkInstructionDto> WorkInstruction { get; set; } = new List<WorkInstructionDto>();
}
