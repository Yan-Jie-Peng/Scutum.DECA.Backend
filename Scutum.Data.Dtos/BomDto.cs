using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class BomDto
{
    public int BomId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    public string BomCode { get; set; }

    public string BomName { get; set; }

    public int BomStatus { get; set; }

    public string BomDesignNo { get; set; }

    public string BomVersion { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual ICollection<BomComponentDto> BomComponent { get; set; } = new List<BomComponentDto>();

    public virtual ICollection<BomOutputDto> BomOutput { get; set; } = new List<BomOutputDto>();
}
