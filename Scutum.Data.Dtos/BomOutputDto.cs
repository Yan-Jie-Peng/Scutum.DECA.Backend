namespace Scutum.Data.Dtos;

public partial class BomOutputDto
{
    public int BomOutputId { get; set; }

    public int BomId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    /// <summary>
    /// Byproduct副产品/Coproduct联产品
    /// </summary>
    public int ProductType { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    public string Memo { get; set; }
}
