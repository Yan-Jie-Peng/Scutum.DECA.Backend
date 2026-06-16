using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 属性定义
/// </summary>
public partial class PropDto
{
    /// <summary>
    /// 属性 ID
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
    /// 属性类型
    /// </summary>
    public int PropType { get; set; }

    /// <summary>
    /// 属性业务类型
    /// </summary>
    public int PropBizType { get; set; }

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
    /// 数据类型
    /// </summary>
    public int DataType { get; set; }

    /// <summary>
    /// 计量单位
    /// </summary>
    public int DataMeasure { get; set; }

    /// <summary>
    /// 数据来源类型
    /// </summary>
    public int DataSrcType { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 属性字典项集合
    /// </summary>
    public virtual ICollection<PropDictDto> PropDict { get; set; } = new List<PropDictDto>();

    /// <summary>
    /// 属性范围项集合
    /// </summary>
    public virtual ICollection<PropRangeDto> PropRange { get; set; } = new List<PropRangeDto>();
}
