using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备维修工单
/// </summary>
public class EqRepairOrderDto
{
    /// <summary>
    /// 维修工单标识
    /// </summary>
    public int EqRepairOrderId { get; set; }

    /// <summary>
    /// 维修工单号
    /// </summary>
    public string EqRepairOrderNO { get; set; }

    /// <summary>
    /// 维修申请标识
    /// </summary>
    public int EqRepairReqId { get; set; }

    /// <summary>
    /// 维修申请单号
    /// </summary>
    public string EqRepairReqNO { get; set; }

    /// <summary>
    /// 设备标识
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
    /// 设备维保部门标识
    /// </summary>
    public int? EqDeptId { get; set; }

    /// <summary>
    /// 设备维保部门编码
    /// </summary>
    public string EqDeptCode { get; set; }

    /// <summary>
    /// 设备维保部门名称
    /// </summary>
    public string EqDeptName { get; set; }

    /// <summary>
    /// 指派维修人标识
    /// </summary>
    public int? AssignTo { get; set; }

    /// <summary>
    /// 指派维修人姓名
    /// </summary>
    public string AssignToName { get; set; }

    /// <summary>
    /// 根本原因
    /// </summary>
    public string RootCause { get; set; }

    /// <summary>
    /// 解决方案
    /// </summary>
    public string Solution { get; set; }

    /// <summary>
    /// 维修工单状态
    /// </summary>
    public int EqRepairOrderStatus { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// 确认时间
    /// </summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>
    /// 审核人标识
    /// </summary>
    public int? ApprovedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ApprovedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// 确认人标识
    /// </summary>
    public int? ClosedBy { get; set; }

    /// <summary>
    /// 确认人姓名
    /// </summary>
    public string ClosedByName { get; set; }

    /// <summary>
    /// 维修结果：true 成功，false 失败；确认前为空
    /// </summary>
    public bool? RepairResult { get; set; }

    /// <summary>
    /// 创建人标识
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// 创建人姓名
    /// </summary>
    public string CreatedByName { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 图样资料
    /// </summary>
    public List<AttachmentDto> Attachment { get; set; } = new List<AttachmentDto>();
}
