using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 用户字典
/// </summary>
public partial class DictionaryIndex
{
    public int DictionaryIndexId { get; set; }

    public string DictionaryIndexCode { get; set; }

    public string DictionaryIndexName { get; set; }

    public virtual ICollection<Dictionary> Dictionary { get; set; } = new List<Dictionary>();
}
