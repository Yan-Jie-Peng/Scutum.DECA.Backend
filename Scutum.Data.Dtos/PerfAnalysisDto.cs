using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

#region 设备相关

/// <summary>
/// 产出跟CT
/// </summary>
public partial class OutputAndCtDto
{
    public DateOnly Day { get; set; }

    public decimal CycleCount { get; set; }

    public decimal Ct { get; set; }
}

/// <summary>
/// 设备截面数据
/// </summary>
public partial class EqCrossSectionalDataDto
{
    public decimal CycleCount { get; set; }

    public DateTime Timestamp { get; set; }

    public virtual ICollection<EqParamItemDto> EqParamItem { get; set; } = new List<EqParamItemDto>();
}

/// <summary>
/// 设备报警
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
/// OEE
/// </summary>
public partial class OeeDto
{
    public virtual ICollection<DailyOeeDto> DailyOee { get; set; } = new List<DailyOeeDto>();

    public virtual ICollection<EqOeeDto> EqOee { get; set; } = new List<EqOeeDto>();
}

public partial class DailyOeeDto
{
    public DateOnly Day { get; set; }

    public double OeeRate { get; set; }
}

public partial class EqOeeDto
{
    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public double OeeRate { get; set; }
}

public partial class DailyOutputDto
{
    public DateOnly Day { get; set; }

    public decimal CycleCount { get; set; }

    public virtual ICollection<EqWorkShiftOutputDto> EqWorkShiftOutput { get; set; } = new List<EqWorkShiftOutputDto>();
}

public partial class EqWorkShiftOutputDto
{
    public int WorkShiftId { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public decimal CycleCount { get; set; }

    public virtual ICollection<EqOutputDto> EqOutput { get; set; } = new List<EqOutputDto>();
}

public partial class EqOutputDto
{
    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public decimal CycleCount { get; set; }
}

#endregion

#region 工单相关

/// <summary>
/// 工单运行期间按班次汇总的产出（与机台 CycleCount 差分统计一致）。
/// </summary>
public class WorkOrderOutputResultDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    /// <summary>实际启动时间（WorkOrderTransRcd 中状态 210）</summary>
    public DateTime WorkStart { get; set; }

    /// <summary>完工/结束时间；若仍在运行则为查询时刻</summary>
    public DateTime WorkEnd { get; set; }

    public bool IsRunning { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public List<DailyWoOutputDto> DailyWoOutput { get; set; } = new List<DailyWoOutputDto>();
}

public partial class DailyWoOutputDto
{
    public DateTime Day { get; set; }

    public decimal Qty { get; set; }

    public List<WorkShiftOutputDto> WorkShiftOutput { get; set; } = new List<WorkShiftOutputDto>();
}

public partial class WorkShiftOutputDto
{
    public int WorkShiftId { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public decimal Qty { get; set; }

    public List<EqOutputDto> EqOutput { get; set; } = new List<EqOutputDto>();
}

#endregion
