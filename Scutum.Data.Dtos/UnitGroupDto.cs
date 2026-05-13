using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class UnitGroupDto
    {
        public UnitGroupDto()
        {
            Inventory = new List<InventoryDto>();
            Unit = new List<UnitDto>();
        }

        public int UnitGroupId { get; set; }
        public string UnitGroupCode { get; set; }
        public string UnitGroupName { get; set; }
        public bool IsFixedExchangeRate { get; set; }
        public string Memo { get; set; }

        public virtual IList<InventoryDto> Inventory { get; set; }
        public virtual IList<UnitDto> Unit { get; set; }
    }
}
