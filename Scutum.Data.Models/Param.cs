using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Parameter参数（Param动态）
/// 
/// </summary>
public partial class Param
{
    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    /// <summary>
    /// 默认为空、预留；
    /// </summary>
    public string ParamType { get; set; }

    /// <summary>
    /// 业务类型：Equipment设备、Meter仪表、Inspection检验
    /// </summary>
    public string ParamBizType { get; set; }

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
    public string DataMeasure { get; set; }

    /// <summary>
    /// Input输入、Enum枚举、Range范围
    /// </summary>
    public string DataSrcType { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<AndonAlarmSetting> AndonAlarmSetting { get; set; } = new List<AndonAlarmSetting>();

    public virtual ICollection<DigitalEntityParamItem> DigitalEntityParamItem { get; set; } = new List<DigitalEntityParamItem>();

    public virtual ICollection<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmpl>();

    public virtual ICollection<ParamAlarmSetting> ParamAlarmSetting { get; set; } = new List<ParamAlarmSetting>();

    public virtual ICollection<ParamDict> ParamDict { get; set; } = new List<ParamDict>();

    public virtual ICollection<ParamRange> ParamRange { get; set; } = new List<ParamRange>();

    public virtual ICollection<ProcedureTag> ProcedureTag { get; set; } = new List<ProcedureTag>();

    public virtual ICollection<RecipeParamItem> RecipeParamItem { get; set; } = new List<RecipeParamItem>();

    public virtual ICollection<RoutingParamAsgmt> RoutingParamAsgmt { get; set; } = new List<RoutingParamAsgmt>();

    public virtual ICollection<TuningParamItem> TuningParamItem { get; set; } = new List<TuningParamItem>();
}
