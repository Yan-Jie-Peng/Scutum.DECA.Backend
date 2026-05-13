using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DeviceTagTmplDto
{
    public int DeviceTagTmplId { get; set; }

    public int DeviceTypeId { get; set; }

    public int TagType { get; set; }

    public string TagName { get; set; }

    public string TagTopic { get; set; }

    public string TagAddress { get; set; }

    public int CalcMethod { get; set; }

    public string CalcExpression { get; set; }

    public int RwType { get; set; }

    public int ValueType { get; set; }

    public string DefaultValue { get; set; }

    public int UploadMethod { get; set; }

    public string Memo { get; set; }
}
