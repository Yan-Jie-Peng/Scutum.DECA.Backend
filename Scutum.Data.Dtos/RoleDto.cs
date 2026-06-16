using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 角色
    /// </summary>
    public partial class RoleDto
    {
        /// <summary>
        /// 角色 ID
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 用户角色关联集合
        /// </summary>
        public virtual IList<UserRoleDto> UserRole { get; set; } = new List<UserRoleDto>();
    }
}
