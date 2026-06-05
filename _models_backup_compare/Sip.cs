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
    /// 样本数量
    /// </summary>
    public int SamplingSize { get; set; }

    /// <summary>
    /// 抽样间隔类型：0，None，1，Number定量；2，Time定时；Defalult 0
    /// </summary>
    public int SamplingIntervalType { get; set; }

    /// <summary>
    /// 抽检间隔：Defalult 0
    /// </summary>
    public int SamplingInterval { get; set; }

    /// <summary>
    /// 抽样方法描述
    /// </summary>
    public string SamplingMethodDesc { get; set; }

    public int InventoryId { get; set; }

    /// <summary>
    /// SIP编码
    /// </summary>
    public string SipCode { get; set; }

    /// <summary>
    /// SIP名称
    /// </summary>
    public string SipName { get; set; }

    public int SipStatus { get; set; }

    public string SipVersion { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InspOrder> InspOrder { get; set; } = new List<InspOrder>();

    public virtual Inventory Inventory { get; set; }

    public virtual ICollection<RoutingCheckpointAsgmt> RoutingCheckpointAsgmt { get; set; } = new List<RoutingCheckpointAsgmt>();

    public virtual ICollection<SipInspItem> SipInspItem { get; set; } = new List<SipInspItem>();

    public virtual ICollection<SipProp> SipProp { get; set; } = new List<SipProp>();

    public virtual ICollection<SipTransRcd> SipTransRcd { get; set; } = new List<SipTransRcd>();
}
