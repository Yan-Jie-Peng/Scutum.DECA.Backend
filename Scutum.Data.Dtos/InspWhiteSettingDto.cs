using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class InspWhiteSettingDto
{
    public int InspWhiteSettingId { get; set; }

    public int ControlPlanStage { get; set; }

    public int InspType { get; set; }

    public string ProductStartWith { get; set; }

    public decimal MinQty { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
