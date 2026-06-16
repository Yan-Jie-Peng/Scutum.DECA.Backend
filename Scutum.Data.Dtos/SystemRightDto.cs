using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 系统权限
    /// </summary>
    public partial class SystemRightDto
    {
        /// <summary>
        /// 系统权限 ID
        /// </summary>
        public int SystemRightId { get; set; }

        /// <summary>
        /// 系统功能 ID
        /// </summary>
        public int SystemFunctionId { get; set; }

        /// <summary>
        /// 系统权限编码
        /// </summary>
        public string SystemRightCode { get; set; }

        /// <summary>
        /// 系统权限名称
        /// </summary>
        public string SystemRightName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
    }
}
