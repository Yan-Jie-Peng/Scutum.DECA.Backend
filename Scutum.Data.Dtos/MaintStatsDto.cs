using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 维保统计 KPI 汇总
/// </summary>
public partial class MaintStatsSummaryDto
{
    /// <summary>点检完成率 0~100</summary>
    public decimal InspCompletionRate { get; set; }

    public int InspPlannedCount { get; set; }

    public int InspCompletedCount { get; set; }

    /// <summary>保养完成率 0~100</summary>
    public decimal MaintCompletionRate { get; set; }

    public int MaintPlannedCount { get; set; }

    public int MaintCompletedCount { get; set; }

    /// <summary>维修及时率 0~100（SLA 24h）</summary>
    public decimal RepairTimelyRate { get; set; }

    public int RepairSampleCount { get; set; }

    public int RepairTimelyCount { get; set; }

    /// <summary>设备故障次数（维修申请创建数）</summary>
    public int FailureCount { get; set; }

    /// <summary>平均故障间隔时间（小时）= ProductiveHours / FailureCount</summary>
    public decimal Mtbf { get; set; }

    /// <summary>平均修复时间（小时）= UnscheduledDowntimeHours / RepairCount</summary>
    public decimal Mttr { get; set; }
}

public partial class InspTrendPointDto
{
    public string Date { get; set; }

    public string Label { get; set; }

    public int Count { get; set; }

    public decimal PassRate { get; set; }
}

public partial class FailureTypeShareDto
{
    public int EqFailureId { get; set; }

    public string FailureName { get; set; }

    public int Count { get; set; }

    /// <summary>占比 0~100</summary>
    public decimal Percent { get; set; }
}

public partial class FailureRerepairRowDto
{
    public int EqFailureId { get; set; }

    public string FailureName { get; set; }

    public int FailureCount { get; set; }

    public int RerepairCount { get; set; }

    public decimal RerepairRate { get; set; }
}

public partial class EqFailureRankRowDto
{
    public int Rank { get; set; }

    public int EqId { get; set; }

    public string EqName { get; set; }

    public int FailureCount { get; set; }

    public decimal DowntimeHours { get; set; }

    public decimal FailureRate { get; set; }
}
