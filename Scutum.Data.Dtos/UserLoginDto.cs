using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class UserLoginDto
    {

        public int UserId { get; set; }

        public string UserCode { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }
        public string Telephone { get; set; }
        public string MobilePhone { get; set; }
        public string EMail { get; set; }
        public string Memo { get; set; }
        public string RoleName { get; set; }
        public string token { get; set; }
        public string Authorization { get; set; }
        public int StaffId { get; set; }
    }
}
