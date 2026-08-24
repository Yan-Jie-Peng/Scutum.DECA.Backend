using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Sip检验项目
/// </summary>
public partial class SipInspItem
{
    public int SipInspItemId { get; set; }

    public int SipId { get; set; }

    /// <summary>
    /// 尺寸，外观，功能，性能，包装
    /// </summary>
    public int InspItemType { get; set; }

    /// <summary>
    /// 检测项目序号
    /// </summary>
    public int InspItemSn { get; set; }

    /// <summary>
    /// 检测项目名称
    /// </summary>
    public string InspItemName { get; set; }

    /// <summary>
    /// 值类型
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 值精度
    /// </summary>
    public int ValuePrecision { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string ValueDefault { get; set; }

    /// <summary>
    /// 规格要求
    /// </summary>
    public string Specification { get; set; }

    /// <summary>
    /// 测量设备
    /// </summary>
    public string MeasurementDevice { get; set; }

    /// <summary>
    /// 检验方法描述
    /// </summary>
    public string InspMethodDesc { get; set; }

    /// <summary>
    /// 目标值
    /// </summary>
    public string NominalValue { get; set; }

    /// <summary>
    /// 下限LSL
    /// </summary>
    public string LslValue { get; set; }

    /// <summary>
    /// 上限USL
    /// </summary>
    public string UslValue { get; set; }

    /// <summary>
    /// 单位符号
    /// </summary>
    public string UnitSymbol { get; set; }

    /// <summary>
    /// 接受质量限
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// Ac接受限
    /// </summary>
    public int AcceptPoint { get; set; }

    /// <summary>
    /// Re拒收限
    /// </summary>
    public int RejectPoint { get; set; }

    /// <summary>
    /// 是否过程控制项目，默认False
    /// </summary>
    public bool IsSpcItem { get; set; }

    public bool IsKey { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InspOrderDetail> InspOrderDetail { get; set; } = new List<InspOrderDetail>();

    public virtual Sip Sip { get; set; }
}
