using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 质量事实表
/// </summary>
public partial class FactQualityDto
{
    public int Id { get; set; }

    /// <summary>
    /// 统计日期
    /// </summary>
    public int StatsDate { get; set; }

    /// <summary>
    /// 班次
    /// </summary>
    public int WorkShiftId { get; set; }

    public string WorkShiftName { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public int SiteId { get; set; }

    public string SiteName { get; set; }

    /// <summary>
    /// 车间
    /// </summary>
    public int AreaId { get; set; }

    public string AreaName { get; set; }

    /// <summary>
    /// 工作中心
    /// </summary>
    public int WorkCenterId { get; set; }

    public string WorkCenterName { get; set; }

    /// <summary>
    /// 首件检查总笔数
    /// </summary>
    public decimal FaiTotalCount { get; set; }

    /// <summary>
    /// 首件检查合格笔数
    /// </summary>
    public decimal FaiQualifiedCount { get; set; }

    /// <summary>
    /// 过程检查总笔数
    /// </summary>
    public decimal ProcessTotalCount { get; set; }

    /// <summary>
    /// 过程检查合格笔数
    /// </summary>
    public decimal ProcessQualifiedCount { get; set; }

    /// <summary>
    /// 终检总数量
    /// </summary>
    public decimal FinalTotalQty { get; set; }

    /// <summary>
    /// 终检合格数量
    /// </summary>
    public decimal FinalQualifiedQty { get; set; }

    /// <summary>
    /// 终检缺陷数量
    /// </summary>
    public decimal FinalDefectQty { get; set; }
}
