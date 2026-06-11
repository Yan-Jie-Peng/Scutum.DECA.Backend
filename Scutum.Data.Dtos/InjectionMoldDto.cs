namespace Scutum.Data.Dtos;

/// <summary>
/// 注塑模具扩展属性（尺寸、模穴、寿命）
/// </summary>
public class InjectionMoldDto
{
    public int InjectionMoldId { get; set; }

    public int ToolingId { get; set; }

    public decimal Depth { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public int CavityQty { get; set; }

    public int UsefulCavityQty { get; set; }

    public int StandardWorkTimes { get; set; }

    public int CurrentWorkTimes { get; set; }
}
