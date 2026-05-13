using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class DashboardCardDto
    {
        public int DashboardCardId { get; set; }

        public int SystemEdition { get; set; }

        public string CardName { get; set; }

        public string CardAddress { get; set; }

        public int CardSN { get; set; }

        public string CardImage { get; set; }

        public bool IsVisible { get; set; }

        public string Memo { get; set; }
    }
}
