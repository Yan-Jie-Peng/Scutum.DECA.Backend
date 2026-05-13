using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class PropDto
{
    public int PropId { get; set; }

    public string PropCode { get; set; }

    public string PropName { get; set; }

    public int PropType { get; set; }

    public int PropBizType { get; set; }

    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string ValueDefault { get; set; }

    public int DataType { get; set; }

    public int DataMeasure { get; set; }

    public int DataSrcType { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<PropDictDto> PropDict { get; set; } = new List<PropDictDto>();

    public virtual ICollection<PropRangeDto> PropRange { get; set; } = new List<PropRangeDto>();
}
