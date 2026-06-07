using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验工具指定
/// </summary>
public partial class SipToolingAsgmt
{
    public int Id { get; set; }

    public int SipInspItemId { get; set; }

    public int ToolingId { get; set; }

    public virtual SipInspItem SipInspItem { get; set; }

    public virtual Tooling Tooling { get; set; }
}
