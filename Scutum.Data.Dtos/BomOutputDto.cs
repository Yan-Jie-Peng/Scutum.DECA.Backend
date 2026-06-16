namespace Scutum.Data.Dtos;

/// <summary>
/// BOM 产出物
/// </summary>
public partial class BomOutputDto
{
    /// <summary>
    /// BOM 产出物主键
    /// </summary>
    public int BomOutputId { get; set; }

    /// <summary>
    /// BOM ID
    /// </summary>
    public int BomId { get; set; }

    /// <summary>
    /// 产品 ID
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编号
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 计量单位编号
    /// </summary>
    public string UnitCode { get; set; }

    /// <summary>
    /// 计量单位名称
    /// </summary>
    public string UnitName { get; set; }

    /// <summary>
    /// Byproduct副产品/Coproduct联产品
    /// </summary>
    public int ProductType { get; set; }

    /// <summary>
    /// 产出数量分子
    /// </summary>
    public decimal NQuantity { get; set; }

    /// <summary>
    /// 产出数量分母
    /// </summary>
    public decimal DQuantity { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
