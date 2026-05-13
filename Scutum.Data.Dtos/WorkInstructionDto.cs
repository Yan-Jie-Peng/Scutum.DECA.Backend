using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;
/// <summary>
/// 工作说明书
/// </summary>
public partial class WorkInstructionDto
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public int WiId { get; set; }
    /// <summary>
    /// 工步主键ID
    /// </summary>
    public int StepId { get; set; }
    /// <summary>
    /// 类型：Text/File/Url/Image/Video
    /// </summary>
    public int WiType { get; set; }
    /// <summary>
    /// 显示顺序
    /// </summary>
    public int WiSn { get; set; }
    /// <summary>
    /// 作业指导书编码（WI的唯一标识）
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
    /// 作业指导书文件路径（访问外部）
    /// </summary>
    public string WiFileUrl { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
