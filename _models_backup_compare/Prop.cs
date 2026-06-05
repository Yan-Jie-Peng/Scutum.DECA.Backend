using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Property特性（Prop 外属性）
/// </summary>
public partial class Prop
{
    public int PropId { get; set; }

    public string PropCode { get; set; }

    public string PropName { get; set; }

    /// <summary>
    /// 默认为空、预留；它决定了业务行为；例如Attribute、Property；
    /// </summary>
    public int PropType { get; set; }

    /// <summary>
    /// 业务类型：Equipment设备、Meter仪表、Inventory存货
    /// </summary>
    public int PropBizType { get; set; }

    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string ValueDefault { get; set; }

    /// <summary>
    /// 默认为空，预留作为连续与离散数据用途；它决定了分析方法；
    /// </summary>
    public int DataType { get; set; }

    /// <summary>
    /// 默认为空、预留作为定类、定序、定距、定比用途；它决定计算方法；
    /// </summary>
    public int DataMeasure { get; set; }

    /// <summary>
    /// Input输入、Enum枚举、Range范围
    /// </summary>
    public int DataSrcType { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<DigitalEntityPropItem> DigitalEntityPropItem { get; set; } = new List<DigitalEntityPropItem>();

    public virtual ICollection<DigitalEntityPropTmpl> DigitalEntityPropTmpl { get; set; } = new List<DigitalEntityPropTmpl>();

    public virtual ICollection<InspOrderPropItem> InspOrderPropItem { get; set; } = new List<InspOrderPropItem>();

    public virtual ICollection<InventoryPropItem> InventoryPropItem { get; set; } = new List<InventoryPropItem>();

    public virtual ICollection<InventoryPropTmpl> InventoryPropTmpl { get; set; } = new List<InventoryPropTmpl>();

    public virtual ICollection<MfgOrderPropItem> MfgOrderPropItem { get; set; } = new List<MfgOrderPropItem>();

    public virtual ICollection<MfgOrderPropTmpl> MfgOrderPropTmpl { get; set; } = new List<MfgOrderPropTmpl>();

    public virtual ICollection<PropDict> PropDict { get; set; } = new List<PropDict>();

    public virtual ICollection<PropRange> PropRange { get; set; } = new List<PropRange>();

    public virtual ICollection<SipProp> SipProp { get; set; } = new List<SipProp>();
}
