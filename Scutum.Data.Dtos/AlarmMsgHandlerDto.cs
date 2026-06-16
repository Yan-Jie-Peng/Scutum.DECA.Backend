using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 报警消息通知处理配置
/// </summary>
public partial class AlarmMsgHandlerDto
{
    /// <summary>
    /// 报警消息处理主键
    /// </summary>
    public int AlarmMsgHandlerId { get; set; }

    /// <summary>
    /// 报警 ID
    /// </summary>
    public int AlarmId { get; set; }

    /// <summary>
    /// 消息类型（默认 Alarm）
    /// </summary>
    public int MsgType { get; set; }

    /// <summary>
    /// 消息级别
    /// </summary>
    public int MsgGrade { get; set; }

    /// <summary>
    /// 消息业务类型 ID
    /// </summary>
    public int MsgBizTypeId { get; set; }

    /// <summary>
    /// 消息业务类型名称
    /// </summary>
    public string MsgBizTypeName { get; set; }

    /// <summary>
    /// 消息标题格式（默认为：{AlarmSourceName}报警）
    /// </summary>
    public string MsgTitleFormat { get; set; }

    /// <summary>
    /// 消息内容格式（采用{占位符}排版）
    /// </summary>
    public string MsgContentFormat { get; set; }

    /// <summary>
    /// 消息接收用户集合
    /// </summary>
    public virtual ICollection<AlarmMsgToUserDto> AlarmMsgToUser { get; set; } = new List<AlarmMsgToUserDto>();
}
