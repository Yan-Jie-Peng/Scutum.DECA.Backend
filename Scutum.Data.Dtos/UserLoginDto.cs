using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 用户登录信息
    /// </summary>
    public partial class UserLoginDto
    {

        /// <summary>
        /// 用户Id
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 用户编码
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 固定电话
        /// </summary>
        public string Telephone { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string MobilePhone { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string EMail { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 访问令牌
        /// </summary>
        public string token { get; set; }

        /// <summary>
        /// 授权信息
        /// </summary>
        public string Authorization { get; set; }

        /// <summary>
        /// 员工Id
        /// </summary>
        public int StaffId { get; set; }

        public int DeptId { get; set; }

        public string DeptCode { get; set; }

        public string DeptName { get; set; }
    }
}
