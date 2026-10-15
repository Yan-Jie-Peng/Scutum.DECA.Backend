using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标定义
/// </summary>
public partial class IndicatorDef
{
    public int Id { get; set; }

    public int IndicatorId { get; set; }

    /// <summary>
    /// 表达式
    /// </summary>
    public string IndicatorExpr { get; set; }

    /// <summary>
    /// 统计口径
    /// </summary>
    public string IndicatorCaliber { get; set; }

    /// <summary>
    /// 生效开始时间
    /// </summary>
    public DateTime EffectiveFrom { get; set; }

    /// <summary>
    /// 生效结束时间
    /// </summary>
    public DateTime EffectiveTo { get; set; }

    /// <summary>
    /// 版本
    /// </summary>
    public string IndicatorVersion { get; set; }

    /// <summary>
    /// 目标值
    /// </summary>
    public decimal TargetValue { get; set; }

    /// <summary>
    /// 报警值
    /// </summary>
    public decimal WarringValue { get; set; }

    /// <summary>
    /// 严重值
    /// </summary>
    public decimal CriticalValue { get; set; }

    /// <summary>
    /// 归一化规则
    /// </summary>
    public string NormalizeRule { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }
    public string Memo { get; set; }
    public string Description { get; set; }

    public virtual Indicator Indicator { get; set; }
}
