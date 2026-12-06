using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 绩效指标主数据
/// </summary>
public partial class IndicatorDto
{
    public int IndicatorId { get; set; }

    /// <summary>
    /// 指标类别：LABOR/MACHINE/INVENTORY/ENERGY
    /// </summary>
    public int IndicatorType { get; set; }

    public string IndicatorTypeName { get; set; }

    public string IndicatorCode { get; set; }

    public string IndicatorName { get; set; }

    public bool IsKpi { get; set; }

    public string Memo { get; set; }

    /// <summary>
    /// 启用的时间粒度（TimeGranularity 枚举值列表）
    /// </summary>
    public List<int> TimeGranularities { get; set; }

    /// <summary>
    /// 适用 AreaId 列表
    /// </summary>
    public List<int> AreaIds { get; set; }

    public string TimeGranularityNames { get; set; }

    public int AreaCount { get; set; }

    public string AreaNames { get; set; }
}

/// <summary>
/// 指标定义版本
/// </summary>
public partial class IndicatorDefDto
{
    public int Id { get; set; }

    /// <summary>
    /// 指标类别：LABOR/MACHINE/INVENTORY/ENERGY
    /// </summary>
    public int IndicatorType { get; set; }
    /// <summary>
    /// 是否关键绩效指标
    /// </summary>
    public bool IsKpi { get; set; }

    public int IndicatorId { get; set; }

    public string IndicatorCode { get; set; }

    public string IndicatorName { get; set; }

    /// <summary>
    /// 表达式，如 FactEq.ProductiveHours / FactEq.TotalHours
    /// </summary>
    public string IndicatorExpr { get; set; }

    /// <summary>
    /// 统计口径
    /// </summary>
    public string IndicatorCaliber { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime EffectiveTo { get; set; }

    public string IndicatorVersion { get; set; }

    public decimal TargetValue { get; set; }

    public decimal WarringValue { get; set; }

    public decimal CriticalValue { get; set; }

    public string NormalizeRule { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }
    public string Memo { get; set; }
    public string Description { get; set; }

    /// <summary>
    /// 所属 Indicator 启用的时间粒度（保存 Def 时一并维护）
    /// </summary>
    public List<int> TimeGranularities { get; set; }

    /// <summary>
    /// 所属 Indicator 适用 AreaId 列表
    /// </summary>
    public List<int> AreaIds { get; set; }

    public string TimeGranularityNames { get; set; }

    public int AreaCount { get; set; }

    public string AreaNames { get; set; }
}

/// <summary>
/// 指标立方结果
/// </summary>
public partial class IndicatorCubeDto
{
    public int Id { get; set; }

    public int IndicatorId { get; set; }

    public string IndicatorCode { get; set; }

    public string IndicatorName { get; set; }

    public string IndicatorVersion { get; set; }

    public int TimeGranularity { get; set; }

    public string TimeGranularityName { get; set; }

    public int DimYear { get; set; }

    public int? DimMonth { get; set; }

    public int? DimWeek { get; set; }

    public DateOnly? DimDay { get; set; }

    public int? DimWorkShift { get; set; }

    public int SpaceGranularity { get; set; }

    public string SpaceGranularityName { get; set; }

    public int DimSite { get; set; }

    public int? DimArea { get; set; }

    public int? DimWorkCenter { get; set; }

    public int? DimWorkUnit { get; set; }

    public int? DimWorkGroup { get; set; }

    public int? DimMachine { get; set; }

    public decimal IndicatorValue { get; set; }

    public DateTime CalcAt { get; set; }

    public decimal? TargetValue { get; set; }

    public decimal? WarringValue { get; set; }

    public decimal? CriticalValue { get; set; }
}

/// <summary>
/// 指标立方条件查询
/// </summary>
public partial class IndicatorCubeQueryDto
{
    public int? IndicatorId { get; set; }

    public string IndicatorCode { get; set; }

    public int? TimeGranularity { get; set; }

    public int? SpaceGranularity { get; set; }

    public int? DimSite { get; set; }

    public int? DimArea { get; set; }

    public int? DimWorkCenter { get; set; }

    public int? DimWorkUnit { get; set; }

    public int? DimMachine { get; set; }

    public int? DimWorkGroup { get; set; }

    /// <summary>
    /// 开始统计日（含），yyyyMMdd 或与 DimDay 对齐的日历日起点
    /// </summary>
    public DateTime? BeginDate { get; set; }

    /// <summary>
    /// 结束统计日（含）
    /// </summary>
    public DateTime? EndDate { get; set; }
}
