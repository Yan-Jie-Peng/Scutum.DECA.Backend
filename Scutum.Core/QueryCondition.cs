using System.Collections.Generic;

namespace Scutum.Core
{
    public class QueryCondition
    {
        public List<QueryFilter> FilterConditions { get; set; } = new List<QueryFilter>();

        public List<QuerySorter> SortConditions { get; set; } = new List<QuerySorter>();

        public QueryPager PageCondition { get; set; }
    }

    public class QueryFilter
    {
        public string FieldName { get; set; }

        public List<string> FieldValues { get; set; }

        public QueryFilterOperator Operator { get; set; }
    }

    public enum QueryFilterOperator
    {
        Equals,
        DoesNotEqual,
        IsGreaterThan,
        IsGreaterThanOrEqaulTo,
        IsLessThan,
        IsLessThanOrEqaulTo,
        Contains,
        Or
    }

    public class QuerySorter
    {
        public string FieldName { get; set; }

        public QuerySortMethod Operator { get; set; }
    }

    public enum QuerySortMethod
    {
        ASC,
        DESC
    }

    public class QueryPager
    {
        public int PageSize { get; set; }

        public int PageIndex { get; set; }
    }
}
