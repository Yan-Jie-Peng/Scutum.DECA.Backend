using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 质量事实表
/// </summary>
public partial class FactQuality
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

    /// <summary>
    /// 工厂
    /// </summary>
    public int SiteId { get; set; }

    /// <summary>
    /// 车间
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 工作中心
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 首件检总笔数（InspOrder，InspType=1000）
    /// </summary>
    public decimal FaiTotalCount { get; set; }

    /// <summary>
    /// 首件检合格笔数（InspResult=1）
    /// </summary>
    public decimal FaiQualifiedCount { get; set; }

    /// <summary>
    /// 巡检总笔数（InspOrder，InspType=1100）
    /// </summary>
    public decimal ProcessTotalCount { get; set; }

    /// <summary>
    /// 巡检合格笔数（InspResult=1）
    /// </summary>
    public decimal ProcessQualifiedCount { get; set; }

    /// <summary>
    /// 终检总数量（FQC/全检 InspOrder.Qty）
    /// </summary>
    public decimal FinalTotalQty { get; set; }

    /// <summary>
    /// 终检合格数量（FQC/全检 InspOrder.QualifiedQty）
    /// </summary>
    public decimal FinalQualifiedQty { get; set; }

    /// <summary>
    /// 终检缺陷数量（FQC/全检 InspOrderDefectDetail.Quantity 合计）
    /// </summary>
    public decimal FinalDefectQty { get; set; }
}
