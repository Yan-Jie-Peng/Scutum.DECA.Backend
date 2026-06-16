using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 消息抄送接收人
/// </summary>
public partial class MsgCcRecipientDto
{
    /// <summary>
    /// 抄送接收人标识
    /// </summary>
    public int MsgCcRecipientId { get; set; }

    /// <summary>
    /// 消息标识
    /// </summary>
    public int MsgId { get; set; }

    /// <summary>
    /// 接收人标识
    /// </summary>
    public int RecipientId { get; set; }
}
