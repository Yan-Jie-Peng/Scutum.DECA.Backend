using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class TagValueToCountDto
{
    /// <summary>
    /// 标记Id
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 标记值
    /// </summary>
    public string TagValue { get; set; }

    public int Count {  get; set; }

}
