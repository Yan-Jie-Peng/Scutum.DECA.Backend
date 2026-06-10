using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 质检规程 DTO
/// </summary>
public class SipDto
{
    public int SipId { get; set; }

    /// <summary>
    /// 规程类型：SipType 枚举（来料检/过程检/终检/出货检）
    /// </summary>
    public int SipType { get; set; }

    /// <summary>
    /// 检验类型：InspType 枚举（首件检/巡检/末件检/全检/抽样检/免检）
    /// </summary>
    public int InspType { get; set; }

    public string SamplingPlanNo { get; set; }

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

    public decimal AqlValue { get; set; }

    /// <summary>
    /// 抽检间隔
    /// </summary>
    public int SamplingInterval { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public string SipName { get; set; }

    /// <summary>
    /// 状态：SipStatus 枚举
    /// </summary>
    public int SipStatus { get; set; }

    public string SipVersion { get; set; }

    public string Memo { get; set; }

    public int DesignedBy { get; set; }

    public string DesignedByName { get; set; }

    public DateTime DesignedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public string ReleasedByName { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string ObsoletedByName { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 规程中的检测项目
    /// </summary>
    public List<SipInspItemDto> SipInspItem { get; set; } = new List<SipInspItemDto>();
}
