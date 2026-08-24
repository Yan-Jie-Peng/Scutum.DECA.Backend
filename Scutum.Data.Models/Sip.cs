using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Sip
{
    public int SipId { get; set; }

    /// <summary>
    /// 规程类型：来料检IQC、过程检IPQC、终检FQC、出货检OQC
    /// </summary>
    public int SipType { get; set; }

    /// <summary>
    /// 检验类型：首件First Article Inspection、巡检Patrol Inspection、末件Last Article Inspection、全检Full Inspection、抽样检Sampling Inspection、*免检Exemption Inspection
    /// </summary>
    public int InspType { get; set; }

    /// <summary>
    /// 检验方案
    /// </summary>
    public string SamplingPlanNo { get; set; }

    /// <summary>
    /// 抽样类型：0，None，1，ByLot按批；2，ByTime定时；3，AQL可接受质量限
    /// </summary>
    public int SamplingType { get; set; }

    /// <summary>
    /// 样本数量
    /// </summary>
    public int SampleSize { get; set; }

    /// <summary>
    /// 检验等级：S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ
    /// </summary>
    public int InspLevel { get; set; }

    /// <summary>
    /// Acceptable Quality Limit
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// 抽检间隔：Defalult 0
    /// </summary>
    public int SamplingInterval { get; set; }

    public int InventoryId { get; set; }

    /// <summary>
    /// SIP名称
    /// </summary>
    public string SipName { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-废止Obsolete
    /// </summary>
    public int SipStatus { get; set; }

    public string SipVersion { get; set; }

    public string DrawingVersion { get; set; }

    public DateTime DesignedAt { get; set; }

    public int DesignedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string Memo { get; set; }

    public virtual User DesignedByNavigation { get; set; }

    public virtual ICollection<InspOrder> InspOrder { get; set; } = new List<InspOrder>();

    public virtual Inventory Inventory { get; set; }

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual User ReleasedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual ICollection<SipInspItem> SipInspItem { get; set; } = new List<SipInspItem>();
}
