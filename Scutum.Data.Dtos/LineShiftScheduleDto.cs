using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 产线班次排班
/// </summary>
public partial class LineShiftScheduleDto
{
    /// <summary>
    /// 主键标识
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 区域标识
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 班次标识
    /// </summary>
    public int WorkShiftId { get; set; }

    /// <summary>
    /// 班组标识
    /// </summary>
    public int WorkGroupId { get; set; }

    /// <summary>
    /// 人员数量
    /// </summary>
    public int LaborCount { get; set; }

    /// <summary>
    /// 排班日期
    /// </summary>
    public DateTime ScheduleDate { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 创建人标识
    /// </summary>
    public int CreatedBy { get; set; }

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
    /// 班组编码
    /// </summary>
    public string WorkGroupCode { get; set; }

    /// <summary>
    /// 班组名称
    /// </summary>
    public string WorkGroupName { get; set; }

    /// <summary>
    /// 创建人姓名
    /// </summary>
    public string CreatedByUserName { get; set; }

    /// <summary>
    /// 开班运行状态，见 <see cref="Core.LineShiftRunStatus"/>
    /// </summary>
    public int ShiftRunStatus { get; set; }

    /// <summary>
    /// 开班记录标识
    /// </summary>
    public int StartRecordId { get; set; }

    /// <summary>
    /// 收班记录标识
    /// </summary>
    public int EndRecordId { get; set; }

    /// <summary>
    /// 开班时间
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// 开班班组长用户标识
    /// </summary>
    public int StartLeaderUserId { get; set; }

    /// <summary>
    /// 开班班组长用户编码
    /// </summary>
    public string StartLeaderUserCode { get; set; }

    /// <summary>
    /// 开班班组长用户姓名
    /// </summary>
    public string StartLeaderUserName { get; set; }

    /// <summary>
    /// 收班时间
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// 收班班组长用户标识
    /// </summary>
    public int EndLeaderUserId { get; set; }

    /// <summary>
    /// 收班班组长用户编码
    /// </summary>
    public string EndLeaderUserCode { get; set; }

    /// <summary>
    /// 收班班组长用户姓名
    /// </summary>
    public string EndLeaderUserName { get; set; }
}
