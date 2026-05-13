namespace Scutum.Core
{
    /// <summary>
    /// 枚举Entry
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <typeparam name="TRaw">枚举类型的基础类型</typeparam>
    public class EnumEntry<TEnum, TRaw>
    {
        public EnumEntry(TEnum value, TRaw raw, string strEnum)
        {
            EnumValue = value;
            RawValue = raw;
            EnumString = strEnum;
        }

        /// <summary>
        /// 基础数值类型
        /// </summary>
        public TRaw RawValue { get; set; }
        /// <summary>
        /// 原始枚举类型
        /// </summary>
        public TEnum EnumValue { get; set; }
        /// <summary>
        /// 枚举类型字符串表示
        /// </summary>
        public string EnumString { get; set; }
        /// <summary>
        /// 枚举类型的本地字符串名称(DisplayAttribute.Name)
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// 枚举类型的本地字符串简称(DisplayAttribute.ShortName)
        /// </summary>
        public string DisplayShortName { get; set; }
        /// <summary>
        /// 枚举类型的排序(DisplayAttribute.Order)
        /// </summary>
        public int DisplayOrder { get; set; }
        /// <summary>
        /// 枚举类型的本地字符串说明(DisplayAttribute.Description)
        /// </summary>
        public string DisplayDescription { get; set; }
    }

}
