using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 订单编号配置
/// </summary>
public partial class OrderNoCfgDto
{
    /// <summary>
    /// 订单编号配置主键 ID
    /// </summary>
    public int OrderNoCfgId { get; set; }

    /// <summary>
    /// 订单类型
    /// </summary>
    public int OrderType { get; set; }

    /// <summary>
    /// 前缀格式
    /// </summary>
    public string PrefixFormat { get; set; }

    /// <summary>
    /// 后缀格式
    /// </summary>
    public string SuffixFormat { get; set; }

    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }

    /// <summary>
    /// 编号步长
    /// </summary>
    public int OrderNoStep { get; set; }

    /// <summary>
    /// 编号周期
    /// </summary>
    public string OrderNoPeriod { get; set; }

    /// <summary>
    /// 是否启用前缀
    /// </summary>
    public bool IsPreix { get; set; }

    /// <summary>
    /// 是否启用后缀
    /// </summary>
    public bool IsSuffix { get; set; }

    /// <summary>
    /// 是否包含日期
    /// </summary>
    public bool IsDate { get; set; }

    /// <summary>
    /// 当前日期时间
    /// </summary>
    public DateTime CurrentDateTime { get; set; }

    /// <summary>
    /// 当前序号值
    /// </summary>
    public int CurrentValue { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
