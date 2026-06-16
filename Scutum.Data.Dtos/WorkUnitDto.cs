using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工作单元
/// </summary>
public partial class WorkUnitDto
{
    /// <summary>
    /// 工作单元Id
    /// </summary>
    public int WorkUnitId { get; set; }

    /// <summary>
    /// 工作中心Id
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 工作中心名称
    /// </summary>
    public string WorkCenterName { get; set; }

    /// <summary>
    /// 工作单元组Id
    /// </summary>
    public int WorkUnitGroupId { get; set; }

    /// <summary>
    /// 工作单元编码
    /// </summary>
    public string WorkUnitCode { get; set; }

    /// <summary>
    /// 工作单元名称
    /// </summary>
    public string WorkUnitName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
