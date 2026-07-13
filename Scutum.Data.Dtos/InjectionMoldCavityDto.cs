namespace Scutum.Data.Dtos;

/// <summary>
/// 注塑模具按产品管理的穴数明细
/// </summary>
public class InjectionMoldCavityDto
{
    /// <summary>
    /// 主键标识
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 注塑模具标识
    /// </summary>
    public int InjectionMoldId { get; set; }

    /// <summary>
    /// 产品（物料）标识
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 穴数
    /// </summary>
    public decimal CavityQty { get; set; }

    /// <summary>
    /// 可用穴数
    /// </summary>
    public decimal UsefulCavityQty { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string InventoryCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string InventoryName { get; set; }
}
