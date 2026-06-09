namespace Scutum.Data.Dtos;

public class EqMaintOrderDetailDto
{
    public int EqMaintOrderDetailId { get; set; }

    public int EqMaintOrderId { get; set; }

    public int EqMaintSpecItemId { get; set; }

    public int MaintItemSn { get; set; }

    public string MaintItemName { get; set; }

    public bool DoneFlag { get; set; }

    public string Remark { get; set; }
}
