using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class AreaDto
    {
        public int AreaId { get; set; }
        public int SiteId { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public string Memo { get; set; }

    }
}
