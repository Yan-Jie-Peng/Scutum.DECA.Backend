using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class UiTable
{
    public int UiTableId { get; set; }

    public int UiSettingId { get; set; }

    public string UiTableCode { get; set; }

    public virtual ICollection<UiColumn> UiColumn { get; set; } = new List<UiColumn>();

    public virtual UiSetting UiSetting { get; set; }
}
