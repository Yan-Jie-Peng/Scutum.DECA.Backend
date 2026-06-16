namespace Scutum.Data.Dtos;

/// <summary>
/// 物料分类
/// </summary>
public partial class InventoryClassDto
{
    /// <summary>
    /// 物料分类标识
    /// </summary>
    public int InventoryClassId { get; set; }

    /// <summary>
    /// 物料分类编码
    /// </summary>
    public string InventoryClassCode { get; set; }

    /// <summary>
    /// 物料分类名称
    /// </summary>
    public string InventoryClassName { get; set; }

    /// <summary>
    /// 父级分类标识
    /// </summary>
    public int ParentId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
