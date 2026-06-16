using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 消息回复记录
    /// </summary>
    public class MsgReplyRecordDto
    {
        /// <summary>
        /// 回复记录标识
        /// </summary>
        public int MsgReplyRecordId { get; set; }

        /// <summary>
        /// 原消息标识
        /// </summary>
        public int OriginalMsgId { get; set; }

        /// <summary>
        /// 回复消息标识
        /// </summary>
        public int MsgId { get; set; }

        /// <summary>
        /// 回复时间
        /// </summary>
        public DateTime ReplyDateTime { get; set; }

        /// <summary>
        /// 回复人用户标识
        /// </summary>
        public int ReplyUserId { get; set; }

        /// <summary>
        /// 回复标题
        /// </summary>
        public string ReplyTitle { get; set; }

        /// <summary>
        /// 回复内容
        /// </summary>
        public string ReplyContent { get; set; }
    }
}
