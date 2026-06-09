using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 控制计划项 DTO
/// </summary>
public class ControlPlanItemDto
{
    public int ControlPlanItemId { get; set; }

    public int ControlPlanId { get; set; }

    /// <summary>
    /// 控制计划阶段：ControlPlanStage 枚举
    /// </summary>
    public int ControlPlanStage { get; set; }

    public int? RoutingId { get; set; }

    public string RoutingName { get; set; }

    public int? OperationId { get; set; }

    public string OperationName { get; set; }

    /// <summary>
    /// 特性类型：CharacteristicType 枚举
    /// </summary>
    public int CharacteristicType { get; set; }

    public string CharacteristicName { get; set; }

    public string Specification { get; set; }

    public string MeasurementDevice { get; set; }

    public string ControlMethod { get; set; }

    /// <summary>
    /// 抽样类型：SamplingType 枚举
    /// </summary>
    public int SamplingType { get; set; }

    public int SampleSize { get; set; }

    /// <summary>
    /// 检验等级：InspLevel 枚举（S-1～S-4；Ⅰ～Ⅲ，默认 Ⅱ）
    /// </summary>
    public int InspLevel { get; set; }

    public decimal AqlValue { get; set; }

    public int SamplingInterval { get; set; }

    public string ReactionPlan { get; set; }

    public string Memo { get; set; }

    public List<ControlPlanDefectDto> ControlPlanDefect { get; set; } = new List<ControlPlanDefectDto>();
}
