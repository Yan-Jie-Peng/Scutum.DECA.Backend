using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标矩阵
/// </summary>
public partial class IndicatorCube
{
    public int Id { get; set; }

    /// <summary>
    /// 指标ID
    /// </summary>
    public int IndicatorId { get; set; }

    /// <summary>
    /// 版本
    /// </summary>
    public string IndicatorVersion { get; set; }

    /// <summary>
    /// 时间粒度：YEAR / MONTH / WEEK / DAY / WORKSHIFT 
    /// </summary>
    public int TimeGranularity { get; set; }

    /// <summary>
    /// 年
    /// </summary>
    public int DimYear { get; set; }

    /// <summary>
    /// 月
    /// </summary>
    public int? DimMonth { get; set; }

    /// <summary>
    /// 周
    /// </summary>
    public int? DimWeek { get; set; }

    /// <summary>
    /// 日
    /// </summary>
    public DateOnly? DimDay { get; set; }

    /// <summary>
    /// 班
    /// </summary>
    public int? DimWorkShift { get; set; }

    /// <summary>
    /// 空间粒度：SITE/AREA/WORKCENTER/WORKUNIT
    /// </summary>
    public int SpaceGranularity { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public int DimSite { get; set; }

    /// <summary>
    /// 区域
    /// </summary>
    public int? DimArea { get; set; }

    /// <summary>
    /// 中心
    /// </summary>
    public int? DimWorkCenter { get; set; }

    /// <summary>
    /// 单元
    /// </summary>
    public int? DimWorkUnit { get; set; }

    /// <summary>
    /// 人员
    /// </summary>
    public int? DimLabor { get; set; }

    /// <summary>
    /// 机器
    /// </summary>
    public int? DimMachine { get; set; }

    /// <summary>
    /// 物料
    /// </summary>
    public int? DimInventory { get; set; }

    /// <summary>
    /// 指标值
    /// </summary>
    public decimal IndicatorValue { get; set; }

    /// <summary>
    /// 计算时间
    /// </summary>
    public DateTime CalcAt { get; set; }

    public virtual Indicator Indicator { get; set; }
}
