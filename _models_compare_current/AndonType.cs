using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AndonType
{
    public int AndonTypeId { get; set; }

    public string AndonTypeCode { get; set; }

    public string AndonTypeName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<AndonAlarmSetting> AndonAlarmSetting { get; set; } = new List<AndonAlarmSetting>();
}
