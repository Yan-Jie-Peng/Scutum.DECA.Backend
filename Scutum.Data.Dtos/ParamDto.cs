using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ParamDto
{
    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public string ParamType { get; set; }

    public string ParamBizType { get; set; }

    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string ValueDefault { get; set; }

    public int DataType { get; set; }

    public string DataMeasure { get; set; }

    public string DataSrcType { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<ParamDictDto> ParamDict { get; set; } = new List<ParamDictDto>();

    public virtual ICollection<ParamRangeDto> ParamRange { get; set; } = new List<ParamRangeDto>();
}
