using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Tag
{
    public int TagId { get; set; }

    public int DeviceId { get; set; }

    /// <summary>
    /// IO\User\Calculation\Aggregation\System
    /// </summary>
    public int TagType { get; set; }

    /// <summary>
    /// 标记名称
    /// </summary>
    public string TagName { get; set; }

    /// <summary>
    /// 标记标题
    /// </summary>
    public string TagTopic { get; set; }

    /// <summary>
    /// 标记地址
    /// </summary>
    public string TagAddress { get; set; }

    /// <summary>
    /// RealTime实时计算/Continues连续计算
    /// </summary>
    public int CalcMethod { get; set; }

    /// <summary>
    /// 计算点表达式
    /// </summary>
    public string CalcExpression { get; set; }

    /// <summary>
    /// 读写类型
    /// </summary>
    public int RwType { get; set; }

    /// <summary>
    /// 值类型（浮点型，默认保留两位有效数字）
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string DefaultValue { get; set; }

    /// <summary>
    /// OnChange变化上报、OnPeriod周期上报、OnTime定时上报
    /// </summary>
    public int UploadMethod { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<AlarmIoHandler> AlarmIoHandler { get; set; } = new List<AlarmIoHandler>();

    public virtual Device Device { get; set; }

    public virtual ICollection<DigitalEntityParamItem> DigitalEntityParamItem { get; set; } = new List<DigitalEntityParamItem>();

    public virtual ICollection<HaltExecPolicy> HaltExecPolicy { get; set; } = new List<HaltExecPolicy>();

    public virtual ICollection<ProcedureTag> ProcedureTag { get; set; } = new List<ProcedureTag>();

    public virtual ICollection<RecipeParamItem> RecipeParamItem { get; set; } = new List<RecipeParamItem>();
}
