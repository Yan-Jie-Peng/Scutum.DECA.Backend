namespace Scutum.Data.Dtos;

public class EqMaintItemDto
{
    public int EqMaintItemId { get; set; }

    public int EqMaintSpecId { get; set; }

    public int EqMaintItemSn { get; set; }

    public string EqMaintItemName { get; set; }

    public string MaintStandard { get; set; }

    public decimal EstHours { get; set; }

    public string ToolMaterialDesc { get; set; }

    public string Memo { get; set; }
}
