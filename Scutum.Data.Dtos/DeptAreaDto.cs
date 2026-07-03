namespace Scutum.Data.Dtos;

/// <summary>
/// 部门车间关联
/// </summary>
public partial class DeptAreaDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 车间Id
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 车间编码
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 车间名称
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// 是否默认管理车间
    /// </summary>
    public bool IsDefault { get; set; }
}
