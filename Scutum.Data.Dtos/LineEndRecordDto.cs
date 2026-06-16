using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 产线收班记录
/// </summary>
public partial class LineEndRecordDto
{
    /// <summary>
    /// 主键标识
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 开班记录标识
    /// </summary>
    public int StartRecordId { get; set; }

    /// <summary>
    /// 区域标识
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 班次标识
    /// </summary>
    public int WorkShiftId { get; set; }

    /// <summary>
    /// 班组长用户标识
    /// </summary>
    public int LeaderUserId { get; set; }

    /// <summary>
    /// 收班时间
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// 班次总结
    /// </summary>
    public string ShiftSummary { get; set; }

    /// <summary>
    /// 问题记录
    /// </summary>
    public string IssueNotes { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 区域编码
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 区域名称
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// 班次编码
    /// </summary>
    public string WorkShiftCode { get; set; }

    /// <summary>
    /// 班次名称
    /// </summary>
    public string WorkShiftName { get; set; }

    /// <summary>
    /// 班组长用户编码
    /// </summary>
    public string LeaderUserCode { get; set; }

    /// <summary>
    /// 班组长用户姓名
    /// </summary>
    public string LeaderUserName { get; set; }

    /// <summary>
    /// 开班时间
    /// </summary>
    public DateTime StartAt { get; set; }
}
