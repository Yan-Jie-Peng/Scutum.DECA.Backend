namespace Scutum.Data.Dtos;

/// <summary>
/// 设备保养规程项
/// </summary>
public class EqMaintItemDto
{
    /// <summary>
    /// 保养项标识
    /// </summary>
    public int EqMaintItemId { get; set; }

    /// <summary>
    /// 保养规程标识
    /// </summary>
    public int EqMaintSpecId { get; set; }

    /// <summary>
    /// 保养项序号
    /// </summary>
    public int EqMaintItemSn { get; set; }

    /// <summary>
    /// 保养项名称
    /// </summary>
    public string EqMaintItemName { get; set; }

    /// <summary>
    /// 保养标准
    /// </summary>
    public string MaintStandard { get; set; }

    /// <summary>
    /// 预计工时
    /// </summary>
    public decimal EstHours { get; set; }

    /// <summary>
    /// 工具与材料说明
    /// </summary>
    public string ToolMaterialDesc { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
