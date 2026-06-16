using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

#region 设备相关

/// <summary>
/// 产出跟CT
/// </summary>
public partial class OutputAndCtDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateOnly Day { get; set; }

    /// <summary>
    /// 周期计数/产出数量
    /// </summary>
    public decimal CycleCount { get; set; }

    /// <summary>
    /// 周期时间（CT）
    /// </summary>
    public decimal Ct { get; set; }
}

/// <summary>
/// 设备截面数据
/// </summary>
public partial class EqCrossSectionalDataDto
{
    /// <summary>
    /// 周期计数/产出数量
    /// </summary>
    public decimal CycleCount { get; set; }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 设备参数项集合
    /// </summary>
    public virtual ICollection<EqParamItemDto> EqParamItem { get; set; } = new List<EqParamItemDto>();
}

/// <summary>
/// 设备报警
/// </summary>
public partial class EqAlarmDto
{
    /// <summary>
    /// 设备 ID
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// 标签 ID
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 参数 ID
    /// </summary>
    public int ParamId { get; set; }

    /// <summary>
    /// 参数编码
    /// </summary>
    public string ParamCode { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParamName { get; set; }

    /// <summary>
    /// 标签值
    /// </summary>
    public decimal TagValue { get; set; }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// OEE
/// </summary>
public partial class OeeDto
{
    /// <summary>
    /// 按日 OEE 汇总
    /// </summary>
    public virtual ICollection<DailyOeeDto> DailyOee { get; set; } = new List<DailyOeeDto>();

    /// <summary>
    /// 按设备 OEE 汇总
    /// </summary>
    public virtual ICollection<EqOeeDto> EqOee { get; set; } = new List<EqOeeDto>();
}

/// <summary>
/// 日 OEE
/// </summary>
public partial class DailyOeeDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateOnly Day { get; set; }

    /// <summary>
    /// OEE 比率
    /// </summary>
    public double OeeRate { get; set; }
}

/// <summary>
/// 设备 OEE
/// </summary>
public partial class EqOeeDto
{
    /// <summary>
    /// 设备 ID
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// OEE 比率
    /// </summary>
    public double OeeRate { get; set; }
}

/// <summary>
/// 日产出
/// </summary>
public partial class DailyOutputDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateOnly Day { get; set; }

    /// <summary>
    /// 周期计数/产出数量
    /// </summary>
    public decimal CycleCount { get; set; }

    /// <summary>
    /// 按班次设备产出汇总
    /// </summary>
    public virtual ICollection<EqWorkShiftOutputDto> EqWorkShiftOutput { get; set; } = new List<EqWorkShiftOutputDto>();
}

/// <summary>
/// 设备班次产出
/// </summary>
public partial class EqWorkShiftOutputDto
{
    /// <summary>
    /// 班次 ID
    /// </summary>
    public int WorkShiftId { get; set; }

    /// <summary>
    /// 班次编码
    /// </summary>
    public string WorkShiftCode { get; set; }

    /// <summary>
    /// 班次名称
    /// </summary>
    public string WorkShiftName { get; set; }

    /// <summary>
    /// 周期计数/产出数量
    /// </summary>
    public decimal CycleCount { get; set; }

    /// <summary>
    /// 各设备产出明细
    /// </summary>
    public virtual ICollection<EqOutputDto> EqOutput { get; set; } = new List<EqOutputDto>();
}

/// <summary>
/// 设备产出
/// </summary>
public partial class EqOutputDto
{
    /// <summary>
    /// 设备 ID
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// 周期计数/产出数量
    /// </summary>
    public decimal CycleCount { get; set; }
}

#endregion

#region 工单相关

/// <summary>
/// 工单运行期间按班次汇总的产出（与机台 CycleCount 差分统计一致）。
/// </summary>
public class WorkOrderOutputResultDto
{
    /// <summary>
    /// 工单 ID
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 工单号
    /// </summary>
    public string WorkOrderNo { get; set; }

    /// <summary>实际启动时间（WorkOrderTransRcd 中状态 210）</summary>
    public DateTime WorkStart { get; set; }

    /// <summary>完工/结束时间；若仍在运行则为查询时刻</summary>
    public DateTime WorkEnd { get; set; }

    /// <summary>
    /// 是否仍在运行
    /// </summary>
    public bool IsRunning { get; set; }

    /// <summary>
    /// 设备 ID
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// 按日产出汇总
    /// </summary>
    public List<DailyWoOutputDto> DailyWoOutput { get; set; } = new List<DailyWoOutputDto>();
}

/// <summary>
/// 工单日产出
/// </summary>
public partial class DailyWoOutputDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Day { get; set; }

    /// <summary>
    /// 产出数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 按班次产出汇总
    /// </summary>
    public List<WorkShiftOutputDto> WorkShiftOutput { get; set; } = new List<WorkShiftOutputDto>();
}

/// <summary>
/// 班次产出
/// </summary>
public partial class WorkShiftOutputDto
{
    /// <summary>
    /// 班次 ID
    /// </summary>
    public int WorkShiftId { get; set; }

    /// <summary>
    /// 班次编码
    /// </summary>
    public string WorkShiftCode { get; set; }

    /// <summary>
    /// 班次名称
    /// </summary>
    public string WorkShiftName { get; set; }

    /// <summary>
    /// 产出数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 各设备产出明细
    /// </summary>
    public List<EqOutputDto> EqOutput { get; set; } = new List<EqOutputDto>();
}

#endregion
