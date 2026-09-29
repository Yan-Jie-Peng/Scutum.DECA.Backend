using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 生产事实表
/// </summary>
public partial class FactProdDto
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
    /// 工作单元（WC 粒度下恒为 0）
    /// </summary>
    public int WorkUnitId { get; set; }

    public string WorkUnitName { get; set; }

    /// <summary>
    /// 工单（WC 粒度下恒为 0，不按工单挂靠）
    /// </summary>
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    /// <summary>
    /// 设备（WC 粒度下恒为 0；RunHours 聚合时临时匹配主设备/第一台）
    /// </summary>
    public int EqId { get; set; }

    public string EqName { get; set; }

    /// <summary>
    /// 计划数量（暂置 0）
    /// </summary>
    public decimal PlanQty { get; set; }

    /// <summary>
    /// 理论数量（暂置 0）
    /// </summary>
    public decimal StdQty { get; set; }

    /// <summary>
    /// 实际数量（设备采集数量）
    /// </summary>
    public decimal RealQty { get; set; }

    /// <summary>
    /// 报工数量
    /// </summary>
    public decimal OutputQty { get; set; }

    /// <summary>
    /// 返工数量
    /// </summary>
    public decimal ReworkQty { get; set; }

    /// <summary>
    /// 报废数量
    /// </summary>
    public decimal ScrapQty { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal QualifiedQty { get; set; }

    /// <summary>
    /// 不合格数量
    /// </summary>
    public decimal UnqualifiedQty { get; set; }

    /// <summary>
    /// 计划工作小时
    /// </summary>
    public decimal PlanHours { get; set; }

    /// <summary>
    /// 实际工作小时
    /// </summary>
    public decimal RunHours { get; set; }

    /// <summary>
    /// 标准作业小时 Qty*StandardTime/3600
    /// </summary>
    public decimal StdWorkHours { get; set; }

    /// <summary>
    /// 班次内完工/关闭工单笔数（Completed+Closed；Cube 上卷按工单去重）
    /// </summary>
    public decimal ClosedOrderCount { get; set; }

    /// <summary>
    /// 班次内有过运行的工单笔数（OpRcd 运行区间∩班次；无 OpRcd 不计；Cube 上卷按工单去重）
    /// </summary>
    public decimal OrderCount { get; set; }

    /// <summary>
    /// 计划期间与班次窗交集工时
    /// </summary>
    public decimal PlanWindowHours { get; set; }

    /// <summary>
    /// 计划期间内实际工时
    /// </summary>
    public decimal OnTimeRunHours { get; set; }
}
