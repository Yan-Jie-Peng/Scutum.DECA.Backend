using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 制造订单类型
/// </summary>
public partial class MfgOrderTypeDto
{
    /// <summary>
    /// 制造订单类型标识
    /// </summary>
    public int MfgOrderTypeId { get; set; }

    /// <summary>
    /// 制造订单类型编码
    /// </summary>
    public string MfgOrderTypeCode { get; set; }

    /// <summary>
    /// 制造订单类型名称
    /// </summary>
    public string MfgOrderTypeName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 关联制造订单列表
    /// </summary>
    public virtual ICollection<MfgOrderDto> MfgOrder { get; set; } = new List<MfgOrderDto>();
}
