using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工艺路线批量导入请求
/// </summary>
public class RoutingImportRequestDto
{
    /// <summary>
    /// 设计人/操作人（新建或升版工艺路线时使用）
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// 默认工艺路线类型，未指定时使用标准工艺路线
    /// </summary>
    public int? DefaultRoutingType { get; set; }

    /// <summary>
    /// 默认工艺路线适用范围，未指定时使用批量生产
    /// </summary>
    public int? DefaultRoutingScope { get; set; }

    /// <summary>
    /// 导入行数据
    /// </summary>
    public List<RoutingImportRowDto> Rows { get; set; } = new();
}

/// <summary>
/// 工艺路线导入单行数据（对应 Excel 一行工序）
/// </summary>
public class RoutingImportRowDto
{
    /// <summary>
    /// 行号（从 1 起，用于结果定位）
    /// </summary>
    public int RowIndex { get; set; }

    /// <summary>
    /// 序号（Excel SortNo）
    /// </summary>
    public int? SortNo { get; set; }

    /// <summary>
    /// 区域编码
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 产品编码（InventoryCode）
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称（用于校验，可选）
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string ProcessName { get; set; }

    /// <summary>
    /// 适用机台，多个以逗号分隔（WorkCenterCode）
    /// </summary>
    public string WorkCenters { get; set; }

    /// <summary>
    /// 适用模具/工具（ToolingCode）
    /// </summary>
    public string Molds { get; set; }

    /// <summary>
    /// 穴数（更新模具主数据），多个以逗号分隔。
    /// 仅填 1 个时，该行所有模具均按此穴数更新；填多个时个数须与模具个数一致，并按顺序一一对应。
    /// </summary>
    public string CavityCount { get; set; }

    /// <summary>
    /// 生产前准备时间（秒）
    /// </summary>
    public decimal? BeforeDuration { get; set; }

    /// <summary>
    /// 单件机器加工时间（秒）
    /// </summary>
    public decimal? AutoDurationBy { get; set; }

    /// <summary>
    /// 单件人工参与时间（秒）
    /// </summary>
    public decimal? ManualDurationBy { get; set; }

    /// <summary>
    /// 生产后处理时间（秒）
    /// </summary>
    public decimal? AfterDuration { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}

/// <summary>
/// 工艺路线批量导入汇总结果
/// </summary>
public class RoutingImportBatchResultDto
{
    public int TotalCount { get; set; }

    public int SuccessCount { get; set; }

    public int FailCount { get; set; }

    public List<RoutingImportResultDto> Items { get; set; } = new();
}

/// <summary>
/// 工艺路线导入单行结果
/// </summary>
public class RoutingImportResultDto
{
    public int RowIndex { get; set; }

    public int? SortNo { get; set; }

    public bool Success { get; set; }

    /// <summary>
    /// 工序动作：None / Created / Updated
    /// </summary>
    public string Action { get; set; }

    /// <summary>
    /// 工艺路线动作：None / RoutingCreated / VersionCreated
    /// </summary>
    public string RoutingAction { get; set; }

    public int? RoutingId { get; set; }

    public string RoutingVersion { get; set; }

    public int? OperationId { get; set; }

    public string ProductCode { get; set; }

    public string ProcessName { get; set; }

    public bool MoldCavityUpdated { get; set; }

    /// <summary>
    /// 同批次重复时，冲突的首行行号
    /// </summary>
    public int? ConflictRowIndex { get; set; }

    /// <summary>
    /// 同批次重复时，冲突的首行序号
    /// </summary>
    public int? ConflictSortNo { get; set; }

    public List<string> Errors { get; set; } = new();

    public List<string> Warnings { get; set; } = new();
}
