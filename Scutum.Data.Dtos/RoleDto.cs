using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class RoleDto
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Memo { get; set; }

        public virtual IList<UserRoleDto> UserRole { get; set; } = new List<UserRoleDto>();
    }
}
