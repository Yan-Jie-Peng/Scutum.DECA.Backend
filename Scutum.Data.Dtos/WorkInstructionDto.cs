namespace Scutum.Data.Dtos;

/// <summary>
/// 作业指导书（归属 Sop，与 Routing 工步无直接关联）
/// </summary>
public partial class WorkInstructionDto
{
    /// <summary>
    /// 作业指导书Id
    /// </summary>
    public int WiId { get; set; }

    /// <summary>
    /// 标准作业程序Id
    /// </summary>
    public int SopId { get; set; }

    /// <summary>
    /// 作业指导书类型
    /// </summary>
    public int WiType { get; set; }

    /// <summary>
    /// 序号
    /// </summary>
    public int WiSn { get; set; }

    /// <summary>
    /// 作业指导书编码
    /// </summary>
    public string WiCode { get; set; }

    /// <summary>
    /// 作业指导书标题
    /// </summary>
    public string WiTitle { get; set; }

    /// <summary>
    /// 作业指导书内容
    /// </summary>
    public string WiContent { get; set; }

    /// <summary>
    /// 作业指导书文件路径
    /// </summary>
    public string WiFilePath { get; set; }

    /// <summary>
    /// 作业指导书文件访问地址
    /// </summary>
    public string WiFileUrl { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
