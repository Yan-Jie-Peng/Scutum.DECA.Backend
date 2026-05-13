using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MfgOrderDto
{
    public int MfgOrderId { get; set; }

    public int MfgOrderTypeId { get; set; }

    public string MfgOrderTypeCode { get; set; }

    public string MfgOrderTypeName { get; set; }

    public int SiteId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

    public int? AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public string ProdOrderNo { get; set; }

    public string MfgOrderNo { get; set; }

    public int MfgOrderStatus { get; set; }

    public DateOnly MfgOrderDate { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public string ProductUnitName { get; set; }

    public int? RoutingId { get; set; }

    public string RoutingCode { get; set; }

    public string RoutingName { get; set; }

    public string RoutingDesignNo { get; set; }

    public int? BomId { get; set; }

    public string BomVersion { get; set; }

    public decimal Qty { get; set; }

    public decimal CpltQty { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual ICollection<MfgOrderPropItemDto> MfgOrderPropItem { get; set; } = new List<MfgOrderPropItemDto>();
}
