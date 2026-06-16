using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 消息删除记录
/// </summary>
public partial class MsgDeleteRecordDto
{
    /// <summary>
    /// 删除记录标识
    /// </summary>
    public int MsgDeleteRecordId { get; set; }

    /// <summary>
    /// 消息标识
    /// </summary>
    public int MsgId { get; set; }

    /// <summary>
    /// 删除时间
    /// </summary>
    public DateTime DeleteDateTime { get; set; }

    /// <summary>
    /// 删除人用户标识
    /// </summary>
    public int DeleteUserId { get; set; }
}
