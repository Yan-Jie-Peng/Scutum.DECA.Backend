using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备信息
/// </summary>
public partial class EqDto
{
    /// <summary>
    /// 设备标识
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备分类标识
    /// </summary>
    public int EqClassId { get; set; }

    /// <summary>
    /// 设备分类编码
    /// </summary>
    public string EqClassCode { get; set; }

    /// <summary>
    /// 设备分类名称
    /// </summary>
    public string EqClassName { get; set; }

    /// <summary>
    /// 数字实体标识
    /// </summary>
    public int DigitalEntityId { get; set; }

    /// <summary>
    /// 数字实体类型标识
    /// </summary>
    public int DigitalEntityTypeId { get; set; }

    /// <summary>
    /// 数字实体类型编码
    /// </summary>
    public string DigitalEntityTypeCode { get; set; }

    /// <summary>
    /// 数字实体类型名称
    /// </summary>
    public string DigitalEntityTypeName { get; set; }

    /// <summary>
    /// 数字实体类型图标
    /// </summary>
    public string DigitalEntityTypeIcon { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// 设备品牌
    /// </summary>
    public string EqBrand { get; set; }

    /// <summary>
    /// 设备规格
    /// </summary>
    public string EqSpec { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public int? DeptId { get; set; }

    /// <summary>
    /// 部门编码
    /// </summary>
    public string DeptCode { get; set; }

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DeptName { get; set; }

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
    /// 工作中心标识
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 工作单元标识
    /// </summary>
    public int WorkUnitId {  get; set; }

    /// <summary>
    /// 工作单元编码
    /// </summary>
    public string WorkUnitCode { get; set; }

    /// <summary>
    /// 工作单元名称
    /// </summary>
    public string WorkUnitName { get; set; }

    /// <summary>
    /// 是否主机设备
    /// </summary>
    public bool IsHost { get; set; }

    /// <summary>
    /// 设备图片附件
    /// </summary>
    public virtual ICollection<AttachmentDto> EqImage { get; set; } = new List<AttachmentDto>();
}

