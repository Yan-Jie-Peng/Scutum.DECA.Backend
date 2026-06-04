using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验项目
/// </summary>
public partial class InspItem
{
    public int InspItemId { get; set; }

    /// <summary>
    /// 尺寸，外观，功能，性能，包装
    /// </summary>
    public int InspItemType { get; set; }

    /// <summary>
    /// Attribute计数型 、Variable 计量型，用ValueType进行对照
    /// </summary>
    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string ValueDefault { get; set; }

    public string InspItemCode { get; set; }

    public string InspItemName { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InspItemDefect> InspItemDefect { get; set; } = new List<InspItemDefect>();

    public virtual ICollection<InspOrderItem> InspOrderItem { get; set; } = new List<InspOrderItem>();

    public virtual ICollection<SipInspItem> SipInspItem { get; set; } = new List<SipInspItem>();
}
