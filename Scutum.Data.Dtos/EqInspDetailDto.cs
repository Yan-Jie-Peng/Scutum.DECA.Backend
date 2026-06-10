namespace Scutum.Data.Dtos;

public class EqInspDetailDto
{
    public int EqInspDetailId { get; set; }

    public int EqInspOrderId { get; set; }

    public int EqInspItemId { get; set; }

    public int EqInspItemSn { get; set; }

    public string EqInspItemName { get; set; }

    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string NominalValue { get; set; }

    public string LslValue { get; set; }

    public string UslValue { get; set; }

    public bool IsRequired { get; set; }

    public string EqInspValue { get; set; }

    public int EqInspResult { get; set; }

    public string Remark { get; set; }
}
