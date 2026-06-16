using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 报警策略
/// </summary>
public partial class AlarmPolicyDto
{
    /// <summary>
    /// 报警策略主键
    /// </summary>
    public int AlarmPolicyId { get; set; }

    /// <summary>
    /// 报警 ID
    /// </summary>
    public int AlarmId { get; set; }

    /// <summary>
    /// 触发类型（time limit exceeded、count limit exceeded）
    /// </summary>
    public int TriggerType { get; set; }

    /// <summary>
    /// 触发阈值
    /// </summary>
    public int TriggerThreshold { get; set; }

    /// <summary>
    /// 交叉上报策略集合
    /// </summary>
    public virtual ICollection<CrossRptPolicyDto> CrossRptPolicy { get; set; } = new List<CrossRptPolicyDto>();

    /// <summary>
    /// 停机执行策略集合
    /// </summary>
    public virtual ICollection<HaltExecPolicyDto> HaltExecPolicy { get; set; } = new List<HaltExecPolicyDto>();
}
