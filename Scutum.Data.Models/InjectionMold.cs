using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 注塑模具
/// </summary>
public partial class InjectionMold
{
    public int InjectionMoldId { get; set; }

    public int ToolingId { get; set; }

    /// <summary>
    /// 长（mm）
    /// </summary>
    public decimal Depth { get; set; }

    /// <summary>
    /// 宽（mm）
    /// </summary>
    public decimal Width { get; set; }

    /// <summary>
    /// 高（mm）
    /// </summary>
    public decimal Height { get; set; }

    /// <summary>
    /// 重量（Kg）
    /// </summary>
    public decimal Weight { get; set; }

    /// <summary>
    /// 单制品模具Simply Mold（单产品）；家族模Family Mold（A件+B件）；多色模具Multi-Shot Mold（先A色再B色）；包胶模Overmolding（分次执行）；
    /// </summary>
    public int InjectionMoldType { get; set; }

    /// <summary>
    /// 按产品管理穴数
    /// </summary>
    public bool IsCavityMgtByProduct { get; set; }

    /// <summary>
    /// 穴数
    /// </summary>
    public decimal CavityQty { get; set; }

    /// <summary>
    /// 可用穴数
    /// </summary>
    public decimal UsefulCavityQty { get; set; }

    /// <summary>
    /// 标准使用次数
    /// </summary>
    public int StandardWorkTimes { get; set; }

    /// <summary>
    /// 当前使用次数
    /// </summary>
    public int CurrentWorkTimes { get; set; }

    public virtual ICollection<InjectionMoldCavity> InjectionMoldCavity { get; set; } = new List<InjectionMoldCavity>();

    public virtual Tooling Tooling { get; set; }
}
