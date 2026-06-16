namespace Scutum.Data.Dtos;

/// <summary>
/// 设备分类
/// </summary>
public partial class EqClassDto
{
    /// <summary>
    /// 设备分类标识
    /// </summary>
    public int EqClassId { get; set; }

    /// <summary>
    /// 设备分类编码
    /// </summary>
    public string EqClassCode { get; set; }

    /// <summary>
    /// 设备分类名称
    /// </summary>
    public string EqClassName { get; set; }

    /// <summary>
    /// 父级分类标识
    /// </summary>
    public int ParentId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
