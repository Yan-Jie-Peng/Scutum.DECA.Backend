namespace Scutum.Data.Dtos;

/// <summary>
/// BOM 组件替代料
/// </summary>
public partial class BomCmptSubDto
{
    /// <summary>
    /// BOM 组件替代料主键
    /// </summary>
    public int BomCmptSubId { get; set; }

    /// <summary>
    /// BOM 组件 ID
    /// </summary>
    public int BomComponentId { get; set; }

    /// <summary>
    /// 物料 ID
    /// </summary>
    public int MaterialId { get; set; }

    /// <summary>
    /// 物料编号
    /// </summary>
    public string MaterialCode { get; set; }

    /// <summary>
    /// 物料名称
    /// </summary>
    public string MaterialName { get; set; }

    /// <summary>
    /// 物料型号
    /// </summary>
    public string MaterialModelNo { get; set; }

    /// <summary>
    /// 用量分子
    /// </summary>
    public decimal NQuantity { get; set; }

    /// <summary>
    /// 用量分母
    /// </summary>
    public decimal DQuantity { get; set; }

    /// <summary>
    /// 容差控制方式（None、Fixed、Ratio）
    /// </summary>
    public int ToleranceCtl { get; set; }

    /// <summary>
    /// 用量下限
    /// </summary>
    public decimal LowerLimit { get; set; }

    /// <summary>
    /// 用量上限
    /// </summary>
    public decimal UpperLimit { get; set; }

    /// <summary>
    /// 损耗率
    /// </summary>
    public decimal WastageRate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
