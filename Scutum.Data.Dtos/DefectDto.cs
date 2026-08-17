namespace Scutum.Data.Dtos;

/// <summary>
/// 检验缺陷主数据 DTO
/// </summary>
public class DefectDto
{
    /// <summary>
    /// 缺陷主键
    /// </summary>
    public int DefectId { get; set; }

    /// <summary>
    /// 缺陷分类
    /// </summary>
    public string DefectClass { get; set; }

    /// <summary>
    /// 缺陷编号
    /// </summary>
    public string DefectCode { get; set; }

    /// <summary>
    /// 缺陷名称
    /// </summary>
    public string DefectName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
