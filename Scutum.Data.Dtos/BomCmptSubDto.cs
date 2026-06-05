namespace Scutum.Data.Dtos;

/// <summary>
/// BOM 组件替代料
/// </summary>
public partial class BomCmptSubDto
{
    public int BomCmptSubId { get; set; }

    public int BomComponentId { get; set; }

    public int MaterialId { get; set; }

    public string MaterialCode { get; set; }

    public string MaterialName { get; set; }

    public string MaterialModelNo { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    public int ToleranceCtl { get; set; }

    public decimal LowerLimit { get; set; }

    public decimal UpperLimit { get; set; }

    public decimal WastageRate { get; set; }

    public string Memo { get; set; }
}
