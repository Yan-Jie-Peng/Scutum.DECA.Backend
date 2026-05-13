using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class SiteDto
    {
        public int SiteId { get; set; }

        public int EnterpriseId { get; set; }

        public string EnterpriseCode { get; set; }

        public string EnterpriseName { get; set; }

        public string EnterpriseShortName { get; set; }

        public string SiteCode { get; set; }

        public string SiteName { get; set; }
        public decimal Longitude { get; set; }
        public decimal Latitude { get; set; }
        public string Memo { get; set; }
    }
}
