using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;
/// <summary>
/// 工步投料
/// </summary>
public partial class RoutingInputAsgmtDto
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 工步ID
    /// </summary>
    public int StepId { get; set; }
    /// <summary>
    /// 物料ID
    /// </summary>
    public int MaterialId { get; set; }
    /// <summary>
    /// 物料编码
    /// </summary>
    public string MaterialCode { get; set; }
    /// <summary>
    /// 物料名称
    /// </summary>
    public string MaterialName { get; set; }
    /// <summary>
    /// 物料规格
    /// </summary>
    public string MaterialModelNo { get; set; }
    /// <summary>
    /// 物料单位
    /// </summary>
    public string UnitName { get; set; }
    /// <summary>
    /// 投料量
    /// </summary>
    public decimal NQuantity { get; set; }
    public decimal DQuantity { get; set; }
}
