using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 客户
/// </summary>
public partial class CustomerDto
{
    /// <summary>
    /// 客户主键
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// 客户编号
    /// </summary>
    public string CustomerCode { get; set; }

    /// <summary>
    /// 客户名称
    /// </summary>
    public string CustomerName { get; set; }

    /// <summary>
    /// 客户简称
    /// </summary>
    public string CustomerShortName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
