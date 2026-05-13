using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class DashboardDto
    {
        public int DashboardId { get; set; }

        public int DashboardType { get; set; }

        public int DashboardSN { get; set; }

        public string DashboardName { get; set; }

        public string BackgroundImage { get; set; }

        public int RefreshInterval { get; set; }

        public string Memo { get; set; }

        public virtual ICollection<DashboardCardCfgDto> DashboardCardCfg { get; set; } = new List<DashboardCardCfgDto>();
    }
}
