using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// AQL值表
/// </summary>
public partial class Aql
{
    public int AqlId { get; set; }

    public int AqlStandardId { get; set; }

    /// <summary>
    /// S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ
    /// </summary>
    public int InspLevel { get; set; }

    public string SampleSizeCodeLetter { get; set; }

    public int LotSizeMin { get; set; }

    public int LotSizeMax { get; set; }

    public int SampleSize { get; set; }

    public decimal AqlValue { get; set; }

    /// <summary>
    /// Ac接受限
    /// </summary>
    public int AcceptPoint { get; set; }

    /// <summary>
    /// Re拒收限
    /// </summary>
    public int RejectPoint { get; set; }

    public virtual AqlStandard AqlStandard { get; set; }
}
