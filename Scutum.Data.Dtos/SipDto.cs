using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 质检规程 DTO
/// </summary>
public class SipDto
{
    /// <summary>
    /// 质检规程 ID
    /// </summary>
    public int SipId { get; set; }

    /// <summary>
    /// 规程类型：SipType 枚举（来料检/过程检/终检/出货检）
    /// </summary>
    public int SipType { get; set; }

    /// <summary>
    /// 检验类型：InspType 枚举（首件检/巡检/末件检/全检/抽样检/免检）
    /// </summary>
    public int InspType { get; set; }

    /// <summary>
    /// 抽样方案编号
    /// </summary>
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

    /// <summary>
    /// AQL 值
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// 抽检间隔
    /// </summary>
    public int SamplingInterval { get; set; }

    /// <summary>
    /// 存货/物料 ID
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 存货/物料编码
    /// </summary>
    public string InventoryCode { get; set; }

    /// <summary>
    /// 存货/物料名称
    /// </summary>
    public string InventoryName { get; set; }

    /// <summary>
    /// 质检规程名称
    /// </summary>
    public string SipName { get; set; }

    /// <summary>
    /// 状态：SipStatus 枚举
    /// </summary>
    public int SipStatus { get; set; }

    /// <summary>
    /// 质检规程版本
    /// </summary>
    public string SipVersion { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人 ID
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
    /// 审核人 ID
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
    /// 发布人 ID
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
    /// 废止人 ID
    /// </summary>
    public int? ObsoletedBy { get; set; }

    /// <summary>
    /// 废止人姓名
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 废止时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 规程中的检测项目
    /// </summary>
    public List<SipInspItemDto> SipInspItem { get; set; } = new List<SipInspItemDto>();
}
