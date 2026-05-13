using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class UserDto
    {
        public int UserId { get; set; }
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Telephone { get; set; }
        public string MobilePhone { get; set; }
        public string EMail { get; set; }
        public bool IsEnable { get; set; }
        public bool IsDelete { get; set; }
        public string Memo { get; set; }
    }
}
