using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Sip检验项目
/// </summary>
public partial class SipInspItem
{
    public int SipInspItemId { get; set; }

    public int SipId { get; set; }

    public int InspItemId { get; set; }

    public int InspItemSn { get; set; }

    /// <summary>
    /// 目标值
    /// </summary>
    public string NominalValue { get; set; }

    /// <summary>
    /// 下限LSL
    /// </summary>
    public string LslValue { get; set; }

    /// <summary>
    /// 上限USL
    /// </summary>
    public string UslValue { get; set; }

    /// <summary>
    /// 检验方法描述
    /// </summary>
    public string InspMethodDesc { get; set; }

    /// <summary>
    /// 接受质量限
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// Ac接受限
    /// </summary>
    public int AcceptPoint { get; set; }

    /// <summary>
    /// Re拒收限
    /// </summary>
    public int RejectPoint { get; set; }

    /// <summary>
    /// 是否过程控制项目，默认False
    /// </summary>
    public bool IsSpcItem { get; set; }

    public string Memo { get; set; }

    public virtual InspItem InspItem { get; set; }

    public virtual Sip Sip { get; set; }

    public virtual ICollection<SipToolingAsgmt> SipToolingAsgmt { get; set; } = new List<SipToolingAsgmt>();
}
