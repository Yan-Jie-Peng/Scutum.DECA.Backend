using System.Collections.Generic;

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
    /// 长（mm）
    /// </summary>
    public decimal Depth { get; set; }

    /// <summary>
    /// 宽（mm）
    /// </summary>
    public decimal Width { get; set; }

    /// <summary>
    /// 高（mm）
    /// </summary>
    public decimal Height { get; set; }

    /// <summary>
    /// 重量（Kg）
    /// </summary>
    public decimal Weight { get; set; }

    /// <summary>
    /// 模具类型，见 <see cref="Core.InjectionMoldType"/>
    /// </summary>
    public int InjectionMoldType { get; set; }

    /// <summary>
    /// 按产品管理穴数
    /// </summary>
    public bool IsCavityMgtByProduct { get; set; }

    /// <summary>
    /// 穴数；<see cref="IsCavityMgtByProduct"/> 为 true 时固定为 -1，实际穴数见 <see cref="CavityDetails"/>
    /// </summary>
    public decimal CavityQty { get; set; }

    /// <summary>
    /// 可用穴数；<see cref="IsCavityMgtByProduct"/> 为 true 时固定为 -1，实际穴数见 <see cref="CavityDetails"/>
    /// </summary>
    public decimal UsefulCavityQty { get; set; }

    /// <summary>
    /// 标准使用次数
    /// </summary>
    public int StandardWorkTimes { get; set; }

    /// <summary>
    /// 当前使用次数
    /// </summary>
    public int CurrentWorkTimes { get; set; }

    /// <summary>
    /// 按产品管理的穴数明细（<see cref="IsCavityMgtByProduct"/> 为 true 时使用）
    /// </summary>
    public List<InjectionMoldCavityDto> CavityDetails { get; set; } = new();
}
