using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 系统设置
    /// </summary>
    public partial class SystemSettingDto
    {
        /// <summary>
        /// 键标识
        /// </summary>
        public int KeyId { get; set; }
        /// <summary>
        /// 键类型
        /// </summary>
        public string KeyType { get; set; }
        /// <summary>
        /// 键名称
        /// </summary>
        public string KeyName { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public string KeyValue { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
    }
}
