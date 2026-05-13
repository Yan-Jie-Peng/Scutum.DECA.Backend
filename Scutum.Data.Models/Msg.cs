using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 消息
/// </summary>
public partial class Msg
{
    public int MsgId { get; set; }

    /// <summary>
    /// 消息类型：广播、点对点、*报警
    /// </summary>
    public int MsgType { get; set; }

    /// <summary>
    /// 收发类型
    /// </summary>
    public int MsgRsType { get; set; }

    public int MsgGrade { get; set; }

    public int MsgBizTypeId { get; set; }

    public string MsgTitle { get; set; }

    public string MsgContent { get; set; }

    public int SenderUserId { get; set; }

    public DateTime SenderDateTime { get; set; }

    public virtual MsgBizType MsgBizType { get; set; }

    public virtual ICollection<MsgCcRecipient> MsgCcRecipient { get; set; } = new List<MsgCcRecipient>();

    public virtual ICollection<MsgDeleteRecord> MsgDeleteRecord { get; set; } = new List<MsgDeleteRecord>();

    public virtual ICollection<MsgReadRecord> MsgReadRecord { get; set; } = new List<MsgReadRecord>();

    public virtual ICollection<MsgReceiveRecord> MsgReceiveRecord { get; set; } = new List<MsgReceiveRecord>();

    public virtual ICollection<MsgRecipient> MsgRecipient { get; set; } = new List<MsgRecipient>();

    public virtual ICollection<MsgReplyRecord> MsgReplyRecordMsg { get; set; } = new List<MsgReplyRecord>();

    public virtual ICollection<MsgReplyRecord> MsgReplyRecordOriginalMsg { get; set; } = new List<MsgReplyRecord>();
}
