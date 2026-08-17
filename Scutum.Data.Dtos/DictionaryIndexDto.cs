using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 用户字典
/// </summary>
public partial class DictionaryIndexDto
{
    public int DictionaryIndexId { get; set; }

    public string DictionaryIndexCode { get; set; }

    public string DictionaryIndexName { get; set; }
    public List<DictionaryDto> Dictionary { get; set; } = new List<DictionaryDto>();
}
