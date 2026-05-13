using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MfgOrderUnscheduledDto
{
    public int MfgOrderId { get; set; }

    public int MfgOrderTypeId { get; set; }

    public string MfgOrderTypeCode { get; set; }

    public string MfgOrderTypeName { get; set; }

    public int SiteId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

    public string MfgOrderNo { get; set; }

    public int MfgOrderStatus { get; set; }

    public DateOnly MfgOrderDate { get; set; }

    public int? RoutingId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public string ProductUnitName { get; set; }

    public decimal Qty { get; set; }

    public int ParentOrderId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual ICollection<MfgOrderPropItemDto> MfgOrderPropItem { get; set; } = new List<MfgOrderPropItemDto>();

    public virtual ICollection<WorkOrderUnscheduledDto> WorkOrderUnscheduledList { get; set; } = new List<WorkOrderUnscheduledDto>();

}
public partial class WorkOrderUnscheduledDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    public int OperationId { get; set; }

    public string OperationName { get; set; }

    /// <summary>
    /// 工序序号
    /// </summary>
    public int OperationSn { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    /// <summary>
    /// 未排数量
    /// </summary>
    public decimal UnscheduledQty { get; set; }

    /// <summary>
    /// 安装时间（秒）
    /// </summary>
    public int SetupTime { get; set; }

    /// <summary>
    /// 卸装时间（秒）
    /// </summary>
    public int TeardownTime { get; set; }

    /// <summary>
    /// 人工时间（秒）
    /// </summary>
    public int LaborTime { get; set; }

    /// <summary>
    /// 加工时间（秒）
    /// </summary>
    public int StandardTime { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }
}
