using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 购入存储Storage
/// 加工转换Transform
/// 输送分配Delivery
/// 最终使用Using
/// </summary>
public partial class EnergyStage
{
    public int EnergyStageId { get; set; }

    public string EnergyStageCode { get; set; }

    public string EnergyStageName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EnergyStageMeter> EnergyStageMeter { get; set; } = new List<EnergyStageMeter>();
}
