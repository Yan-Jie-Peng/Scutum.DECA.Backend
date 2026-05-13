using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class TagValueToTimeDto
{
    /// <summary>
    /// 标记Id
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 标记值
    /// </summary>
    public string TagValue { get; set; }

    public DateTime BeginTime { get; set; }

    public DateTime? EndTime { get; set; }

}
