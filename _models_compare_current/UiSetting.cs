using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class UiSetting
{
    public int UiSettingId { get; set; }

    public int UserId { get; set; }

    /// <summary>
    /// Web,App,Hmi,TV
    /// </summary>
    public string SystemClient { get; set; }

    /// <summary>
    /// Admin可以设定默认的风格，默认False
    /// </summary>
    public bool IsPublic { get; set; }

    public virtual ICollection<UiTable> UiTable { get; set; } = new List<UiTable>();

    public virtual User User { get; set; }
}
