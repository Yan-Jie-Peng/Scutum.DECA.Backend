using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 参数报警设置
/// </summary>
public partial class ParamAlarmSettingDto
{
    /// <summary>
    /// 参数报警设置主键 ID
    /// </summary>
    public int ParamAlarmSettingId { get; set; }

    /// <summary>
    /// 报警源 ID
    /// </summary>
    public int AlarmSourceId { get; set; }

    /// <summary>
    /// 报警源类型
    /// </summary>
    public int AlarmSourceType { get; set; }

    /// <summary>
    /// 报警源名称
    /// </summary>
    public string AlarmSourceName { get; set; }

    /// <summary>
    /// 报警 ID
    /// </summary>
    public int AlarmId { get; set; }

    /// <summary>
    /// 报警类型
    /// </summary>
    public int AlarmType { get; set; }

    /// <summary>
    /// 计数持续时间
    /// </summary>
    public int CountDuration { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 参数来源
    /// </summary>
    public int ParamSource { get; set; }

    /// <summary>
    /// 参数来源 ID
    /// </summary>
    public int ParamSourceId { get; set; }

    /// <summary>
    /// 参数数字实体 ID
    /// </summary>
    public int ParamDigitalEntityId { get; set; }

    /// <summary>
    /// 参数来源名称
    /// </summary>
    public string ParamSourceName { get; set; }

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
    /// 比较方式
    /// </summary>
    public int CompareMethod { get; set; }

    /// <summary>
    /// 阈值
    /// </summary>
    public string Threshold { get; set; }

    /// <summary>
    /// 标签 ID
    /// </summary>
    public int TagId { get; set; }
}
