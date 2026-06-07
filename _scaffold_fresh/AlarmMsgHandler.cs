using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AlarmMsgHandler
{
    public int AlarmMsgHandlerId { get; set; }

    public int AlarmId { get; set; }

    public int MsgBizTypeId { get; set; }

    /// <summary>
    /// 默认Alarm
    /// </summary>
    public int MsgType { get; set; }

    /// <summary>
    /// 消息级别
    /// </summary>
    public int MsgGrade { get; set; }

    /// <summary>
    /// 默认为：{AlarmSourceName}报警
    /// </summary>
    public string MsgTitleFormat { get; set; }

    /// <summary>
    /// 采用{占位符}排版
    /// </summary>
    public string MsgContentFormat { get; set; }

    public virtual Alarm Alarm { get; set; }

    public virtual ICollection<AlarmMsgToUser> AlarmMsgToUser { get; set; } = new List<AlarmMsgToUser>();

    public virtual MsgBizType MsgBizType { get; set; }
}
