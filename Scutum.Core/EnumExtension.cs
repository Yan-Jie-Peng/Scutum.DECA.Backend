using System;

namespace Scutum.Core
{
    /// <summary>
    /// 枚举 扩展类
    /// </summary>
    public static class EnumExtension
    {
        /// <summary>
        /// 枚举转数值
        /// </summary>
        /// <param name="enum">枚举值</param>
        /// <returns></returns>
        public static int ToInt32(this Enum @enum)
        {
            return Convert.ToInt32(@enum);
        }
    }
}
