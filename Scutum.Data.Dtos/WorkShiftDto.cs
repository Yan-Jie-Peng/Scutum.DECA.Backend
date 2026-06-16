using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 班次
/// </summary>
public partial class WorkShiftDto
{
    /// <summary>
    /// 班次Id
    /// </summary>
    public int WorkShiftId { get; set; }

    /// <summary>
    /// 班次编码
    /// </summary>
    public string WorkShiftCode { get; set; }

    /// <summary>
    /// 班次名称
    /// </summary>
    public string WorkShiftName { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public TimeOnly EndTime { get; set; }

    /// <summary>
    /// 是否跨天
    /// </summary>
    public int IsCrossDay { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
