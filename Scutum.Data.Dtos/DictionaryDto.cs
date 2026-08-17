using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 用户字典
/// </summary>
public partial class DictionaryDto
{
    public int DictionaryId { get; set; }

    public int? DictionaryIndexId { get; set; }

    public string DictionaryCode { get; set; }

    public string DictionaryName { get; set; }
}
