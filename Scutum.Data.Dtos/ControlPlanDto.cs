using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 控制计划 DTO
/// </summary>
public class ControlPlanDto
{
    public int ControlPlanId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    /// <summary>
    /// 控制计划类型：ControlPlanType 枚举
    /// </summary>
    public int ControlPlanType { get; set; }

    public string ControlPlanName { get; set; }

    /// <summary>
    /// 控制计划状态：ControlPlanStatus 枚举
    /// </summary>
    public int ControlPlanStatus { get; set; }

    public string ControlPlanVersion { get; set; }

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

    public List<ControlPlanItemDto> ControlPlanItem { get; set; } = new List<ControlPlanItemDto>();
}
