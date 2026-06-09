namespace Scutum.Data.Dtos;

public class EqMaintSpecItemDto
{
    public int EqMaintSpecItemId { get; set; }

    public int EqMaintSpecId { get; set; }

    public int MaintItemSn { get; set; }

    public string MaintItemName { get; set; }

    public string MaintStandard { get; set; }

    public decimal EstHours { get; set; }

    public string ToolMaterialDesc { get; set; }

    public string Memo { get; set; }
}
