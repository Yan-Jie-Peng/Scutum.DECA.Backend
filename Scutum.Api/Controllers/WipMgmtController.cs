using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 在制品管理：线边仓与工序在制品只读查询（现场物料仓见 MaterialControl）。
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "WipMgmt")]
    public class WipMgmtController : ControllerBase
    {
        private readonly IWipMgmtService _Service;

        public WipMgmtController(IWipMgmtService service)
        {
            _Service = service;
        }

        #region 线边仓总览

        /// <summary>
        /// 工作中心线边仓汇总列表（分页）
        /// </summary>
        [HttpPost]
        public ExecResult GetWorkCenterLineSideSummaryList(LineSideQueryCondition queryCondition)
        {
            var result = _Service.GetWorkCenterLineSideSummaryList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按工作中心 Id 获取线边仓汇总
        /// </summary>
        [HttpGet]
        public ExecResult GetWorkCenterLineSideSummaryById(int workCenterId)
        {
            var result = _Service.GetWorkCenterLineSideSummaryById(workCenterId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按区域 Id 获取下属工作中心线边仓汇总列表
        /// </summary>
        [HttpGet]
        public ExecResult GetWorkCenterLineSideSummaryByAreaId(int areaId)
        {
            var result = _Service.GetWorkCenterLineSideSummaryByAreaId(areaId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 工厂级线边仓概览
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideOverviewBySiteId(int siteId)
        {
            var result = _Service.GetLineSideOverviewBySiteId(siteId);
            return ExecResult.Success(result);
        }

        #endregion

        #region 线边仓明细

        /// <summary>
        /// 工作中心线边库存平衡明细（分页）
        /// </summary>
        [HttpPost]
        public ExecResult GetWorkCenterLineSideBalanceList(int workCenterId, QueryCondition queryCondition)
        {
            var result = _Service.GetWorkCenterLineSideBalanceList(workCenterId, queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 制造订单线边库存平衡明细
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideBalanceByMfgOrderId(int mfgOrderId)
        {
            var result = _Service.GetLineSideBalanceByMfgOrderId(mfgOrderId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 指定 MO + 物料 + 批次的线边库存平衡
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideBalance(int mfgOrderId, int inventoryId, string batchNo)
        {
            var result = _Service.GetLineSideBalance(mfgOrderId, inventoryId, batchNo);
            return ExecResult.Success(result);
        }

        #endregion

        #region 线边流水

        /// <summary>
        /// 线边仓统一流水（叫料/收料/耗料/退料，分页）
        /// </summary>
        [HttpPost]
        public ExecResult GetLineSideFlowList(LineSideFlowQueryCondition queryCondition)
        {
            var result = _Service.GetLineSideFlowList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 待收叫料明细（可按工作中心过滤，分页）
        /// </summary>
        [HttpPost]
        public ExecResult GetPendingRequirementList(int? workCenterId, QueryCondition queryCondition)
        {
            var result = _Service.GetPendingRequirementList(workCenterId, queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 线边追溯

        /// <summary>
        /// 按批次号线边追溯
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideTraceByBatchNo(string batchNo)
        {
            var result = _Service.GetLineSideTraceByBatchNo(batchNo);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按制造订单线边追溯
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideTraceByMfgOrderId(int mfgOrderId)
        {
            var result = _Service.GetLineSideTraceByMfgOrderId(mfgOrderId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按工作中心线边追溯
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideTraceByWorkCenterId(int workCenterId)
        {
            var result = _Service.GetLineSideTraceByWorkCenterId(workCenterId);
            return ExecResult.Success(result);
        }

        #endregion

        #region 工序在制品总览

        /// <summary>
        /// 工作中心工序在制品汇总列表（分页，与线边仓分接口）
        /// </summary>
        [HttpPost]
        public ExecResult GetWorkCenterProductionWipSummaryList(ProductionWipQueryCondition queryCondition)
        {
            var result = _Service.GetWorkCenterProductionWipSummaryList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按工作中心 Id 获取工序在制品汇总
        /// </summary>
        [HttpGet]
        public ExecResult GetWorkCenterProductionWipSummaryById(int workCenterId)
        {
            var result = _Service.GetWorkCenterProductionWipSummaryById(workCenterId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按区域 Id 获取下属工作中心工序在制品汇总列表
        /// </summary>
        [HttpGet]
        public ExecResult GetWorkCenterProductionWipSummaryByAreaId(int areaId)
        {
            var result = _Service.GetWorkCenterProductionWipSummaryByAreaId(areaId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 工厂级工序在制品概览
        /// </summary>
        [HttpGet]
        public ExecResult GetProductionWipOverviewBySiteId(int siteId)
        {
            var result = _Service.GetProductionWipOverviewBySiteId(siteId);
            return ExecResult.Success(result);
        }

        #endregion

        #region 工序在制品明细

        /// <summary>
        /// 工作中心工序在制品明细（分页）
        /// </summary>
        [HttpPost]
        public ExecResult GetWorkCenterProductionWipList(int workCenterId, QueryCondition queryCondition)
        {
            var result = _Service.GetWorkCenterProductionWipList(workCenterId, queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按工单 Id 获取工序在制品明细
        /// </summary>
        [HttpGet]
        public ExecResult GetProductionWipByWorkOrderId(int workOrderId)
        {
            var result = _Service.GetProductionWipByWorkOrderId(workOrderId);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
