using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 消息接收记录
/// </summary>
public partial class MsgReceiveRecordDto
{
    /// <summary>
    /// 接收记录标识
    /// </summary>
    public int MsgReceiveRecordId { get; set; }

    /// <summary>
    /// 消息标识
    /// </summary>
    public int MsgId { get; set; }

    /// <summary>
    /// 接收人用户标识
    /// </summary>
    public int ReceiveUserId { get; set; }

    /// <summary>
    /// 接收时间
    /// </summary>
    public DateTime ReceiveDateTime { get; set; }
}
