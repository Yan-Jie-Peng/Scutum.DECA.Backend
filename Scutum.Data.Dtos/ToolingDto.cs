using System;

namespace Scutum.Data.Dtos;

    /// <summary>
    /// 工装信息
    /// </summary>
public partial class ToolingDto
{
    /// <summary>
    /// 工装主键
    /// </summary>
    public int ToolingId { get; set; }

    /// <summary>
    /// 工装类型标识
    /// </summary>
    public int ToolingTypeId { get; set; }

    /// <summary>
    /// 工装类型名称
    /// </summary>
    public string ToolingTypeName { get; set; }

    /// <summary>
    /// 工装编码
    /// </summary>
    public string ToolingCode { get; set; }

    /// <summary>
    /// 工装名称
    /// </summary>
    public string ToolingName { get; set; }

    /// <summary>
    /// 制造商
    /// </summary>
    public string Manufacturer { get; set; }

    /// <summary>
    /// 制造日期
    /// </summary>
    public DateOnly? MfgDate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 注塑模具扩展信息；非注塑类工装可为 null
    /// </summary>
    public InjectionMoldDto InjectionMold { get; set; }
}
