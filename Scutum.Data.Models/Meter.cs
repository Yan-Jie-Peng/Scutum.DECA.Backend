using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 仪表类型：电表、流量计
/// </summary>
public partial class Meter
{
    public int MeterId { get; set; }

    public int EnergyId { get; set; }

    public int DigitalEntityId { get; set; }

    public string MeterCode { get; set; }

    public string MeterName { get; set; }

    /// <summary>
    /// 是否通过数据采集统计能耗
    /// </summary>
    public bool IsManual { get; set; }

    public bool IsVirtual { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public virtual DigitalEntity DigitalEntity { get; set; }

    public virtual Energy Energy { get; set; }

    public virtual ICollection<EnergyStageMeter> EnergyStageMeter { get; set; } = new List<EnergyStageMeter>();

    public virtual ICollection<MeterAreaAsgmt> MeterAreaAsgmt { get; set; } = new List<MeterAreaAsgmt>();

    public virtual ICollection<MeterCenterAsgmt> MeterCenterAsgmt { get; set; } = new List<MeterCenterAsgmt>();

    public virtual ICollection<MeterHhrAgg> MeterHhrAgg { get; set; } = new List<MeterHhrAgg>();

    public virtual ICollection<MeterNode> MeterNodeCurrentMeter { get; set; } = new List<MeterNode>();

    public virtual ICollection<MeterNode> MeterNodeParentMeter { get; set; } = new List<MeterNode>();

    public virtual ICollection<MeterSiteAsgmt> MeterSiteAsgmt { get; set; } = new List<MeterSiteAsgmt>();

    public virtual ICollection<MeterToSupplier> MeterToSupplier { get; set; } = new List<MeterToSupplier>();
}
