using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工装上下机记录
/// </summary>
public partial class ToolingSetupRecordDto
{
    /// <summary>
    /// 工装操作记录Id
    /// </summary>
    public int ToolingOpRecordId { get; set; }

    /// <summary>
    /// 工装Id
    /// </summary>
    public int ToolingId { get; set; }

    /// <summary>
    /// 工装编码
    /// </summary>
    public string ToolingCode { get; set; }

    /// <summary>
    /// 工装名称
    /// </summary>
    public string ToolingName { get; set; }

    /// <summary>
    /// 工装上下机类型
    /// </summary>
    public int ToolingSetupType { get; set; }

    /// <summary>
    /// 设备Id
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// 操作人Id
    /// </summary>
    public int OperatedBy { get; set; }

    /// <summary>
    /// 操作人姓名
    /// </summary>
    public string OperatedByName { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OperatedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
