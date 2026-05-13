using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class UserRoleDto
    {
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
