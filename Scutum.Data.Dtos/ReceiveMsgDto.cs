using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 接收消息
    /// </summary>
    public class ReceiveMsgDto
    {
        /// <summary>
        /// 消息 ID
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
        /// 消息业务类型 ID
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
        /// 发送人 ID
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
        /// 接收人 ID
        /// </summary>
        public int ReceiveUserId { get; set; }

        /// <summary>
        /// 接收人姓名
        /// </summary>
        public string ReceiveUserName { get; set; }

        /// <summary>
        /// 接收时间
        /// </summary>
        public DateTime ReceiveDateTime { get; set; }

        /// <summary>
        /// 是否已读
        /// </summary>
        public bool HasRead { get; set; }

        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool HasDelete { get; set; }
    }
}
