using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备保养单
/// </summary>
public class EqMaintOrderDto
{
    /// <summary>
    /// 保养单标识
    /// </summary>
    public int EqMaintOrderId { get; set; }

    /// <summary>
    /// 保养单号
    /// </summary>
    public string OrderNO { get; set; }
    /// <summary>
    /// 设备部门标识
    /// </summary>
    public int? EqDeptId { get; set; }

    /// <summary>
    /// 设备部门编码
    /// </summary>
    public string EqDeptCode { get; set; }

    /// <summary>
    /// 设备部门名称
    /// </summary>
    public string EqDeptName { get; set; }
    /// <summary>
    /// 设备分类标识
    /// </summary>
    public int EqClassId { get; set; }

    /// <summary>
    /// 设备分类编码
    /// </summary>
    public string EqClassCode { get; set; }

    /// <summary>
    /// 设备分类名称
    /// </summary>
    public string EqClassName { get; set; }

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
    /// 保养规程标识
    /// </summary>
    public int EqMaintSpecId { get; set; }

    /// <summary>
    /// 保养规程编码
    /// </summary>
    public string EqMaintSpecCode { get; set; }

    /// <summary>
    /// 保养规程名称
    /// </summary>
    public string EqMaintSpecName { get; set; }

    /// <summary>
    /// 计划日期
    /// </summary>
    public DateOnly PlanDate { get; set; }

    /// <summary>
    /// 保养单状态
    /// </summary>
    public int EqMaintOrderStatus { get; set; }

    /// <summary>
    /// 保养员标识
    /// </summary>
    public int? StartedBy { get; set; }

    /// <summary>
    /// 保养员姓名
    /// </summary>
    public string StartedByName { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 审核员标识
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核员姓名
    /// </summary>
    public string ReviewedByName { get; set; }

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
    /// 保养明细列表
    /// </summary>
    public List<EqMaintOrderDetailDto> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetailDto>();

    /// <summary>
    /// 图样资料
    /// </summary>
    public List<AttachmentDto> Attachment { get; set; } = new List<AttachmentDto>();
}
