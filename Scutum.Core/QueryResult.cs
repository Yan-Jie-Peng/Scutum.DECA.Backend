using System.Collections.Generic;

namespace Scutum.Core
{
    public class QueryResult<T> 
    {
        public int TotalCount { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public int PageCount { get; set; }

        public List<T> Collection { get; set; }
    }
}