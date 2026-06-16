using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 访问控制权限
    /// </summary>
    public partial class AclDto
    {
        /// <summary>
        /// 访问控制权限主键
        /// </summary>
        public int AclId { get; set; }

        /// <summary>
        /// 访问者类型（User、Role）
        /// </summary>
        public string VisitorType { get; set; }

        /// <summary>
        /// 访问者 ID
        /// </summary>
        public int VisitorId { get; set; }

        /// <summary>
        /// 访问权限 ID
        /// </summary>
        public int AccessRightId { get; set; }
    }

    /// <summary>
    /// 系统功能访问控制权限
    /// </summary>
    public partial class AclSystemFunctionDto
    {
        /// <summary>
        /// 访问控制权限主键
        /// </summary>
        public int AclId { get; set; }

        /// <summary>
        /// 访问者类型（User、Role）
        /// </summary>
        public string VisitorType { get; set; }

        /// <summary>
        /// 访问者 ID
        /// </summary>
        public int VisitorId { get; set; }

        /// <summary>
        /// 访问权限 ID
        /// </summary>
        public int AccessRightId { get; set; }

        /// <summary>
        /// 系统模块编号
        /// </summary>
        public string SystemModuleCode { get; set; }

        /// <summary>
        /// 系统功能编号
        /// </summary>
        public string SystemFunctionCode {  get; set; }

        /// <summary>
        /// 系统权限编号
        /// </summary>
        public string SystemRightCode { get; set; }
    }

    /// <summary>
    /// 访问者信息
    /// </summary>
    public class VisitorDto
    {
        /// <summary>
        /// 访问者 ID
        /// </summary>
        public int VisitorId { get; set; }

        /// <summary>
        /// 访问者名称
        /// </summary>
        public string VisitorName { get; set; }

        /// <summary>
        /// 访问者类型（User、Role）
        /// </summary>
        public string VisitorType { get; set; }
    }
}
