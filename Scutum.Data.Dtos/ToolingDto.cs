using System;

namespace Scutum.Data.Dtos;

public partial class ToolingDto
{
    public int ToolingId { get; set; }

    public int ToolingTypeId { get; set; }

    public string ToolingTypeName { get; set; }

    public string ToolingCode { get; set; }

    public string ToolingName { get; set; }

    public string Manufacturer { get; set; }

    public DateOnly? MfgDate { get; set; }

    public string Memo { get; set; }

    /// <summary>
    /// 注塑模具扩展信息；非注塑类工装可为 null
    /// </summary>
    public InjectionMoldDto InjectionMold { get; set; }
}
