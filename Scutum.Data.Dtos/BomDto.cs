using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 物料清单（BOM）
/// </summary>
public partial class BomDto
{
    /// <summary>
    /// BOM 主键
    /// </summary>
    public int BomId { get; set; }

    /// <summary>
    /// 产品 ID
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编号
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 计量单位编号
    /// </summary>
    public string UnitCode { get; set; }

    /// <summary>
    /// 计量单位名称
    /// </summary>
    public string UnitName { get; set; }

    /// <summary>
    /// BOM 名称
    /// </summary>
    public string BomName { get; set; }

    /// <summary>
    /// BOM 状态（设计Design-审核Review-发布Release-废止Obsolete）
    /// </summary>
    public int BomStatus { get; set; }

    /// <summary>
    /// BOM 设计编号
    /// </summary>
    public string BomDesignNo { get; set; }

    /// <summary>
    /// BOM 版本
    /// </summary>
    public string BomVersion { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人 ID
    /// </summary>
    public int DesignedBy { get; set; }

    /// <summary>
    /// 设计人名称
    /// </summary>
    public string DesignedByName { get; set; }

    /// <summary>
    /// 设计时间
    /// </summary>
    public DateTime DesignedAt { get; set; }

    /// <summary>
    /// 审核人 ID
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人名称
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 发布人 ID
    /// </summary>
    public int? ReleasedBy { get; set; }

    /// <summary>
    /// 发布人名称
    /// </summary>
    public string ReleasedByName { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// 废止人 ID
    /// </summary>
    public int? ObsoletedBy { get; set; }

    /// <summary>
    /// 废止人名称
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 废止时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// BOM 组件集合
    /// </summary>
    public virtual ICollection<BomComponentDto> BomComponent { get; set; } = new List<BomComponentDto>();

    /// <summary>
    /// BOM 产出物集合
    /// </summary>
    public virtual ICollection<BomOutputDto> BomOutput { get; set; } = new List<BomOutputDto>();
}
