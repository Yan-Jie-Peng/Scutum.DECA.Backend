using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 员工信息
/// </summary>
public partial class EmployeeDto
{
    /// <summary>
    /// 员工标识
    /// </summary>
    public int EmplId { get; set; }

    /// <summary>
    /// 员工编码
    /// </summary>
    public string EmplCode { get; set; }

    /// <summary>
    /// 员工姓名
    /// </summary>
    public string EmplName { get; set; }

    /// <summary>
    /// 员工状态
    /// </summary>
    public int EmpStatus { get; set; }

    /// <summary>
    /// 合同类型
    /// </summary>
    public int EmpContractType { get; set; }

    /// <summary>
    /// 关联用户标识
    /// </summary>
    public int? EmpUserId { get; set; }

    /// <summary>
    /// 离职时间
    /// </summary>
    public DateTime? TerminatedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 用户编码
    /// </summary>
    public string UserCode { get; set; }

    /// <summary>
    /// 用户名称
    /// </summary>
    public string UserName { get; set; }
}
