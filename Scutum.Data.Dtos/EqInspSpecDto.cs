using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备点检规程
/// </summary>
public class EqInspSpecDto
{
    /// <summary>
    /// 点检规程标识
    /// </summary>
    public int EqInspSpecId { get; set; }

    /// <summary>
    /// 设备父分类标识
    /// </summary>
    public int EqClassParentId { get; set; }
    /// <summary>
    /// 设备分类标识
    /// </summary>
    public int EqClassId { get; set; }

    /// <summary>
    /// 设备分类编码
    /// </summary>
    public string EqClassCode { get; set; }

    /// <summary>
    /// 设备分类名称
    /// </summary>
    public string EqClassName { get; set; }

    /// <summary>
    /// 点检规程编码
    /// </summary>
    public string EqInspSpecCode { get; set; }

    /// <summary>
    /// 点检规程名称
    /// </summary>
    public string EqInspSpecName { get; set; }

    /// <summary>
    /// 点检规程版本
    /// </summary>
    public string EqInspSpecVersion { get; set; }

    /// <summary>
    /// 点检规程状态
    /// </summary>
    public int EqInspSpecStatus { get; set; }

    /// <summary>
    /// 点检周期类型
    /// </summary>
    public int InspCycleType { get; set; }

    /// <summary>
    /// 周期值
    /// </summary>
    public string CycleValue { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人标识
    /// </summary>
    public int DesignedBy { get; set; }

    /// <summary>
    /// 设计人姓名
    /// </summary>
    public string DesignedByName { get; set; }

    /// <summary>
    /// 设计时间
    /// </summary>
    public DateTime DesignedAt { get; set; }

    /// <summary>
    /// 审核人标识
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 发布人标识
    /// </summary>
    public int? ReleasedBy { get; set; }

    /// <summary>
    /// 发布人姓名
    /// </summary>
    public string ReleasedByName { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// 作废人标识
    /// </summary>
    public int? ObsoletedBy { get; set; }

    /// <summary>
    /// 作废人姓名
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 作废时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 点检项列表
    /// </summary>
    public List<EqInspItemDto> EqInspItem { get; set; } = new List<EqInspItemDto>();
}
