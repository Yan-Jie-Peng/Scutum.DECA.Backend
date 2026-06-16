namespace Scutum.Data.Dtos;

/// <summary>
/// 设备保养单明细
/// </summary>
public class EqMaintOrderDetailDto
{
    /// <summary>
    /// 保养明细标识
    /// </summary>
    public int EqMaintOrderDetailId { get; set; }

    /// <summary>
    /// 保养单标识
    /// </summary>
    public int EqMaintOrderId { get; set; }

    /// <summary>
    /// 保养项标识
    /// </summary>
    public int EqMaintItemId { get; set; }

    /// <summary>
    /// 保养项序号
    /// </summary>
    public int EqMaintItemSn { get; set; }

    /// <summary>
    /// 保养项名称
    /// </summary>
    public string EqMaintItemName { get; set; }

    /// <summary>
    /// 是否已完成
    /// </summary>
    public bool IsDone { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}
