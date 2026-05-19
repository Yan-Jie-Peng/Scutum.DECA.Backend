using Scutum.Data.Dtos;
using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class UnitDto
    {
        public int UnitId { get; set; }

        public int UnitGroupId { get; set; }

        public string UnitGroupCode { get; set; }

        public string UnitGroupName { get; set; }

        public string UnitCode { get; set; }

        public string UnitName { get; set; }

        public bool IsBasicUnit { get; set; }

        public decimal ExchangeRate { get; set; }

        public string Memo { get; set; }
    }
}
