using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工艺路线
/// </summary>
public partial class RoutingDto
{
    /// <summary>
    /// 工艺路线主键ID
    /// </summary>
    public int RoutingId { get; set; }
    /// <summary>
    /// 产品ID
    /// </summary>
    public int ProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public string ProductModelNo { get; set; }
    /// <summary>
    /// 工艺路线编码
    /// </summary>
    public string RoutingCode { get; set; }
    /// <summary>
    /// 工艺路线名称
    /// </summary>
    public string RoutingName { get; set; }
    /// <summary>
    /// 工艺路线设计编号
    /// </summary>
    public string RoutingDesignNo { get; set; }
    /// <summary>
    /// 标准Standard Routing，详细Detailed Routing​
    /// </summary>
    public int RoutingType { get; set; }
    /// <summary>
    /// 试生产Pilot Production/批量生产Mass Production​
    /// </summary>
    public int RoutingScope { get; set; }
    /// <summary>
    /// 编制Preparation/审核Review /发行Issuance ​
    /// </summary>
    public int RoutingStatus { get; set; }
    /// <summary>
    /// 工艺路线版本号
    /// </summary>
    public string RoutingVersion { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
    /// <summary>
    /// 创建人ID
    /// </summary>
    public int OpUserId { get; set; }
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime OpDateTime { get; set; }
    /// <summary>
    /// 工序列表
    /// </summary>
    public virtual ICollection<RoutingOperationDto> RoutingOperation { get; set; } = new List<RoutingOperationDto>();
}
