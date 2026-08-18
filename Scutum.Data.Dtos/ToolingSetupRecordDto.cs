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
    /// 工单ID
    /// </summary>
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; }
    public string MfgOrderNo { get; set; }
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
    /// 生产中心编码
    /// </summary>
    public string WorkCenterCode { get; set; }

    /// <summary>
    /// 生产中心名称
    /// </summary>
    public string WorkCenterName { get; set; }

    /// <summary>
    /// 设备单元Id
    /// </summary>
    public int WorkUnitId { get; set; }

    /// <summary>
    /// 设备单元编码
    /// </summary>
    public string WorkUnitCode { get; set; }

    /// <summary>
    /// 设备单元名称
    /// </summary>
    public string WorkUnitName { get; set; }

    public int BeginBy { get; set; }

    public string BeginByName { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime BeginAt { get; set; }

    public int? EndBy { get; set; }

    public string EndByName { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime? EndAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
