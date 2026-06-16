namespace Scutum.Data.Dtos;

/// <summary>
/// 注塑模具扩展属性（尺寸、模穴、寿命）
/// </summary>
public class InjectionMoldDto
{
    /// <summary>
    /// 注塑模具标识
    /// </summary>
    public int InjectionMoldId { get; set; }

    /// <summary>
    /// 工装标识
    /// </summary>
    public int ToolingId { get; set; }

    /// <summary>
    /// 深度
    /// </summary>
    public decimal Depth { get; set; }

    /// <summary>
    /// 宽度
    /// </summary>
    public decimal Width { get; set; }

    /// <summary>
    /// 高度
    /// </summary>
    public decimal Height { get; set; }

    /// <summary>
    /// 模穴数量
    /// </summary>
    public int CavityQty { get; set; }

    /// <summary>
    /// 可用模穴数量
    /// </summary>
    public int UsefulCavityQty { get; set; }

    /// <summary>
    /// 标准工作次数
    /// </summary>
    public int StandardWorkTimes { get; set; }

    /// <summary>
    /// 当前工作次数
    /// </summary>
    public int CurrentWorkTimes { get; set; }
}
