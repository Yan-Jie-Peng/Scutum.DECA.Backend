using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 报警 IO 输出处理配置
/// </summary>
public partial class AlarmIoHandlerDto
{
    /// <summary>
    /// 报警 IO 处理主键
    /// </summary>
    public int AlarmIoHandlerId { get; set; }

    /// <summary>
    /// 报警 ID
    /// </summary>
    public int AlarmId { get; set; }

    /// <summary>
    /// 标签 ID
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 标签全名
    /// </summary>
    public string TagFullName { get; set; }

    /// <summary>
    /// 标签输出值
    /// </summary>
    public string TagValue { get; set; }
}
