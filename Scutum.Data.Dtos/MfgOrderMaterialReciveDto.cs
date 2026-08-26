using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 生产订单物料接收DTO
/// </summary>
public partial class MfgOrderMaterialReciveDto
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
    /// 生产订单号
    /// </summary>
    public string ProdOrderNo { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// MES 内部制造订单状态：100=创建、200=下达、210=进行、300=完工、310=入库、400=关闭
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
    /// 物料清单标识
    /// </summary>
    public int? BomId { get; set; }

    /// <summary>
    /// 物料清单版本
    /// </summary>
    public string BomVersion { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartAt { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndAt { get; set; }

    /// <summary>
    /// 收料状态
    /// </summary>
    public int MaterialReciveStatus { get; set; }
}
