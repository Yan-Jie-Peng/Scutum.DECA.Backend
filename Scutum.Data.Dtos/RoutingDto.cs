using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工艺路线
/// </summary>
public partial class RoutingDto
{
    /// <summary>
    /// 工艺路线 ID
    /// </summary>
    public int RoutingId { get; set; }

    /// <summary>
    /// 产品 ID
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 产品型号
    /// </summary>
    public string ProductModelNo { get; set; }

    /// <summary>
    /// 工艺路线名称
    /// </summary>
    public string RoutingName { get; set; }

    /// <summary>
    /// 工艺设计编号
    /// </summary>
    public string RoutingDesignNo { get; set; }

    /// <summary>
    /// 工艺路线类型
    /// </summary>
    public int RoutingType { get; set; }

    /// <summary>
    /// 工艺路线适用范围
    /// </summary>
    public int RoutingScope { get; set; }

    /// <summary>
    /// 工艺路线状态
    /// </summary>
    public int RoutingStatus { get; set; }

    /// <summary>
    /// 工艺路线版本
    /// </summary>
    public string RoutingVersion { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人 ID
    /// </summary>
    public int DesignedBy { get; set; }

    /// <summary>
    /// 设计人姓名
    /// </summary>
    public string DesignedByName { get; set; }

    /// <summary>
    /// 设计时间
    /// </summary>
    public DateTime DesignedAt { get; set; }

    /// <summary>
    /// 审核人 ID
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 发布人 ID
    /// </summary>
    public int? ReleasedBy { get; set; }

    /// <summary>
    /// 发布人姓名
    /// </summary>
    public string ReleasedByName { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// 废止人 ID
    /// </summary>
    public int? ObsoletedBy { get; set; }

    /// <summary>
    /// 废止人姓名
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 废止时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 工序集合
    /// </summary>
    public virtual ICollection<RoutingOperationDto> RoutingOperation { get; set; } = new List<RoutingOperationDto>();
}
