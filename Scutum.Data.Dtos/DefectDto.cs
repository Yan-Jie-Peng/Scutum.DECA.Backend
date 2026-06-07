namespace Scutum.Data.Dtos;

/// <summary>
/// 检验缺陷主数据 DTO
/// </summary>
public class DefectDto
{
    public int DefectId { get; set; }

    public string DefectCode { get; set; }

    public string DefectName { get; set; }

    public string Memo { get; set; }
}
