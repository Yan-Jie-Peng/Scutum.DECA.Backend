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

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public List<ControlPlanItemDto> ControlPlanItem { get; set; } = new List<ControlPlanItemDto>();
}
