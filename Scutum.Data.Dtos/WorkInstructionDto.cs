namespace Scutum.Data.Dtos;

/// <summary>
/// 作业指导书（归属 Sop，与 Routing 工步无直接关联）
/// </summary>
public partial class WorkInstructionDto
{
    public int WiId { get; set; }

    public int SopId { get; set; }

    public int WiType { get; set; }

    public int WiSn { get; set; }

    public string WiCode { get; set; }

    public string WiTitle { get; set; }

    public string WiContent { get; set; }

    public string WiFilePath { get; set; }

    public string WiFileUrl { get; set; }

    public string Memo { get; set; }
}
