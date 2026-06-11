using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InjectionMold
{
    public int InjectionMoldId { get; set; }

    public int ToolingId { get; set; }

    /// <summary>
    /// 长
    /// </summary>
    public decimal Depth { get; set; }

    /// <summary>
    /// 宽
    /// </summary>
    public decimal Width { get; set; }

    /// <summary>
    /// 高
    /// </summary>
    public decimal Height { get; set; }

    /// <summary>
    /// 穴数
    /// </summary>
    public int CavityQty { get; set; }

    /// <summary>
    /// 可用穴数
    /// </summary>
    public int UsefulCavityQty { get; set; }

    /// <summary>
    /// 标准使用次数
    /// </summary>
    public int StandardWorkTimes { get; set; }

    /// <summary>
    /// 当前使用次数
    /// </summary>
    public int CurrentWorkTimes { get; set; }

    public virtual Tooling Tooling { get; set; }
}
