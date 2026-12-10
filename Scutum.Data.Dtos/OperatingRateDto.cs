using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 开动率分析汇总（环形图 + 四态时长 + 趋势）
/// </summary>
public partial class OperatingRateAnalysisDto
{
    public OperatingRateSummaryDto Summary { get; set; } = new();

    public List<OperatingRateTrendPointDto> Trend { get; set; } = new();
}

/// <summary>
/// 查询日汇总
/// </summary>
public partial class OperatingRateSummaryDto
{
    /// <summary>有生产时长的机台数（工作中心数）</summary>
    public int MachineCount { get; set; }

    /// <summary>开动率 0~100</summary>
    public decimal Rate { get; set; }

    /// <summary>生产时长（秒）</summary>
    public double ProductionDuration { get; set; }

    /// <summary>待机时长（秒）</summary>
    public double StandbyDuration { get; set; }

    /// <summary>故障时长（秒）</summary>
    public double FaultDuration { get; set; }

    /// <summary>停机时长（秒）</summary>
    public double DowntimeDuration { get; set; }

    /// <summary>有效时长=生产+待机+故障（秒），用于分母展示</summary>
    public double ActiveDuration { get; set; }
}

public partial class OperatingRateTrendPointDto
{
    public string Label { get; set; }

    /// <summary>开动率 0~100，一位小数</summary>
    public decimal Rate { get; set; }
}

/// <summary>
/// 开动率详情行（按生产中心）
/// </summary>
public partial class OperatingRateDetailDto
{
    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    /// <summary>生产中心主机设备 Id，用于状态时段明细；无主机时为 0</summary>
    public int HostEqId { get; set; }

    public double ProductionDuration { get; set; }

    public double StandbyDuration { get; set; }

    public double FaultDuration { get; set; }

    public double DowntimeDuration { get; set; }

    /// <summary>开动率 0~100</summary>
    public decimal Rate { get; set; }
}
