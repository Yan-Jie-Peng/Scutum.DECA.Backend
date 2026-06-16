using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 参数定义
/// </summary>
public partial class ParamDto
{
    /// <summary>
    /// 参数 ID
    /// </summary>
    public int ParamId { get; set; }

    /// <summary>
    /// 参数编码
    /// </summary>
    public string ParamCode { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParamName { get; set; }

    /// <summary>
    /// 参数类型
    /// </summary>
    public string ParamType { get; set; }

    /// <summary>
    /// 参数业务类型
    /// </summary>
    public string ParamBizType { get; set; }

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
    public string DataMeasure { get; set; }

    /// <summary>
    /// 数据来源类型
    /// </summary>
    public string DataSrcType { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 参数字典项集合
    /// </summary>
    public virtual ICollection<ParamDictDto> ParamDict { get; set; } = new List<ParamDictDto>();

    /// <summary>
    /// 参数范围项集合
    /// </summary>
    public virtual ICollection<ParamRangeDto> ParamRange { get; set; } = new List<ParamRangeDto>();
}
