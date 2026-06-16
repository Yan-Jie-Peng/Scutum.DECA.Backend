using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 消息业务类型
    /// </summary>
    public class MsgBizTypeDto
    {
        /// <summary>
        /// 消息业务类型标识
        /// </summary>
        public int MsgBizTypeId { get; set; }

        /// <summary>
        /// 消息业务类型编码
        /// </summary>
        public string MsgBizTypeCode { get; set; }

        /// <summary>
        /// 消息业务类型名称
        /// </summary>
        public string MsgBizTypeName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
