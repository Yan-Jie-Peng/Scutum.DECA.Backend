using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 未排产制造订单
/// </summary>
public partial class MfgOrderUnscheduledDto
{
    /// <summary>
    /// 制造订单标识
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单类型标识
    /// </summary>
    public int MfgOrderTypeId { get; set; }

    /// <summary>
    /// 制造订单类型编码
    /// </summary>
    public string MfgOrderTypeCode { get; set; }

    /// <summary>
    /// 制造订单类型名称
    /// </summary>
    public string MfgOrderTypeName { get; set; }

    /// <summary>
    /// 工厂标识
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
    /// 区域标识
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 区域编码
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 区域名称
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 制造订单状态
    /// </summary>
    public int MfgOrderStatus { get; set; }

    /// <summary>
    /// ERP 订单状态：1=创建、2=发行、3=备料、4=发料、5=进行、6=完工、7=入库、8=关闭
    /// </summary>
    public int ErpStatus { get; set; }

    /// <summary>
    /// 制造订单日期
    /// </summary>
    public DateOnly MfgOrderDate { get; set; }

    /// <summary>
    /// 工艺路线标识
    /// </summary>
    public int? RoutingId { get; set; }

    /// <summary>
    /// 产品标识
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 产品型号
    /// </summary>
    public string ProductModelNo { get; set; }

    /// <summary>
    /// 产品计量单位名称
    /// </summary>
    public string ProductUnitName { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 父级订单标识
    /// </summary>
    public int ParentOrderId { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartAt { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 操作人标识
    /// </summary>
    public int OpUserId { get; set; }

    /// <summary>
    /// 操作人姓名
    /// </summary>
    public string OpUserName { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OpDateTime { get; set; }

    /// <summary>
    /// 未排产工单列表
    /// </summary>
    public virtual ICollection<WorkOrderUnscheduledDto> WorkOrderUnscheduledList { get; set; } = new List<WorkOrderUnscheduledDto>();

}

/// <summary>
/// 未排产工单
/// </summary>
public partial class WorkOrderUnscheduledDto
{
    /// <summary>
    /// 工单标识
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 制造订单标识
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 制造订单状态
    /// </summary>
    public int MfgOrderStatus { get; set; }

    /// <summary>
    /// ERP 订单状态：1=创建、2=发行、3=备料、4=发料、5=进行、6=完工、7=入库、8=关闭
    /// </summary>
    public int ErpStatus { get; set; }

    /// <summary>
    /// 制造订单日期
    /// </summary>
    public DateOnly MfgOrderDate { get; set; }

    /// <summary>
    /// 工厂标识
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
    /// 工单号
    /// </summary>
    public string WorkOrderNo { get; set; }

    /// <summary>
    /// 工单状态
    /// </summary>
    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 工单类型
    /// </summary>
    public int WorkOrderType { get; set; }

    /// <summary>
    /// 工单日期
    /// </summary>
    public DateOnly WorkOrderDate { get; set; }

    /// <summary>
    /// 工序标识
    /// </summary>
    public int OperationId { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string OperationName { get; set; }

    /// <summary>
    /// 工序序号
    /// </summary>
    public int OperationSn { get; set; }

    /// <summary>
    /// 产品标识
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 产品型号
    /// </summary>
    public string ProductModelNo { get; set; }

    /// <summary>
    /// 产品计量单位名称
    /// </summary>
    public string UnitName { get; set; }

    /// <summary>
    /// 工单计划数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 未排数量
    /// </summary>
    public decimal UnscheduledQty { get; set; }

    /// <summary>
    /// 本次排产数量（未填时默认等于 <see cref="UnscheduledQty"/>）
    /// </summary>
    public decimal ScheduleQty { get; set; }

    /// <summary>
    /// 工作中心 Id（排产下达必填）
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 操作人 Id（写状态流转记录；未填时使用制造订单上的 OpUserId）
    /// </summary>
    public int OpUserId { get; set; }

    /// <summary>
    /// 安装时间（秒）
    /// </summary>
    public decimal SetupTime { get; set; }

    /// <summary>
    /// 卸装时间（秒）
    /// </summary>
    public decimal TeardownTime { get; set; }

    /// <summary>
    /// 人工时间（秒）
    /// </summary>
    public decimal LaborTime { get; set; }

    /// <summary>
    /// 加工时间（秒）
    /// </summary>
    public decimal StandardTime { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartAt { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndAt { get; set; }
    public List<RoutingCenterAsgmtDto> RoutingCenterAsgmt { get; set; } = new List<RoutingCenterAsgmtDto>();
}
