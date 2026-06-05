using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 在制品管理服务：线边仓（叫料/收料/耗料/退料聚合）与工序在制品（工单报工聚合）只读查询。
    /// 现场物料仓 OnsiteStock 由 IMaterialControlService 管理，不参与本服务线边计算。
    /// </summary>
    public interface IWipMgmtService
    {
        #region 线边仓总览

        /// <summary>
        /// 按工厂/区域/工作中心筛选工作中心线边仓汇总列表（分页）。
        /// 线边现有量 = Σ收料 − Σ耗料 − Σ退料；待收量 = Σ叫料 − Σ收料（按 MO+物料）。
        /// </summary>
        QueryResult<WorkCenterLineSideSummaryDto> GetWorkCenterLineSideSummaryList(LineSideQueryCondition queryCondition);

        /// <summary>
        /// 获取指定工作中心的线边仓汇总。
        /// </summary>
        WorkCenterLineSideSummaryDto GetWorkCenterLineSideSummaryById(int workCenterId);

        /// <summary>
        /// 获取指定区域下全部工作中心的线边仓汇总列表。
        /// </summary>
        List<WorkCenterLineSideSummaryDto> GetWorkCenterLineSideSummaryByAreaId(int areaId);

        /// <summary>
        /// 获取指定工厂级线边仓概览统计。
        /// </summary>
        LineSideOverviewDto GetLineSideOverviewBySiteId(int siteId);

        #endregion

        #region 线边仓明细

        /// <summary>
        /// 获取工作中心下线边库存平衡明细（按 MO + 物料 + 批次，分页）。
        /// </summary>
        QueryResult<LineSideBalanceDto> GetWorkCenterLineSideBalanceList(int workCenterId, QueryCondition queryCondition);

        /// <summary>
        /// 获取制造订单下全部线边库存平衡明细。
        /// </summary>
        List<LineSideBalanceDto> GetLineSideBalanceByMfgOrderId(int mfgOrderId);

        /// <summary>
        /// 获取指定 MO + 物料 + 批次的线边库存平衡单行。
        /// </summary>
        LineSideBalanceDto GetLineSideBalance(int mfgOrderId, int inventoryId, string batchNo);

        #endregion

        #region 线边流水

        /// <summary>
        /// 查询线边仓统一流水（叫料/收料/耗料/退料合并，分页）。
        /// </summary>
        QueryResult<LineSideFlowRecordDto> GetLineSideFlowList(LineSideFlowQueryCondition queryCondition);

        /// <summary>
        /// 查询待收叫料明细（叫料累计大于收料累计，可按工作中心过滤，分页）。
        /// </summary>
        QueryResult<PendingRequirementDto> GetPendingRequirementList(int? workCenterId, QueryCondition queryCondition);

        #endregion

        #region 线边追溯

        /// <summary>
        /// 按批次号线边物料追溯。
        /// </summary>
        LineSideTraceResultDto GetLineSideTraceByBatchNo(string batchNo);

        /// <summary>
        /// 按制造订单线边物料追溯。
        /// </summary>
        LineSideTraceResultDto GetLineSideTraceByMfgOrderId(int mfgOrderId);

        /// <summary>
        /// 按工作中心线边物料追溯。
        /// </summary>
        LineSideTraceResultDto GetLineSideTraceByWorkCenterId(int workCenterId);

        #endregion

        #region 工序在制品总览（与线边仓分接口）

        /// <summary>
        /// 按工厂/区域/工作中心筛选工作中心工序在制品汇总列表（分页）。
        /// 工序在制品 = 计划量 − 累计良品报工。
        /// </summary>
        QueryResult<WorkCenterProductionWipSummaryDto> GetWorkCenterProductionWipSummaryList(ProductionWipQueryCondition queryCondition);

        /// <summary>
        /// 获取指定工作中心的工序在制品汇总。
        /// </summary>
        WorkCenterProductionWipSummaryDto GetWorkCenterProductionWipSummaryById(int workCenterId);

        /// <summary>
        /// 获取指定区域下全部工作中心的工序在制品汇总列表。
        /// </summary>
        List<WorkCenterProductionWipSummaryDto> GetWorkCenterProductionWipSummaryByAreaId(int areaId);

        /// <summary>
        /// 获取指定工厂级工序在制品概览统计。
        /// </summary>
        ProductionWipOverviewDto GetProductionWipOverviewBySiteId(int siteId);

        #endregion

        #region 工序在制品明细

        /// <summary>
        /// 获取工作中心下执行中工单的工序在制品明细（分页）。
        /// </summary>
        QueryResult<ProductionWipDetailDto> GetWorkCenterProductionWipList(int workCenterId, QueryCondition queryCondition);

        /// <summary>
        /// 获取指定工单的工序在制品明细。
        /// </summary>
        ProductionWipDetailDto GetProductionWipByWorkOrderId(int workOrderId);

        #endregion
    }
}
