using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 业务类型，质量、设备、安灯
/// </summary>
public partial class MsgBizType
{
    public int MsgBizTypeId { get; set; }

    public string MsgBizTypeCode { get; set; }

    public string MsgBizTypeName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<AlarmMsgHandler> AlarmMsgHandler { get; set; } = new List<AlarmMsgHandler>();

    public virtual ICollection<Msg> Msg { get; set; } = new List<Msg>();
}
