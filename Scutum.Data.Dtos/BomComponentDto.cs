using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class BomComponentDto
{
    public int BomComponentId { get; set; }

    public int BomId { get; set; }

    public int MaterialId { get; set; }

    public string MaterialCode { get; set; }

    public string MaterialName { get; set; }
    public string MaterialModelNo { get; set; }
    public bool IsSelf { get; set; }

    public bool IsPurchase { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    /// <summary>
    /// None,Fixed,Ratio
    /// </summary>
    public int ToleranceCtl { get; set; }

    public decimal LowerLimit { get; set; }

    public decimal UpperLimit { get; set; }

    public decimal WastageRate { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<BomCmptSubDto> BomCmptSub { get; set; } = new List<BomCmptSubDto>();
}
