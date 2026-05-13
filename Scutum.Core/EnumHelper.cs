using Scutum.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Scutum.Core
{
    /// <summary>
    /// 枚举类型的帮助类
    /// </summary>
    public static class EnumHelper
    {
        /// <summary>
        /// 将指定枚举类型转换成List，用来绑定DropDownList
        /// </summary>
        /// <typeparam name="T">枚举类型的基础型</typeparam>
        /// <param name="enumType">枚举类型</param>
        /// <param name="excludes">排除的枚举类型集合（基础型集合）</param>
        /// <param name="func">枚举类型对应的文字描述</param>
        /// <returns></returns>
        public static Dictionary<string, string> ConvertEnumToList<T>(Type enumType, IEnumerable<T> excludes = null, Func<T, string, string> func = null)
        {
            if (enumType.IsEnum == false) { return null; }
            var list = new Dictionary<string, string>();
            FieldInfo[] fields = enumType.GetFields();
            string strText = string.Empty;
            string strValue = string.Empty;
            T rawValue = default;
            foreach (FieldInfo field in fields)
            {
                if (!field.FieldType.IsEnum) continue;
                //strValue = Convert.ChangeType(enumType.InvokeMember(field.Name, BindingFlags.GetField, null, null, null), typeof(T)).ToString();
                strValue = field.GetRawConstantValue().ToString();
                rawValue = (T)field.GetRawConstantValue();
                if (excludes != null && excludes.Any(o => o.Equals(rawValue)))
                {
                    continue;
                }
                if (func != null)
                {
                    strText = func(rawValue, "");
                }
                else
                {
                    Enum objEnum = Enum.Parse(enumType, field.Name) as Enum;
                    strText = GetEnumDescription(objEnum);
                    if (strText == field.Name)
                    {
                        strText = GetEnumDisplay(objEnum);
                    }
                }
                list.Add(strValue, strText);
            }
            return list;
        }

        public static List<EnumEntry<TEnum, TRaw>> ConvertEnumToEntryList<TEnum, TRaw>(IEnumerable<TEnum> excludes = null)
        {
            var enumType = typeof(TEnum);
            var list = new List<EnumEntry<TEnum, TRaw>>();
            if (enumType.IsEnum == false) return list;

            TEnum[] aryEnum = Enum.GetValues(enumType) as TEnum[];
            if (aryEnum == null) return list;

            var lstEnums = aryEnum;
            if (excludes != null)
            {
                lstEnums = aryEnum.Except(excludes).ToArray();
            }
            //
            foreach (var item in lstEnums)
            {
                string strEnum = item.ToString();
                TRaw rawVal = (TRaw)Convert.ChangeType(item, typeof(TRaw));
                Enum objEnum = Enum.Parse(enumType, strEnum) as Enum;
                var entry = new EnumEntry<TEnum, TRaw>(item, rawVal, strEnum);
                var disObj = GetEnumDisplayAttributs(objEnum);
                DisplayAttribute displayAttr = null;
                if (disObj != null)
                {
                    displayAttr = disObj.FirstOrDefault();
                }
                if (displayAttr != null)
                {
                    entry.DisplayName = displayAttr.GetName();
                    entry.DisplayShortName = displayAttr.GetShortName();
                    entry.DisplayDescription = displayAttr.GetDescription();
                    entry.DisplayOrder = displayAttr.GetOrder() ?? 0;
                }

                list.Add(entry);
            }

            list = list.OrderBy(l => l.RawValue).ToList();
            return list;
        }

        /// <summary>
        /// 获取EnumEntry元素简称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T1"></typeparam>
        /// <param name="enums"></param>
        /// <param name="code">编码</param>
        /// <returns></returns>
        public static string GetEnumShortNameByCode<T, T1>(List<EnumEntry<T, T1>> enums, string code, string spliteSChar = "[", string spliteEChar = "]")
        {
            var value = string.Empty;
            if (enums != null)
            {
                var selectedValue = enums.FirstOrDefault(o => o.DisplayName == code);
                if (selectedValue != null)
                    value = spliteSChar + selectedValue.DisplayShortName + spliteEChar;
            }
            return value;
        }

        /// <summary>
        /// 取得枚举类型的说明文字
        /// </summary>
        /// <param name="objEnum"></param>
        /// <returns></returns>
        public static string GetEnumDescription(Enum objEnum)
        {
            Type typeDescription = typeof(DescriptionAttribute);
            Type typeField = objEnum.GetType();
            string strDesc = string.Empty;
            try
            {
                FieldInfo field = typeField.GetField(objEnum.ToString());
                var arr = field.GetCustomAttributes(typeDescription, true);
                if (arr.Length > 0)
                {
                    strDesc = (arr[0] as DescriptionAttribute).Description;
                }
                else
                {
                    strDesc = field.Name;
                }
            }
            catch
            {
                strDesc = string.Empty;
            }

            return strDesc;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objEnum"></param>
        /// <param name="flag">默认值为0.获取Display属性Name值，否则获取Descriptiom</param>
        /// <returns></returns>
        public static string GetEnumDisplay(Enum objEnum, int flag = 0)
        {
            var typeDisplayName = typeof(DisplayAttribute);
            var typeField = objEnum.GetType();
            string strDesc = string.Empty;
            try
            {
                FieldInfo field = typeField.GetField(objEnum.ToString());
                var arr = field.GetCustomAttributes(typeDisplayName, true);
                if (arr.Length > 0)
                {
                    var displayAttribute = arr[0] as DisplayAttribute;
                    if (displayAttribute != null)
                        strDesc = flag == 0 ? displayAttribute.Name : displayAttribute.Description;
                }
                else
                {
                    strDesc = field.Name;
                }
            }
            catch
            {
                strDesc = string.Empty;
            }

            return strDesc;
        }

        /// <summary>
        /// 取得枚举类型的Display属性
        /// </summary>
        /// <param name="objEnum"></param>
        /// <returns></returns>
        public static DisplayAttribute[] GetEnumDisplayAttributs(Enum objEnum)
        {
            var typeDisplayName = typeof(DisplayAttribute);
            var typeField = objEnum.GetType();
            try
            {
                var field = typeField.GetField(objEnum.ToString());
                var arr = field.GetCustomAttributes(typeDisplayName, true);
                return arr.OfType<DisplayAttribute>().ToArray();
            }
            catch
            {
                return new DisplayAttribute[0];
            }
        }

        /// <summary>
        /// 把值转换为相应的枚举类型
        /// </summary>
        /// <typeparam name="T">枚举类型</typeparam>
        /// <param name="rawVal">值</param>
        /// <param name="defVal">默认值</param>
        /// <returns></returns>
        public static T ConvertToEnum<T>(string rawVal, T defVal = default) where T : struct
        {
            T objEnum;
            Type typeEnum = typeof(T);
            if (string.IsNullOrEmpty(rawVal)) return defVal;
            //objEnum = (T)Enum.Parse(typeEnum, rawVal.ToString());
            if (!Enum.TryParse(rawVal, out objEnum) || !Enum.IsDefined(typeEnum, objEnum))
            {
                objEnum = defVal;
            }
            return objEnum;
        }
    }

}
