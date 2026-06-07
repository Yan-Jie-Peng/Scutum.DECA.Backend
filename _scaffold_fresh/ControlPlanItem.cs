using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ControlPlanItem
{
    public int ControlPlanItemId { get; set; }

    public int ControlPlanId { get; set; }

    /// <summary>
    /// IQC, IPQC, FQC, OQC​
    /// </summary>
    public int ControlPlanStage { get; set; }

    /// <summary>
    /// 工艺路线Id：IPQC必填
    /// </summary>
    public int? RoutingId { get; set; }

    /// <summary>
    /// 工序Id：IPQC必填
    /// </summary>
    public int? OperationId { get; set; }

    /// <summary>
    /// 特性类型（Product/Process）
    /// </summary>
    public int CharacteristicType { get; set; }

    /// <summary>
    /// 特性名称
    /// </summary>
    public string CharacteristicName { get; set; }

    /// <summary>
    /// 规格说明
    /// </summary>
    public string Specification { get; set; }

    /// <summary>
    /// 测量设备
    /// </summary>
    public string MeasurementDevice { get; set; }

    /// <summary>
    /// 管制方法
    /// </summary>
    public string ControlMethod { get; set; }

    /// <summary>
    /// 抽样类型：0，None，1，ByLot按批；2，ByTime定时；3，AQL可接受质量限
    /// </summary>
    public int SamplingType { get; set; }

    /// <summary>
    /// 样本数量
    /// </summary>
    public int SampleSize { get; set; }

    /// <summary>
    /// 检验等级：S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ
    /// </summary>
    public int InspLevel { get; set; }

    /// <summary>
    /// Acceptable Quality Limit
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// 抽检间隔：Defalult 0
    /// </summary>
    public int SamplingInterval { get; set; }

    /// <summary>
    /// 反应计划
    /// </summary>
    public string ReactionPlan { get; set; }

    public string Memo { get; set; }

    public virtual ControlPlan ControlPlan { get; set; }

    public virtual ICollection<ControlPlanDefect> ControlPlanDefect { get; set; } = new List<ControlPlanDefect>();

    public virtual RoutingOperation Operation { get; set; }

    public virtual Routing Routing { get; set; }
}
