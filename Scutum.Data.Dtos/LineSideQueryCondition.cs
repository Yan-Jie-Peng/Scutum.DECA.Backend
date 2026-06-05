using Scutum.Core;

namespace Scutum.Data.Dtos;

/// <summary>
/// 线边仓查询条件（在通用 QueryCondition 基础上扩展工厂/区域/工作中心筛选）
/// </summary>
public class LineSideQueryCondition : QueryCondition
{
    /// <summary>
    /// 工厂 Id，为空则不按工厂过滤
    /// </summary>
    public int? SiteId { get; set; }

    /// <summary>
    /// 区域 Id，为空则不按区域过滤
    /// </summary>
    public int? AreaId { get; set; }

    /// <summary>
    /// 工作中心 Id，为空则查询范围内全部工作中心
    /// </summary>
    public int? WorkCenterId { get; set; }

    /// <summary>
    /// 为 true 时仅返回线边现有量或待收量大于 0 的工作中心
    /// </summary>
    public bool OnlyHasLineSide { get; set; }
}

/// <summary>
/// 线边仓流水查询条件
/// </summary>
public class LineSideFlowQueryCondition : QueryCondition
{
    /// <summary>
    /// 制造订单 Id
    /// </summary>
    public int? MfgOrderId { get; set; }

    /// <summary>
    /// 工作中心 Id
    /// </summary>
    public int? WorkCenterId { get; set; }

    /// <summary>
    /// 存货 Id
    /// </summary>
    public int? InventoryId { get; set; }

    /// <summary>
    /// 批次号
    /// </summary>
    public string BatchNo { get; set; }

    /// <summary>
    /// 流水类型，参见 <see cref="LineSideFlowType"/>
    /// </summary>
    public int? FlowType { get; set; }
}

/// <summary>
/// 工序在制品查询条件
/// </summary>
public class ProductionWipQueryCondition : QueryCondition
{
    /// <summary>
    /// 工厂 Id
    /// </summary>
    public int? SiteId { get; set; }

    /// <summary>
    /// 区域 Id
    /// </summary>
    public int? AreaId { get; set; }

    /// <summary>
    /// 工作中心 Id
    /// </summary>
    public int? WorkCenterId { get; set; }

    /// <summary>
    /// 为 true 时仅返回在制品数量大于 0 的工作中心
    /// </summary>
    public bool OnlyHasWip { get; set; }
}
