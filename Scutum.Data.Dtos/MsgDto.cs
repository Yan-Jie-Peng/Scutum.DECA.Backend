using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 系统消息
    /// </summary>
    public class MsgDto
    {
        /// <summary>
        /// 消息标识
        /// </summary>
        public int MsgId { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public int MsgType { get; set; }

        /// <summary>
        /// 消息资源类型
        /// </summary>
        public int MsgRsType { get; set; }

        /// <summary>
        /// 消息等级
        /// </summary>
        public int MsgGrade { get; set; }

        /// <summary>
        /// 消息业务类型标识
        /// </summary>
        public int MsgBizTypeId { get; set; }

        /// <summary>
        /// 消息业务类型名称
        /// </summary>
        public string MsgBizTypeName { get; set; }

        /// <summary>
        /// 消息标题
        /// </summary>
        public string MsgTitle { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string MsgContent { get; set; }

        /// <summary>
        /// 发送人用户标识
        /// </summary>
        public int SenderUserId { get; set; }

        /// <summary>
        /// 发送人姓名
        /// </summary>
        public string SenderUserName { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SenderDateTime { get; set; }

        /// <summary>
        /// 消息接收记录列表
        /// </summary>
        public virtual IList<MsgReceiveRecordDto> MsgReceiveRecord { get; set; } = new List<MsgReceiveRecordDto>();
    }
}
