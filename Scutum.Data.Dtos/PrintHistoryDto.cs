using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 打印历史
/// </summary>
public partial class PrintHistoryDto
{
    public int Id { get; set; }

    /// <summary>
    /// 打印模板 ID
    /// </summary>
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 单据类型（OrderType 枚举值）
    /// </summary>
    public int OrderType { get; set; }

    /// <summary>
    /// 单据 ID
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// 页数
    /// </summary>
    public int PageCount { get; set; }

    /// <summary>
    /// 动态字段快照（JSON 对象字符串，最大 500 字符）
    /// </summary>
    public string DynamicFields { get; set; }

    /// <summary>
    /// 打印时间
    /// </summary>
    public DateTime PrintedAt { get; set; }

    /// <summary>
    /// 打印人 ID
    /// </summary>
    public int PrintedBy { get; set; }

    /// <summary>
    /// 打印模板名称
    /// </summary>
    public string PrintTemplateName { get; set; }

    /// <summary>
    /// 单据类型名称
    /// </summary>
    public string OrderTypeName { get; set; }

    /// <summary>
    /// 单据编号
    /// </summary>
    public string OrderNo { get; set; }

    /// <summary>
    /// ERP 工单号（制造订单号；工单打印记录取其关联制造订单）
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 车间（取自制造订单）
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// 车间 ID（取自制造订单，供筛选）
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 产品编码（取自制造订单）
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 打印人姓名
    /// </summary>
    public string PrintedByName { get; set; }
}
