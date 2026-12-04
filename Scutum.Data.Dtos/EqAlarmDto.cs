using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备报警事件（上升沿）
/// </summary>
public partial class EqAlarmDto
{
    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int TagId { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public decimal TagValue { get; set; }

    public DateTime Timestamp { get; set; }
}

/// <summary>
/// 设备报警分析汇总（趋势 / TOP10 / TOP8）
/// </summary>
public partial class EqAlarmAnalysisDto
{
    public int TotalCount { get; set; }

    public List<EqAlarmTrendPointDto> Trend { get; set; } = new();

    public List<EqAlarmRankItemDto> EqRankTop10 { get; set; } = new();

    public List<EqAlarmTypeItemDto> TypeTop8 { get; set; } = new();
}

public partial class EqAlarmTrendPointDto
{
    /// <summary>yyyy-MM-dd</summary>
    public string Date { get; set; }

    /// <summary>MM/dd</summary>
    public string Label { get; set; }

    public int Count { get; set; }
}

public partial class EqAlarmRankItemDto
{
    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int Count { get; set; }
}

public partial class EqAlarmTypeItemDto
{
    public string ParamName { get; set; }

    public int Count { get; set; }

    /// <summary>占总次数百分比，保留一位小数</summary>
    public decimal Percent { get; set; }
}
