using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 物料信息
/// </summary>
public partial class InventoryDto
{
    /// <summary>
    /// 物料标识
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 物料分类标识
    /// </summary>
    public int InventoryClassId { get; set; }

    /// <summary>
    /// 物料分类编码
    /// </summary>
    public string InventoryClassCode { get; set; }

    /// <summary>
    /// 物料分类名称
    /// </summary>
    public string InventoryClassName { get; set; }

    /// <summary>
    /// 物料类型标识
    /// </summary>
    public int InventoryTypeId { get; set; }

    /// <summary>
    /// 物料类型名称
    /// </summary>
    public string InventoryTypeName { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string InventoryCode { get; set; }

    /// <summary>
    /// 物料名称
    /// </summary>
    public string InventoryName { get; set; }

    /// <summary>
    /// 物料型号
    /// </summary>
    public string InventoryModelNo { get; set; }

    /// <summary>
    /// 外部编码
    /// </summary>
    public string InventoryExtCode { get; set; }

    /// <summary>
    /// 品牌
    /// </summary>
    public string InventoryBrand { get; set; }

    /// <summary>
    /// 产地
    /// </summary>
    public string InventoryOrigin { get; set; }

    /// <summary>
    /// 计量单位组标识
    /// </summary>
    public int UnitGroupId { get; set; }

    /// <summary>
    /// 计量单位组编码
    /// </summary>
    public string UnitGroupCode { get; set; }

    /// <summary>
    /// 计量单位组名称
    /// </summary>
    public string UnitGroupName { get; set; }

    /// <summary>
    /// 主计量单位标识
    /// </summary>
    public int MainUnitId { get; set; }

    /// <summary>
    /// 主计量单位编码
    /// </summary>
    public string MainUnitCode { get; set; }

    /// <summary>
    /// 主计量单位名称
    /// </summary>
    public string MainUnitName { get; set; }

    /// <summary>
    /// 库存计量单位标识
    /// </summary>
    public int StockUnitId { get; set; }

    /// <summary>
    /// 库存计量单位编码
    /// </summary>
    public string StockUnitCode { get; set; }

    /// <summary>
    /// 库存计量单位名称
    /// </summary>
    public string StockUnitName { get; set; }

    /// <summary>
    /// 生效日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 失效日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 是否批次管理
    /// </summary>
    public bool HasBatch { get; set; }

    /// <summary>
    /// 批次管理模式
    /// </summary>
    public int BatchMode { get; set; }

    /// <summary>
    /// 是否序列号管理
    /// </summary>
    public bool HasSN { get; set; }

    /// <summary>
    /// 是否 GTIN 管理
    /// </summary>
    public bool HasGtin { get; set; }

    /// <summary>
    /// 是否包装规格管理
    /// </summary>
    public bool HasPackSpec { get; set; }

    /// <summary>
    /// 是否保质期管理
    /// </summary>
    public bool HasShelfLife { get; set; }

    /// <summary>
    /// 保质期天数
    /// </summary>
    public int ShelfLifeDays { get; set; }

    /// <summary>
    /// 是否自制
    /// </summary>
    public bool IsSelf { get; set; }

    /// <summary>
    /// 是否采购
    /// </summary>
    public bool IsPurchase { get; set; }

    /// <summary>
    /// 是否委外
    /// </summary>
    public bool IsOutsourcing { get; set; }

    /// <summary>
    /// 是否销售
    /// </summary>
    public bool IsSale { get; set; }

    /// <summary>
    /// 是否备件
    /// </summary>
    public bool IsParts { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 物料属性集合
    /// </summary>
    public virtual ICollection<InventoryPropDto> InventoryProp { get; set; } = new List<InventoryPropDto>();
}
