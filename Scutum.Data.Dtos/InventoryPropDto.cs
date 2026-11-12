using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 物料属性
/// </summary>
public partial class InventoryPropDto
{
    /// <summary>
    /// 物料属性标识
    /// </summary>
    public int InventoryPropId { get; set; }

    /// <summary>
    /// 物料标识
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 属性标识
    /// </summary>
    public int PropId { get; set; }

    /// <summary>
    /// 属性编码
    /// </summary>
    public string PropCode { get; set; }

    /// <summary>
    /// 属性名称
    /// </summary>
    public string PropName { get; set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public string PropValue { get; set; }
}
