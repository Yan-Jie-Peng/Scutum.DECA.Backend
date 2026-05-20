using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InventoryDto
{
    public int InventoryId { get; set; }

    public int InventoryClassId { get; set; }

    public string InventoryClassCode { get; set; }

    public string InventoryClassName { get; set; }

    public int InventoryTypeId { get; set; }

    public string InventoryTypeName { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public string InventoryModelNo { get; set; }

    public string InventoryExtCode { get; set; }

    public string InventoryBrand { get; set; }

    public string InventoryOrigin { get; set; }

    public int UnitGroupId { get; set; }

    public string UnitGroupCode { get; set; }

    public string UnitGroupName { get; set; }

    public int MainUnitId { get; set; }

    public string MainUnitCode { get; set; }

    public string MainUnitName { get; set; }

    public int StockUnitId { get; set; }

    public string StockUnitCode { get; set; }

    public string StockUnitName { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool HasBatch { get; set; }

    public int BatchMode { get; set; }

    public bool HasSN { get; set; }

    public bool HasGtin { get; set; }

    public bool HasPackSpec { get; set; }

    public bool HasShelfLife { get; set; }

    public int ShelfLifeDays { get; set; }

    public bool IsSelf { get; set; }

    public bool IsPurchase { get; set; }

    public bool IsOutsourcing { get; set; }

    public bool IsSale { get; set; }

    public bool IsParts { get; set; }

    public string Memo { get; set; }
}
