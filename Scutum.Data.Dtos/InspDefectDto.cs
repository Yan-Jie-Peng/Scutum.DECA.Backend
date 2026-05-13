using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 不良原因（检验缺陷）DTO
/// </summary>
public class InspDefectDto
{
    public int InspDefectId { get; set; }

    /// <summary>
    /// 缺陷等级：InspDefectSeverity 枚举
    /// </summary>
    public int InspDefectSeverity { get; set; }

    public string InspDefectCode { get; set; }

    public string InspDefectName { get; set; }

    public string SuggestedAction { get; set; }

    public string Memo { get; set; }
}
