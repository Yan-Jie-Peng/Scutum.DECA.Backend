using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class AlarmMsgHandlerDto
{
    public int AlarmMsgHandlerId { get; set; }

    public int AlarmId { get; set; }

    public int MsgType { get; set; }

    public int MsgGrade { get; set; }

    public int MsgBizTypeId { get; set; }

    public string MsgBizTypeName { get; set; }

    public string MsgTitleFormat { get; set; }

    public string MsgContentFormat { get; set; }

    public virtual ICollection<AlarmMsgToUserDto> AlarmMsgToUser { get; set; } = new List<AlarmMsgToUserDto>();
}
