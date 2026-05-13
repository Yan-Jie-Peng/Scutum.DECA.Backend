using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Scutum.Core
{
    public class LambdaHelper
    {
        /// <summary>
        /// ͨ��FilterCondition�����õ�Lambda���ʽ
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <returns></returns>
        public static Expression<Func<T, bool>> GetLambdaByFilter<T>(QueryFilter filter)
        {
            ParameterExpression mParameter = Expression.Parameter(typeof(T), filter.FieldName);
            MemberExpression member = Expression.Property(mParameter, filter.FieldName);
            Type type = typeof(T).GetProperty(filter.FieldName).PropertyType;

            string filedValue = "";
            if (filter.FieldValues == null || filter.FieldValues.Count == 0)
            {
                throw new Exception("Filed filter no value");
            }
            else
            {
                if (filter.Operator != QueryFilterOperator.Or)
                {
                    filedValue = filter.FieldValues.FirstOrDefault();
                }
            }

            Expression operation = null;
            switch (filter.Operator)
            {
                case QueryFilterOperator.Equals:
                    operation = Expression.Equal(member, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.DoesNotEqual:
                    operation = Expression.NotEqual(member, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.IsGreaterThan:
                    operation = Expression.GreaterThan(member, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.IsGreaterThanOrEqaulTo:
                    operation = Expression.GreaterThanOrEqual(member, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.IsLessThan:
                    operation = Expression.LessThan(member, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.IsLessThanOrEqaulTo:
                    operation = Expression.LessThanOrEqual(member, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.Contains:
                    MethodInfo contains = typeof(string).GetMethod("Contains", new[] { type });
                    operation = Expression.Call(member, contains, Expression.Constant(ChangeType(filedValue, type), type));
                    break;
                case QueryFilterOperator.Or:
                    if (filter.FieldValues != null && filter.FieldValues.Count() > 0)
                    {
                        foreach (var item in filter.FieldValues)
                        {
                            if (operation == null)
                            {
                                operation = Expression.Equal(member,
                                    Expression.Constant(ChangeType(item, type), type));
                                continue;
                            }

                            operation = Expression.Or(operation,
                                Expression.Equal(member,
                                Expression.Constant(ChangeType(item, type), type)));
                        }
                    }
                    break;
                default:
                    break;
            }
            return Expression.Lambda<Func<T, bool>>(operation, mParameter);
        }

        /// <summary>
        /// ͨ������ת��
        /// </summary>
        /// <param name="value">��Ҫת����ֵ</param>
        /// <param name="type">Ŀ������</param>
        /// <returns></returns>
        public static object ChangeType(object value, Type type)
        {
            if (value == null && type.GetTypeInfo().IsGenericType) return Activator.CreateInstance(type);
            if (value == null) return null;
            if (type == value.GetType()) return value;
            if (type.IsEnum)
            {
                if (value is string)
                    return Enum.Parse(type, value as string);
                else
                    return Enum.ToObject(type, value);
            }
            if (!type.IsInterface && type.GetTypeInfo().IsGenericType)
            {
                Type innerType = type.GetGenericArguments()[0];
                object innerValue = ChangeType(value, innerType);
                return Activator.CreateInstance(type, new object[] { innerValue });
            }
            if (value is string && type == typeof(Guid)) return new Guid(value as string);
            if (value is string && type == typeof(Version)) return new Version(value as string);
            if (!(value is IConvertible)) return value;
            if (type == typeof(bool))
            {
                if (value.ToString() == bool.TrueString)
                    return true;
                if (value.ToString() == bool.FalseString)
                    return false;
                if (int.TryParse(value.ToString(), out int iValue))
                {
                    return Convert.ToBoolean(iValue);
                }
            }
            if (type == typeof(DateOnly))
            {
                var datetime = Convert.ToDateTime(value.ToString());
                return new DateOnly(datetime.Year, datetime.Month, datetime.Day);
            }
            return Convert.ChangeType(value, type);
        }
    }
}
