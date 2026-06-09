namespace Scutum.Data.Dtos;

public class EqMaintOrderDetailDto
{
    public int EqMaintOrderDetailId { get; set; }

    public int EqMaintOrderId { get; set; }

    public int EqMaintItemId { get; set; }

    public int EqMaintItemSn { get; set; }

    public string EqMaintItemName { get; set; }

    public bool IsDone { get; set; }

    public string Remark { get; set; }
}
