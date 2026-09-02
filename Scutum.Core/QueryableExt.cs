using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Scutum.Core
{
    public static class QueryableExt
    {
        public static IQueryable<T> AddQueryCondition<T>(this IQueryable<T> query, QueryCondition condition)
        {
            query = query.AddFilterCondition(condition.FilterConditions);
            query = query.AddSortCondition(condition.SortConditions);       
            query = query.AddPageCondition(condition.PageCondition);
            return query;
        }

        public static IQueryable<T> AddFilterCondition<T>(this IQueryable<T> query, List<QueryFilter> filters)
        {
            if (filters == null || filters.Count <= 0)
                return query;
            foreach (var item in filters)
            {
                query = query.Where(LambdaHelper.GetLambdaByFilter<T>(item));
            }
            return query;
        }

        public static IQueryable<T> AddSortCondition<T>(this IQueryable<T> query, List<QuerySorter> sorters)
        {
            if (sorters == null || sorters.Count <= 0)
                return query;

            bool isFirst = true;
            foreach (var item in sorters)
            {
                if (string.IsNullOrEmpty(item.FieldName))
                    continue;

                var method = isFirst
                    ? (item.Operator == QuerySortMethod.DESC ? "OrderByDescending" : "OrderBy")
                    : (item.Operator == QuerySortMethod.DESC ? "ThenByDescending" : "ThenBy");
                isFirst = false;

                try
                {
                    Type type = typeof(T);
                    ParameterExpression arg = Expression.Parameter(type, "a");
                    PropertyInfo pi = type.GetProperty(item.FieldName);
                    Expression expr = Expression.Property(arg, pi);
                    type = pi.PropertyType;
                    Type delegateType = typeof(Func<,>).MakeGenericType(typeof(T), type);
                    LambdaExpression lambda = Expression.Lambda(delegateType, expr, arg);
                    object result = typeof(Queryable).GetMethods().Single(
                        a => a.Name == method
                             && a.IsGenericMethodDefinition
                             && a.GetGenericArguments().Length == 2
                             && a.GetParameters().Length == 2).MakeGenericMethod(typeof(T), type).Invoke(null, new object[] { query, lambda });
                    query = (IOrderedQueryable<T>)result;
                }
                catch (Exception)
                {
                    throw new Exception("排序字段不匹配");
                }
            }
            return query;
        }

        public static IQueryable<T> AddPageCondition<T>(this IQueryable<T> query, QueryPager pager)
        {
            if (pager == null)
                return query;
            int TotalCount = query.Count();
            int PageSize = pager.PageSize;
            int PageCount = (int)Math.Ceiling(query.Count() / (double)pager.PageSize); 
            int PageNumber = pager.PageIndex > PageCount ? PageCount : pager.PageIndex;    
            int CurrentPageCount = 0;   
            if (PageNumber == PageCount) { CurrentPageCount = TotalCount - PageSize * (PageCount - 1); }
            int StartIndex = PageSize * (PageNumber - 1);
            int EndIndex = StartIndex + CurrentPageCount;
            Range range = new Range(StartIndex, EndIndex);
            return query.Take(range);
        }

        public static QueryResult<T> ToQueryResultByCondition<T>(this IQueryable<T> query, QueryPager pager)
        {
            if (pager != null)
            {
                int TotalCount = query.Count();
                int PageSize = pager.PageSize;
                int PageIndex = pager.PageIndex;
                int PageCount = (int)Math.Ceiling(query.Count() / (double)pager.PageSize);  
                int PageNumber = pager.PageIndex > PageCount ? PageCount : pager.PageIndex;     
                query = query.Skip((PageIndex - 1) * PageSize).Take(PageSize);
                QueryResult<T> queryResult = new QueryResult<T>();
                queryResult.Collection = query.ToList();
                queryResult.TotalCount = TotalCount;
                queryResult.PageCount = PageCount;
                queryResult.PageNumber = PageNumber;
                queryResult.PageSize = PageSize;
                return queryResult;
            }
            else
            {
                QueryResult<T> queryResult = new QueryResult<T>();
                queryResult.Collection = query.ToList();
                queryResult.TotalCount = query.Count(); ;
                queryResult.PageCount = 1;
                queryResult.PageNumber = 1;
                queryResult.PageSize = queryResult.TotalCount;
                return queryResult;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public static async Task<QueryResult<T>> ToQueryResultByConditionAsync<T>(this IQueryable<T> query, QueryPager pager)
        {
            if (pager != null)
            {
                int TotalCount = await query.CountAsync();
                int PageSize = pager.PageSize;
                int PageIndex = pager.PageIndex;
                int PageCount = (int)Math.Ceiling(await query.CountAsync() / (double)pager.PageSize);  
                int PageNumber = pager.PageIndex > PageCount ? PageCount : pager.PageIndex;     
                query = query.Skip((PageIndex - 1) * PageSize).Take(PageSize);
                QueryResult<T> queryResult = new QueryResult<T>();
                queryResult.Collection = await query.ToListAsync();
                queryResult.TotalCount = TotalCount;
                queryResult.PageCount = PageCount;
                queryResult.PageNumber = PageNumber;
                queryResult.PageSize = PageSize;
                return queryResult;
            }
            else
            {
                QueryResult<T> queryResult = new QueryResult<T>();
                queryResult.Collection = query.ToList();
                queryResult.TotalCount = query.Count(); ;
                queryResult.PageCount = 1;
                queryResult.PageNumber = 1;
                queryResult.PageSize = queryResult.TotalCount;
                return queryResult;
            }
        }

        public static QueryResult<T> ToQueryResultByCondition<T>(this IQueryable<T> query, QueryCondition condition)
        {
            query = query.AddFilterCondition(condition.FilterConditions);
            query = query.AddSortCondition(condition.SortConditions);
            return query.ToQueryResultByCondition(condition.PageCondition);
        }

        public static IQueryable<T> ToQueryableByCondition<T>(this IQueryable<T> query, QueryCondition condition = null)
        {
            if (condition != null)
            {
                return query.AddFilterCondition(condition.FilterConditions).AddSortCondition(condition.SortConditions);
            }
            return query;
        }
    }
}
