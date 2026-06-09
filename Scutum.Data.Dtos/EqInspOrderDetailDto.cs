namespace Scutum.Data.Dtos;

public class EqInspOrderDetailDto
{
    public int EqInspOrderDetailId { get; set; }

    public int EqInspOrderId { get; set; }

    public int EqInspSpecItemId { get; set; }

    public int InspItemSn { get; set; }

    public string InspItemName { get; set; }

    public string ItemValue { get; set; }

    public int InspResult { get; set; }

    public string Remark { get; set; }
}
