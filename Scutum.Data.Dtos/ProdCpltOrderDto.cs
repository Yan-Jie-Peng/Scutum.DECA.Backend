using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 成品完工单 DTO
/// </summary>
public class ProdCpltOrderDto
{
    public int ProdCpltOrderId { get; set; }

    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public int StorageZoneId { get; set; }

    public string StorageZoneCode { get; set; }

    public string StorageZoneName { get; set; }

    public DateOnly ProdCpltOrderDate { get; set; }

    public decimal Qty { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string Memo { get; set; }
}
