using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工作日历
/// </summary>
public partial class WorkingCalendarDto
{
    /// <summary>
    /// 工作日历Id
    /// </summary>
    public int WorkingCalendarId { get; set; }

    /// <summary>
    /// 工厂Id
    /// </summary>
    public int SiteId { get; set; }

    /// <summary>
    /// 工厂编码
    /// </summary>
    public string SiteCode { get; set; }

    /// <summary>
    /// 工厂名称
    /// </summary>
    public string SiteName { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 部门编码
    /// </summary>
    public string DeptCode { get; set; }

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DeptName { get; set; }

    /// <summary>
    /// 目标日期
    /// </summary>
    public DateOnly TargetDate { get; set; }

    /// <summary>
    /// 是否法定节假日
    /// </summary>
    public bool IsLegalHoliday { get; set; }

    /// <summary>
    /// 是否工作日
    /// </summary>
    public bool IsWorkDay { get; set; }
}
