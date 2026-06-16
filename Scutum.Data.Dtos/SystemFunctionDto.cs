using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 系统功能
    /// </summary>
    public partial class SystemFunctionDto
    {
        /// <summary>
        /// 系统功能 ID
        /// </summary>
        public int SystemFunctionId { get; set; }

        /// <summary>
        /// 系统模块 ID
        /// </summary>
        public int SystemModuleId { get; set; }

        /// <summary>
        /// 系统模块编码
        /// </summary>
        public string SystemModuleCode { get; set; }

        /// <summary>
        /// 系统模块名称
        /// </summary>
        public string SystemModuleName { get; set; }

        /// <summary>
        /// 系统功能编码
        /// </summary>
        public string SystemFunctionCode { get; set; }

        /// <summary>
        /// 系统功能名称
        /// </summary>
        public string SystemFunctionName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 权限编码列表
        /// </summary>
        public IList<string> Rights { get; set; } = new List<string>();

        /// <summary>
        /// 系统权限集合
        /// </summary>
        public virtual ICollection<SystemRightDto> SystemRight { get; set; } = new HashSet<SystemRightDto>();
    }
}
