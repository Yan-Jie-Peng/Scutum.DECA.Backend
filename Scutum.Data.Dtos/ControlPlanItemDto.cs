using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 控制计划项 DTO
/// </summary>
public class ControlPlanItemDto
{
    /// <summary>
    /// 控制计划项主键
    /// </summary>
    public int ControlPlanItemId { get; set; }

    /// <summary>
    /// 控制计划 ID
    /// </summary>
    public int ControlPlanId { get; set; }

    /// <summary>
    /// 控制计划阶段：ControlPlanStage 枚举
    /// </summary>
    public int ControlPlanStage { get; set; }

    /// <summary>
    /// 工艺路线 ID
    /// </summary>
    public int? RoutingId { get; set; }

    /// <summary>
    /// 工艺路线名称
    /// </summary>
    public string RoutingName { get; set; }

    /// <summary>
    /// 工序 ID
    /// </summary>
    public int? OperationId { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string OperationName { get; set; }

    /// <summary>
    /// 特性类型：CharacteristicType 枚举
    /// </summary>
    public int CharacteristicType { get; set; }

    /// <summary>
    /// 特性名称
    /// </summary>
    public string CharacteristicName { get; set; }

    /// <summary>
    /// 规格要求
    /// </summary>
    public string Specification { get; set; }

    /// <summary>
    /// 测量设备
    /// </summary>
    public string MeasurementDevice { get; set; }

    /// <summary>
    /// 控制方法
    /// </summary>
    public string ControlMethod { get; set; }

    /// <summary>
    /// 抽样类型：SamplingType 枚举
    /// </summary>
    public int SamplingType { get; set; }

    /// <summary>
    /// 样本数量
    /// </summary>
    public int SampleSize { get; set; }

    /// <summary>
    /// 检验等级：InspLevel 枚举（S-1～S-4；Ⅰ～Ⅲ，默认 Ⅱ）
    /// </summary>
    public int InspLevel { get; set; }

    /// <summary>
    /// AQL 值
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// 抽样间隔
    /// </summary>
    public int SamplingInterval { get; set; }

    /// <summary>
    /// 反应计划
    /// </summary>
    public string ReactionPlan { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 控制计划项缺陷关联集合
    /// </summary>
    public List<ControlPlanDefectDto> ControlPlanDefect { get; set; } = new List<ControlPlanDefectDto>();
}
