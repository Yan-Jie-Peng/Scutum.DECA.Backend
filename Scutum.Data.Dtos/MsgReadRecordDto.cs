using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 消息已读记录
/// </summary>
public partial class MsgReadRecordDto
{
    /// <summary>
    /// 已读记录标识
    /// </summary>
    public int MsgReadRecordId { get; set; }

    /// <summary>
    /// 消息标识
    /// </summary>
    public int MsgId { get; set; }

    /// <summary>
    /// 已读时间
    /// </summary>
    public DateTime ReadDateTime { get; set; }

    /// <summary>
    /// 已读人用户标识
    /// </summary>
    public int ReadUserId { get; set; }
}
