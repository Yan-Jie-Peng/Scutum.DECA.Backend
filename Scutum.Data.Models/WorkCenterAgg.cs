using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Scutum.Data.Models;

/// <summary>
/// 工作中心聚合，班次截断，归属统计日
/// </summary>
public partial class WorkCenterAgg
{
    public int Id { get; set; }

    /// <summary>
    /// 工作中心
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public DateOnly StatsDate { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal PlanQty { get; set; }

    /// <summary>
    /// 理论数量
    /// </summary>
    public decimal StandardQty { get; set; }

    /// <summary>
    /// 生产数量
    /// </summary>
    public decimal RealQty { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal GoodQty { get; set; }

    /// <summary>
    /// 计划工作小时
    /// </summary>
    public decimal PlanHours { get; set; }

    /// <summary>
    /// 故障停机小时
    /// </summary>
    public decimal FailureHours { get; set; }

    /// <summary>
    /// 目标节拍分钟
    /// </summary>
    public decimal TargetCt { get; set; }

    /// <summary>
    /// （PlanHours-FailureHours）/RealQty
    /// </summary>
    public decimal RealCt { get; set; }

    /// <summary>
    /// 时间开动率（PlanHours-FailureHours）/PlanHours
    /// </summary>
    public decimal AvailabilityRate { get; set; }

    /// <summary>
    /// 性能开动率RealCt/TargetCt
    /// </summary>
    [Column("PerformanceRate\u200b")]
    public decimal PerformanceRate { get; set; }

    /// <summary>
    /// 良品率GoodQty/RealQty
    /// </summary>
    public decimal QualityRate { get; set; }

    /// <summary>
    /// 稼动率AvailabilityRate*PerformanceRate​*QualityRate
    /// </summary>
    public decimal OEE { get; set; }

    /// <summary>
    /// 综合生产效率RealQty/TargetQty
    /// </summary>
    public decimal OPE { get; set; }

    /// <summary>
    /// 达成率GoodQty/PlanQty
    /// </summary>
    public decimal AttainmentRate { get; set; }

    /// <summary>
    /// 单位时产能RealQty/PlanHours
    /// </summary>
    public decimal Uph { get; set; }

    /// <summary>
    /// 平均故障间隔时间小时
    /// </summary>
    public decimal Mtbf { get; set; }

    /// <summary>
    /// 平均修复时间分钟
    /// </summary>
    public decimal Mttr { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
