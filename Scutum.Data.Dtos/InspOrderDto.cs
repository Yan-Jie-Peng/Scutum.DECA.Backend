using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 质检单 DTO
/// </summary>
public class InspOrderDto
{
    /// <summary>
    /// 检验单标识
    /// </summary>
    public int InspOrderId { get; set; }

    /// <summary>
    /// 检验单日期
    /// </summary>
    public DateOnly InspOrderDate { get; set; }
    public string ErpInspOrderNo { get; set; }
    /// <summary>
    /// 检验单号
    /// </summary>
    public string InspOrderNo { get; set; }
    public int InspType { get; set; }

    public int InspResult { get; set; }
    /// <summary>
    /// 状态：InspOrderStatus 枚举（创建 Create / 审核 Review）
    /// </summary>
    public int InspOrderStatus { get; set; }

    /// <summary>
    /// 来源类型
    /// </summary>
    public string SourceType { get; set; }

    /// <summary>
    /// 来源标识
    /// </summary>
    public int SourceId { get; set; }

    /// <summary>
    /// 来源单号（查询展示，如工单号/制令单号）
    /// </summary>
    public string SourceOrderNo { get; set; }

    /// <summary>
    /// 控制计划阶段：ControlPlanStage 枚举
    /// </summary>
    public int ControlPlanStage { get; set; }

    /// <summary>
    /// 物料标识
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string InventoryCode { get; set; }

    /// <summary>
    /// 物料名称
    /// </summary>
    public string InventoryName { get; set; }

    /// <summary>
    /// 产品批次
    /// </summary>
    public string BatchNo { get; set; }

    /// <summary>
    /// 检验规程标识
    /// </summary>
    public int? SipId { get; set; }

    /// <summary>
    /// 检验规程名称
    /// </summary>
    public string SipName { get; set; }

    public string SipVersion { get; set; }

    public int SipStatus { get; set; }

    /// <summary>
    /// 检验数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal QualifiedQty { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 生成人标识
    /// </summary>
    public int GeneratedBy { get; set; }

    /// <summary>
    /// 生成人姓名
    /// </summary>
    public string GeneratedByName { get; set; }

    /// <summary>
    /// 生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; }
    public DateTime? JudgedAt { get; set; }

    public int? JudgedBy { get; set; }
    public string JudgedByName { get; set; }

    /// <summary>
    /// 创建人标识
    /// </summary>
    public int? CreatedBy { get; set; }

    /// <summary>
    /// 创建人姓名
    /// </summary>
    public string CreatedByName { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// 审核人标识
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    public string MachineNo { get; set; }
    public string Technician { get; set; }

    /// <summary>
    /// 检验明细
    /// </summary>
    public List<InspOrderDetailDto> InspOrderDetail { get; set; } = new List<InspOrderDetailDto>();
    public List<InspOrderDefectDetailDto> InspOrderDefectDetail { get; set; } = new List<InspOrderDefectDetailDto>();
    public List<AttachmentDto> InspOrderImage { get; set; } = new List<AttachmentDto>();
}
public class FirstArticleInspOrderDto : InspOrderDto
{
    public int AreaId { get; set; }
    public string AreaCode { get; set; }
    public string AreaName { get; set; }
    public string MfgOrderNo { get; set; }
    public decimal WorkOrderQty { get; set; }
}
public class PatrolInspOrderDto : InspOrderDto
{
    public int AreaId { get; set; }
    public string AreaCode { get; set; }
    public string AreaName { get; set; }
    public string MfgOrderNo { get; set; }
    public decimal WorkOrderQty { get; set; }
}
public class FinalInspOrderDto : InspOrderDto
{
    public int AreaId { get; set; }
    public string AreaCode { get; set; }
    public string AreaName { get; set; }
    public string MfgOrderNo { get; set; }
}
