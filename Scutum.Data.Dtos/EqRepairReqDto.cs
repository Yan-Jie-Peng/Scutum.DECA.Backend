using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备维修申请
/// </summary>
public class EqRepairReqDto
{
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
    /// 故障类型标识
    /// </summary>
    public int EqFailureId { get; set; }

    /// <summary>
    /// 故障编码
    /// </summary>
    public string EqFailureCode { get; set; }

    /// <summary>
    /// 故障名称
    /// </summary>
    public string EqFailureName { get; set; }

    /// <summary>
    /// 故障描述
    /// </summary>
    public string EqFailureDesc { get; set; }

    /// <summary>
    /// 维修申请状态
    /// </summary>
    public int EqRepairReqStatus { get; set; }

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
    /// 审批人标识
    /// </summary>
    public int? ApprovedBy { get; set; }

    /// <summary>
    /// 审批人姓名
    /// </summary>
    public string ApprovedByName { get; set; }

    /// <summary>
    /// 审批时间
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    public List<EqRepairOrderDto> EqRepairOrder { get; set; } = new List<EqRepairOrderDto>();

    /// <summary>
    /// 图样资料
    /// </summary>
    public List<AttachmentDto> Attachment { get; set; } = new List<AttachmentDto>();
}
