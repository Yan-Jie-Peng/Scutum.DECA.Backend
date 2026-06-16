using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 控制计划 DTO
/// </summary>
public class ControlPlanDto
{
    /// <summary>
    /// 控制计划主键
    /// </summary>
    public int ControlPlanId { get; set; }

    /// <summary>
    /// 产品 ID
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编号
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 控制计划类型：ControlPlanType 枚举
    /// </summary>
    public int ControlPlanType { get; set; }

    /// <summary>
    /// 控制计划名称
    /// </summary>
    public string ControlPlanName { get; set; }

    /// <summary>
    /// 控制计划状态：ControlPlanStatus 枚举
    /// </summary>
    public int ControlPlanStatus { get; set; }

    /// <summary>
    /// 控制计划版本
    /// </summary>
    public string ControlPlanVersion { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人 ID
    /// </summary>
    public int DesignedBy { get; set; }

    /// <summary>
    /// 设计人名称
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
    /// 审核人名称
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
    /// 发布人名称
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
    /// 废止人名称
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 废止时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 控制计划项集合
    /// </summary>
    public List<ControlPlanItemDto> ControlPlanItem { get; set; } = new List<ControlPlanItemDto>();
}
