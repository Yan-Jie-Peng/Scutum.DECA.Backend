using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 消息接收人
/// </summary>
public partial class MsgRecipientDto
{
    /// <summary>
    /// 接收人标识
    /// </summary>
    public int MsgRecipientId { get; set; }

    /// <summary>
    /// 消息标识
    /// </summary>
    public int MsgId { get; set; }

    /// <summary>
    /// 接收人用户标识
    /// </summary>
    public int RecipientId { get; set; }
}
