using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;
/// <summary>
/// 工序产出
/// </summary>
public partial class RoutingOutputAsgmtDto
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 工序ID
    /// </summary>
    public int OperationId { get; set; }
    /// <summary>
    /// 产品ID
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
    /// 产品规格
    /// </summary>
    public string ProductModelNo { get; set; }
    /// <summary>
    /// 产品单位
    /// </summary>
    public string UnitName { get; set; }
    /// <summary>
    /// 产出量
    /// </summary>
    public decimal NQuantity { get; set; }
    public decimal DQuantity { get; set; }
}
