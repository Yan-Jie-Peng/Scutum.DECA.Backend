using System;
using System.Collections.Generic;
using Newtonsoft.Json;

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

/// <summary>
/// 质检单通用分页查询。检验类型：1000 首件检、1100 巡检、1300 FQC（全检）。
/// </summary>
public class InspOrderPageQueryDto
{
    public int InspType { get; set; }

    public int? AreaId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string InspOrderNo { get; set; }

    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 单据状态，可不传。多个用英文逗号分隔，例如 0,100。也兼容单个数字。
    /// </summary>
    [JsonConverter(typeof(CommaSeparatedOrderStatusConverter))]
    public string OrderStatus { get; set; }

    public int? InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string BatchNo { get; set; }

    public int? InspResult { get; set; }

    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}

/// <summary>
/// 质检单列表行。不含检验明细、缺陷和图片，明细请按单查询。
/// </summary>
public class InspOrderListItemDto
{
    public int InspOrderId { get; set; }
    public DateOnly InspOrderDate { get; set; }
    public string InspOrderNo { get; set; }
    public int InspType { get; set; }
    public int InspResult { get; set; }
    public int InspOrderStatus { get; set; }
    public string SourceType { get; set; }
    public int SourceId { get; set; }
    public string SourceOrderNo { get; set; }
    public int ControlPlanStage { get; set; }
    public int InventoryId { get; set; }
    public string InventoryCode { get; set; }
    public string InventoryName { get; set; }
    public string BatchNo { get; set; }
    public int? SipId { get; set; }
    public string SipName { get; set; }
    public string SipVersion { get; set; }
    public int SipStatus { get; set; }
    public decimal Qty { get; set; }
    public decimal QualifiedQty { get; set; }
    public string Memo { get; set; }
    public int GeneratedBy { get; set; }
    public string GeneratedByName { get; set; }
    public DateTime GeneratedAt { get; set; }
    public DateTime? JudgedAt { get; set; }
    public int? JudgedBy { get; set; }
    public string JudgedByName { get; set; }
    public int? CreatedBy { get; set; }
    public string CreatedByName { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? ReviewedBy { get; set; }
    public string ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string MachineNo { get; set; }
    public string Technician { get; set; }
    public int AreaId { get; set; }
    public string AreaCode { get; set; }
    public string AreaName { get; set; }
    public string MfgOrderNo { get; set; }
    public decimal WorkOrderQty { get; set; }
}

/// <summary>
/// 质检单分页结果。Summary 按查询条件统计各状态，不受当前页所选状态、检验结果影响。
/// </summary>
public class InspOrderPageResultDto
{
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
    public int PageNumber { get; set; }
    public int PageCount { get; set; }
    public List<InspOrderListItemDto> Collection { get; set; } = new List<InspOrderListItemDto>();
    public InspOrderStatusSummaryDto Summary { get; set; }
}

/// <summary>
/// 符合查询条件的单据笔数。不合格包含不合格、批退、返工。
/// </summary>
public class InspOrderStatusSummaryDto
{
    /// <summary>待检笔数，状态 0</summary>
    public int WaitCount { get; set; }

    /// <summary>检验中笔数，状态 100</summary>
    public int InspectingCount { get; set; }

    /// <summary>已判定笔数，状态 110</summary>
    public int JudgedCount { get; set; }

    /// <summary>已审核笔数，状态 200</summary>
    public int ReviewedCount { get; set; }

    /// <summary>已判定且合格的笔数</summary>
    public int JudgedQualifiedCount { get; set; }

    /// <summary>已判定且不合格的笔数，含批退、返工</summary>
    public int JudgedUnqualifiedCount { get; set; }

    /// <summary>已审核且合格的笔数</summary>
    public int ReviewedQualifiedCount { get; set; }

    /// <summary>已审核且不合格的笔数，含批退、返工</summary>
    public int ReviewedUnqualifiedCount { get; set; }
}

/// <summary>
/// 单据状态入参：单个数字，或英文逗号分隔的多个数字。
/// </summary>
public sealed class CommaSeparatedOrderStatusConverter : JsonConverter<string>
{
    public override string ReadJson(JsonReader reader, Type objectType, string existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return null;
        if (reader.TokenType == JsonToken.String || reader.TokenType == JsonToken.Integer)
            return reader.Value?.ToString();
        throw new JsonSerializationException("单据状态须为数字，或多个数字用英文逗号分隔");
    }

    public override void WriteJson(JsonWriter writer, string value, JsonSerializer serializer)
    {
        if (value == null)
            writer.WriteNull();
        else
            writer.WriteValue(value);
    }
}
