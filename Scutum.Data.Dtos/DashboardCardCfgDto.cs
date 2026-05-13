using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class DashboardCardCfgDto
    {
        public int DashboardCardCfgId { get; set; }

        public int DashboardCardId { get; set; }

        public string CardName { get; set; }

        public string CardAddress { get; set; }

        public int CardSN { get; set; }

        public string CardImage { get; set; }

        public int DashboardId { get; set; }

        public int XPoint { get; set; }

        public int YPoint { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }
    }
}
