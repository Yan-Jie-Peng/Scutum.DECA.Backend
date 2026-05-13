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
    /// 抽检间隔类型：SamplingIntervalType 枚举（无/数量/时间）
    /// </summary>
    public int SamplingIntervalType { get; set; }

    /// <summary>
    /// 抽检间隔
    /// </summary>
    public int SamplingInterval { get; set; }
    public string SamplingMethodDesc { get; set; }

    /// <summary>
    /// 抽检数量
    /// </summary>
    public int SamplingSize { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public string SipCode { get; set; }

    public string SipName { get; set; }

    public string SipNo { get; set; }

    /// <summary>
    /// 状态：创建、已审核
    /// </summary>
    public int SipStatus { get; set; }

    public string SipVersion { get; set; }

    public string Memo { get; set; }
    public int OpUserId { get; set; }
    public DateTime OpDateTime { get; set; }

    /// <summary>
    /// 规程属性
    /// </summary>
    public List<SipPropDto> SipProp { get; set; } = new List<SipPropDto>();

    /// <summary>
    /// 规程中的检测项目
    /// </summary>
    public List<SipInspItemDto> SipInspItem { get; set; } = new List<SipInspItemDto>();
}
