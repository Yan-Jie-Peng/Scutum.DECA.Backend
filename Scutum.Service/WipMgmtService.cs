using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    /// <summary>
    /// 在制品管理：线边仓与工序在制品只读聚合查询。
    /// MO 归属工作中心：MfgOrder → WorkOrder(InProcess) → WorkOrderCenterAsgmt(Active) → WorkCenterId。
    /// </summary>
    public class WipMgmtService : IWipMgmtService
    {
        private readonly ScutumContext _DbContext;

        public WipMgmtService(ScutumContext context)
        {
            _DbContext = context;
        }

        #region 线边仓总览

        public QueryResult<WorkCenterLineSideSummaryDto> GetWorkCenterLineSideSummaryList(LineSideQueryCondition queryCondition)
        {
            queryCondition ??= new LineSideQueryCondition();
            var summaries = BuildWorkCenterLineSideSummaries(queryCondition.SiteId, queryCondition.AreaId, queryCondition.WorkCenterId);
            if (queryCondition.OnlyHasLineSide)
            {
                summaries = summaries
                    .Where(s => s.LineSideTotalQty > 0 || s.PendingReceiveQty > 0)
                    .ToList();
            }

            return summaries.AsQueryable().ToQueryResultByCondition(queryCondition);
        }

        public WorkCenterLineSideSummaryDto GetWorkCenterLineSideSummaryById(int workCenterId)
        {
            var summary = BuildWorkCenterLineSideSummaries(null, null, workCenterId).FirstOrDefault()
                ?? throw new BusinessException("工作中心不存在或无有效数据，请检查。");
            return summary;
        }

        public List<WorkCenterLineSideSummaryDto> GetWorkCenterLineSideSummaryByAreaId(int areaId)
        {
            if (!_DbContext.Area.AsNoTracking().Any(a => a.AreaId == areaId))
                throw new BusinessException("区域不存在，请检查。");

            return BuildWorkCenterLineSideSummaries(null, areaId, null);
        }

        public LineSideOverviewDto GetLineSideOverviewBySiteId(int siteId)
        {
            if (!_DbContext.Site.AsNoTracking().Any(s => s.SiteId == siteId))
                throw new BusinessException("工厂不存在，请检查。");

            var summaries = BuildWorkCenterLineSideSummaries(siteId, null, null);
            var moIds = GetActiveMoWorkCenterMap().Select(m => m.MfgOrderId).Distinct().ToHashSet();
            var balances = BuildLineSideBalances(moIds);

            return new LineSideOverviewDto
            {
                SiteId = siteId,
                WorkCenterCount = summaries.Count,
                MaterialKindCount = balances.Select(b => b.InventoryId).Distinct().Count(),
                LineSideTotalQty = summaries.Sum(s => s.LineSideTotalQty),
                PendingReceiveTotalQty = summaries.Sum(s => s.PendingReceiveQty),
                AbnormalWorkCenterCount = summaries.Count(s => s.HasNegativeBalance),
                StatAt = DateTime.Now
            };
        }

        #endregion

        #region 线边仓明细

        public QueryResult<LineSideBalanceDto> GetWorkCenterLineSideBalanceList(int workCenterId, QueryCondition queryCondition)
        {
            if (!_DbContext.WorkCenter.AsNoTracking().Any(w => w.WorkCenterId == workCenterId))
                throw new BusinessException("工作中心不存在，请检查。");

            var moIds = GetMoIdsByWorkCenter(workCenterId);
            var balances = BuildLineSideBalances(moIds);
            return balances.AsQueryable().ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public List<LineSideBalanceDto> GetLineSideBalanceByMfgOrderId(int mfgOrderId)
        {
            if (!_DbContext.MfgOrder.AsNoTracking().Any(m => m.MfgOrderId == mfgOrderId))
                throw new BusinessException("制造订单不存在，请检查。");

            return BuildLineSideBalances(new HashSet<int> { mfgOrderId });
        }

        public LineSideBalanceDto GetLineSideBalance(int mfgOrderId, int inventoryId, string batchNo)
        {
            var normalizedBatch = NormalizeBatchNo(batchNo);
            var balance = BuildLineSideBalances(new HashSet<int> { mfgOrderId })
                .FirstOrDefault(b => b.InventoryId == inventoryId && b.BatchNo == normalizedBatch)
                ?? throw new BusinessException("未找到对应线边库存记录，请检查。");
            return balance;
        }

        #endregion

        #region 线边流水

        public QueryResult<LineSideFlowRecordDto> GetLineSideFlowList(LineSideFlowQueryCondition queryCondition)
        {
            queryCondition ??= new LineSideFlowQueryCondition();
            var flows = BuildLineSideFlows(
                queryCondition.MfgOrderId,
                queryCondition.WorkCenterId,
                queryCondition.InventoryId,
                queryCondition.BatchNo,
                queryCondition.FlowType);

            return flows.AsQueryable().ToQueryResultByCondition(queryCondition);
        }

        public QueryResult<PendingRequirementDto> GetPendingRequirementList(int? workCenterId, QueryCondition queryCondition)
        {
            queryCondition ??= new QueryCondition();
            HashSet<int> moFilter = null;
            if (workCenterId.HasValue)
            {
                if (!_DbContext.WorkCenter.AsNoTracking().Any(w => w.WorkCenterId == workCenterId.Value))
                    throw new BusinessException("工作中心不存在，请检查。");
                moFilter = GetMoIdsByWorkCenter(workCenterId.Value);
            }

            var pending = BuildPendingRequirements(moFilter);
            return pending.AsQueryable().ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region 线边追溯

        public LineSideTraceResultDto GetLineSideTraceByBatchNo(string batchNo)
        {
            if (string.IsNullOrWhiteSpace(batchNo))
                throw new BusinessException("批次号不能为空，请检查。");

            var normalized = NormalizeBatchNo(batchNo);
            var flows = BuildLineSideFlows(null, null, null, normalized, null);
            return BuildTraceResult("BatchNo", normalized, flows);
        }

        public LineSideTraceResultDto GetLineSideTraceByMfgOrderId(int mfgOrderId)
        {
            if (!_DbContext.MfgOrder.AsNoTracking().Any(m => m.MfgOrderId == mfgOrderId))
                throw new BusinessException("制造订单不存在，请检查。");

            var flows = BuildLineSideFlows(mfgOrderId, null, null, null, null);
            return BuildTraceResult("MfgOrderId", mfgOrderId.ToString(), flows);
        }

        public LineSideTraceResultDto GetLineSideTraceByWorkCenterId(int workCenterId)
        {
            if (!_DbContext.WorkCenter.AsNoTracking().Any(w => w.WorkCenterId == workCenterId))
                throw new BusinessException("工作中心不存在，请检查。");

            var flows = BuildLineSideFlows(null, workCenterId, null, null, null);
            return BuildTraceResult("WorkCenterId", workCenterId.ToString(), flows);
        }

        #endregion

        #region 工序在制品总览

        public QueryResult<WorkCenterProductionWipSummaryDto> GetWorkCenterProductionWipSummaryList(ProductionWipQueryCondition queryCondition)
        {
            queryCondition ??= new ProductionWipQueryCondition();
            var summaries = BuildWorkCenterProductionWipSummaries(queryCondition.SiteId, queryCondition.AreaId, queryCondition.WorkCenterId);
            if (queryCondition.OnlyHasWip)
            {
                summaries = summaries.Where(s => s.ProductionWipQty > 0).ToList();
            }

            return summaries.AsQueryable().ToQueryResultByCondition(queryCondition);
        }

        public WorkCenterProductionWipSummaryDto GetWorkCenterProductionWipSummaryById(int workCenterId)
        {
            var summary = BuildWorkCenterProductionWipSummaries(null, null, workCenterId).FirstOrDefault()
                ?? throw new BusinessException("工作中心不存在或无在制工单，请检查。");
            return summary;
        }

        public List<WorkCenterProductionWipSummaryDto> GetWorkCenterProductionWipSummaryByAreaId(int areaId)
        {
            if (!_DbContext.Area.AsNoTracking().Any(a => a.AreaId == areaId))
                throw new BusinessException("区域不存在，请检查。");

            return BuildWorkCenterProductionWipSummaries(null, areaId, null);
        }

        public ProductionWipOverviewDto GetProductionWipOverviewBySiteId(int siteId)
        {
            if (!_DbContext.Site.AsNoTracking().Any(s => s.SiteId == siteId))
                throw new BusinessException("工厂不存在，请检查。");

            var summaries = BuildWorkCenterProductionWipSummaries(siteId, null, null);
            return new ProductionWipOverviewDto
            {
                SiteId = siteId,
                WorkCenterCount = summaries.Count,
                InProcessWorkOrderCount = summaries.Sum(s => s.InProcessWorkOrderCount),
                ProductionWipTotalQty = summaries.Sum(s => s.ProductionWipQty),
                BadWipTotalQty = summaries.Sum(s => s.BadQty),
                StatAt = DateTime.Now
            };
        }

        #endregion

        #region 工序在制品明细

        public QueryResult<ProductionWipDetailDto> GetWorkCenterProductionWipList(int workCenterId, QueryCondition queryCondition)
        {
            if (!_DbContext.WorkCenter.AsNoTracking().Any(w => w.WorkCenterId == workCenterId))
                throw new BusinessException("工作中心不存在，请检查。");

            var details = QueryProductionWipDetails(workCenterId).ToList();
            return details.AsQueryable().ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public ProductionWipDetailDto GetProductionWipByWorkOrderId(int workOrderId)
        {
            var detail = QueryProductionWipDetails(null)
                .FirstOrDefault(d => d.WorkOrderId == workOrderId)
                ?? throw new BusinessException("工单不存在或不在执行中，请检查。");
            return detail;
        }

        #endregion

        #region 线边仓聚合

        /// <summary>
        /// 获取执行中工单的有效工作中心归属（MO → WO → WOCA）。
        /// </summary>
        private List<MoWorkCenterLink> GetActiveMoWorkCenterMap()
        {
            return (from woca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                    where woca.RcdStatus == (int)RcdStatus.Active
                    join wo in _DbContext.WorkOrder.AsNoTracking() on woca.WorkOrderId equals wo.WorkOrderId
                    where wo.WorkOrderStatus == (int)WorkOrderStatus.InProcess
                    select new MoWorkCenterLink
                    {
                        MfgOrderId = wo.MfgOrderId,
                        WorkCenterId = woca.WorkCenterId
                    }).Distinct().ToList();
        }

        private HashSet<int> GetMoIdsByWorkCenter(int workCenterId)
        {
            return GetActiveMoWorkCenterMap()
                .Where(m => m.WorkCenterId == workCenterId)
                .Select(m => m.MfgOrderId)
                .ToHashSet();
        }

        private List<WorkCenterBaseInfo> QueryWorkCentersInScope(int? siteId, int? areaId, int? workCenterId)
        {
            var query = from wc in _DbContext.WorkCenter.AsNoTracking()
                        join a in _DbContext.Area.AsNoTracking() on wc.AreaId equals a.AreaId
                        select new WorkCenterBaseInfo
                        {
                            WorkCenterId = wc.WorkCenterId,
                            AreaId = wc.AreaId,
                            AreaName = a.AreaName,
                            SiteId = a.SiteId,
                            WorkCenterCode = wc.WorkCenterCode,
                            WorkCenterName = wc.WorkCenterName
                        };

            if (workCenterId.HasValue)
                query = query.Where(w => w.WorkCenterId == workCenterId.Value);
            if (areaId.HasValue)
                query = query.Where(w => w.AreaId == areaId.Value);
            if (siteId.HasValue)
                query = query.Where(w => w.SiteId == siteId.Value);

            return query.ToList();
        }

        private List<WorkCenterLineSideSummaryDto> BuildWorkCenterLineSideSummaries(int? siteId, int? areaId, int? workCenterId)
        {
            var workCenters = QueryWorkCentersInScope(siteId, areaId, workCenterId);
            if (workCenters.Count == 0)
                return new List<WorkCenterLineSideSummaryDto>();

            var moWcMap = GetActiveMoWorkCenterMap();
            var wcMoLookup = moWcMap.GroupBy(m => m.WorkCenterId).ToDictionary(g => g.Key, g => g.Select(x => x.MfgOrderId).Distinct().ToHashSet());
            var allMoIds = moWcMap.Select(m => m.MfgOrderId).Distinct().ToHashSet();
            var balances = BuildLineSideBalances(allMoIds);
            var statAt = DateTime.Now;

            return workCenters.Select(wc =>
            {
                wcMoLookup.TryGetValue(wc.WorkCenterId, out var moIds);
                moIds ??= new HashSet<int>();
                var wcBalances = balances.Where(b => moIds.Contains(b.MfgOrderId)).ToList();

                return new WorkCenterLineSideSummaryDto
                {
                    WorkCenterId = wc.WorkCenterId,
                    AreaId = wc.AreaId,
                    AreaName = wc.AreaName,
                    WorkCenterCode = wc.WorkCenterCode,
                    WorkCenterName = wc.WorkCenterName,
                    ActiveMfgOrderCount = moIds.Count,
                    MaterialKindCount = wcBalances.Select(b => b.InventoryId).Distinct().Count(),
                    LineSideTotalQty = wcBalances.Sum(b => b.LineSideQty),
                    PendingReceiveQty = wcBalances
                        .GroupBy(b => new { b.MfgOrderId, b.InventoryId })
                        .Sum(g => g.First().PendingReceiveQty),
                    HasNegativeBalance = wcBalances.Any(b => b.LineSideQty < 0),
                    StatAt = statAt
                };
            }).ToList();
        }

        /// <summary>
        /// 按 MO + 物料 + 批次聚合线边平衡；待收量按 MO + 物料（1.A）。
        /// </summary>
        private List<LineSideBalanceDto> BuildLineSideBalances(HashSet<int> mfgOrderIds)
        {
            if (mfgOrderIds == null || mfgOrderIds.Count == 0)
                return new List<LineSideBalanceDto>();

            var moWcMap = GetActiveMoWorkCenterMap()
                .Where(m => mfgOrderIds.Contains(m.MfgOrderId))
                .GroupBy(m => m.MfgOrderId)
                .ToDictionary(g => g.Key, g => g.First().WorkCenterId);

            var moInfos = _DbContext.MfgOrder.AsNoTracking()
                .Where(m => mfgOrderIds.Contains(m.MfgOrderId))
                .Select(m => new { m.MfgOrderId, m.MfgOrderNo })
                .ToDictionary(m => m.MfgOrderId);

            var wcInfos = _DbContext.WorkCenter.AsNoTracking()
                .Select(w => new { w.WorkCenterId, w.WorkCenterCode, w.WorkCenterName })
                .ToDictionary(w => w.WorkCenterId);

            var invInfos = _DbContext.Inventory.AsNoTracking()
                .Select(i => new { i.InventoryId, i.InventoryCode, i.InventoryName })
                .ToDictionary(i => i.InventoryId);

            var requestByMoInv = _DbContext.MaterialRequirement.AsNoTracking()
                .Where(r => mfgOrderIds.Contains(r.MfgOrderId))
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId })
                .Select(g => new
                {
                    g.Key.MfgOrderId,
                    g.Key.InventoryId,
                    RequestQty = g.Sum(x => x.RequestQty)
                }).ToList();

            var recvAgg = _DbContext.MaterialRecive.AsNoTracking()
                .Where(r => mfgOrderIds.Contains(r.MfgOrderId))
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId, BatchNo = r.BatchNo ?? "" })
                .Select(g => new BatchAggRow
                {
                    MfgOrderId = g.Key.MfgOrderId,
                    InventoryId = g.Key.InventoryId,
                    BatchNo = g.Key.BatchNo,
                    ReceivedQty = g.Sum(x => x.ReceivedQty),
                    LastReceiveAt = g.Max(x => x.ReceivedAt)
                }).ToList();

            var recvByMoInv = recvAgg
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId })
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.ReceivedQty));

            var consAgg = _DbContext.MaterialConsumption.AsNoTracking()
                .Where(r => mfgOrderIds.Contains(r.MfgOrderId))
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId, BatchNo = r.BatchNo ?? "" })
                .Select(g => new BatchAggRow
                {
                    MfgOrderId = g.Key.MfgOrderId,
                    InventoryId = g.Key.InventoryId,
                    BatchNo = g.Key.BatchNo,
                    ConsumedQty = g.Sum(x => x.ConsumedQty),
                    LastConsumeAt = g.Max(x => x.ConsumedAt)
                }).ToList();

            var retAgg = _DbContext.MaterialReturn.AsNoTracking()
                .Where(r => mfgOrderIds.Contains(r.MfgOrderId))
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId, BatchNo = r.BatchNo ?? "" })
                .Select(g => new BatchAggRow
                {
                    MfgOrderId = g.Key.MfgOrderId,
                    InventoryId = g.Key.InventoryId,
                    BatchNo = g.Key.BatchNo,
                    ReturnedQty = g.Sum(x => x.ReturnQty)
                }).ToList();

            var batchKeys = recvAgg.Select(r => new BatchKey(r.MfgOrderId, r.InventoryId, r.BatchNo))
                .Concat(consAgg.Select(c => new BatchKey(c.MfgOrderId, c.InventoryId, c.BatchNo)))
                .Concat(retAgg.Select(t => new BatchKey(t.MfgOrderId, t.InventoryId, t.BatchNo)))
                .Distinct()
                .ToList();

            var recvDict = recvAgg.ToDictionary(r => new BatchKey(r.MfgOrderId, r.InventoryId, r.BatchNo));
            var consDict = consAgg.ToDictionary(c => new BatchKey(c.MfgOrderId, c.InventoryId, c.BatchNo));
            var retDict = retAgg.ToDictionary(t => new BatchKey(t.MfgOrderId, t.InventoryId, t.BatchNo));
            var requestDict = requestByMoInv.ToDictionary(
                r => new MoInvKey(r.MfgOrderId, r.InventoryId),
                r => r.RequestQty);

            var result = new List<LineSideBalanceDto>();
            foreach (var key in batchKeys)
            {
                recvDict.TryGetValue(key, out var recv);
                consDict.TryGetValue(key, out var cons);
                retDict.TryGetValue(key, out var ret);

                var moInvKey = new MoInvKey(key.MfgOrderId, key.InventoryId);
                requestDict.TryGetValue(moInvKey, out var requestQty);
                recvByMoInv.TryGetValue(new { key.MfgOrderId, key.InventoryId }, out var totalReceived);
                var pending = requestQty - totalReceived;
                var received = recv?.ReceivedQty ?? 0;
                var consumed = cons?.ConsumedQty ?? 0;
                var returned = ret?.ReturnedQty ?? 0;
                var lineSide = received - consumed - returned;

                moWcMap.TryGetValue(key.MfgOrderId, out var wcId);
                moInfos.TryGetValue(key.MfgOrderId, out var moInfo);
                invInfos.TryGetValue(key.InventoryId, out var invInfo);
                wcInfos.TryGetValue(wcId, out var wcInfo);

                result.Add(new LineSideBalanceDto
                {
                    MfgOrderId = key.MfgOrderId,
                    MfgOrderNo = moInfo?.MfgOrderNo ?? "",
                    WorkCenterId = wcId,
                    WorkCenterCode = wcInfo?.WorkCenterCode ?? "",
                    WorkCenterName = wcInfo?.WorkCenterName ?? "",
                    InventoryId = key.InventoryId,
                    InventoryCode = invInfo?.InventoryCode ?? "",
                    InventoryName = invInfo?.InventoryName ?? "",
                    BatchNo = key.BatchNo,
                    RequestQty = requestQty,
                    ReceivedQty = received,
                    ConsumedQty = consumed,
                    ReturnedQty = returned,
                    PendingReceiveQty = pending,
                    LineSideQty = lineSide,
                    LastReceiveAt = recv?.LastReceiveAt,
                    LastConsumeAt = cons?.LastConsumeAt
                });
            }

            return result;
        }

        private List<LineSideFlowRecordDto> BuildLineSideFlows(
            int? mfgOrderId,
            int? workCenterId,
            int? inventoryId,
            string batchNo,
            int? flowType)
        {
            HashSet<int> moFilter = null;
            if (workCenterId.HasValue)
                moFilter = GetMoIdsByWorkCenter(workCenterId.Value);

            var normalizedBatch = string.IsNullOrWhiteSpace(batchNo) ? null : NormalizeBatchNo(batchNo);
            var flows = new List<LineSideFlowRecordDto>();

            if (!flowType.HasValue || flowType == (int)LineSideFlowType.Requirement)
            {
                var reqQuery = _DbContext.MaterialRequirement.AsNoTracking();
                if (mfgOrderId.HasValue) reqQuery = reqQuery.Where(r => r.MfgOrderId == mfgOrderId.Value);
                if (inventoryId.HasValue) reqQuery = reqQuery.Where(r => r.InventoryId == inventoryId.Value);
                if (normalizedBatch != null) reqQuery = reqQuery.Where(r => (r.BatchNo ?? "") == normalizedBatch);
                if (moFilter != null) reqQuery = reqQuery.Where(r => moFilter.Contains(r.MfgOrderId));

                flows.AddRange(from r in reqQuery
                               join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                               join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                               join u in _DbContext.User.AsNoTracking() on r.RequestBy equals u.UserId into ug
                               from u in ug.DefaultIfEmpty()
                               select new LineSideFlowRecordDto
                               {
                                   Id = r.Id,
                                   FlowType = (int)LineSideFlowType.Requirement,
                                   FlowTypeName = "叫料",
                                   MfgOrderId = r.MfgOrderId,
                                   MfgOrderNo = mo.MfgOrderNo,
                                   InventoryId = r.InventoryId,
                                   InventoryCode = inv.InventoryCode,
                                   InventoryName = inv.InventoryName,
                                   BatchNo = r.BatchNo ?? "",
                                   Qty = r.RequestQty,
                                   OpUserId = r.RequestBy,
                                   OpUserName = u != null ? u.UserName : "",
                                   OpDateTime = r.RequestAt,
                                   Memo = r.Memo
                               });
            }

            if (!flowType.HasValue || flowType == (int)LineSideFlowType.Recive)
            {
                var q = _DbContext.MaterialRecive.AsNoTracking();
                if (mfgOrderId.HasValue) q = q.Where(r => r.MfgOrderId == mfgOrderId.Value);
                if (inventoryId.HasValue) q = q.Where(r => r.InventoryId == inventoryId.Value);
                if (normalizedBatch != null) q = q.Where(r => (r.BatchNo ?? "") == normalizedBatch);
                if (moFilter != null) q = q.Where(r => moFilter.Contains(r.MfgOrderId));

                flows.AddRange(from r in q
                               join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                               join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                               join u in _DbContext.User.AsNoTracking() on r.ReceivedBy equals u.UserId into ug
                               from u in ug.DefaultIfEmpty()
                               select new LineSideFlowRecordDto
                               {
                                   Id = r.Id,
                                   FlowType = (int)LineSideFlowType.Recive,
                                   FlowTypeName = "收料",
                                   MfgOrderId = r.MfgOrderId,
                                   MfgOrderNo = mo.MfgOrderNo,
                                   InventoryId = r.InventoryId,
                                   InventoryCode = inv.InventoryCode,
                                   InventoryName = inv.InventoryName,
                                   BatchNo = r.BatchNo ?? "",
                                   Qty = r.ReceivedQty,
                                   OpUserId = r.ReceivedBy,
                                   OpUserName = u != null ? u.UserName : "",
                                   OpDateTime = r.ReceivedAt,
                                   Memo = r.Memo
                               });
            }

            if (!flowType.HasValue || flowType == (int)LineSideFlowType.Consumption)
            {
                var q = _DbContext.MaterialConsumption.AsNoTracking();
                if (mfgOrderId.HasValue) q = q.Where(r => r.MfgOrderId == mfgOrderId.Value);
                if (inventoryId.HasValue) q = q.Where(r => r.InventoryId == inventoryId.Value);
                if (normalizedBatch != null) q = q.Where(r => (r.BatchNo ?? "") == normalizedBatch);
                if (moFilter != null) q = q.Where(r => moFilter.Contains(r.MfgOrderId));

                flows.AddRange(from r in q
                               join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                               join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                               join u in _DbContext.User.AsNoTracking() on r.ConsumedBy equals u.UserId into ug
                               from u in ug.DefaultIfEmpty()
                               select new LineSideFlowRecordDto
                               {
                                   Id = r.Id,
                                   FlowType = (int)LineSideFlowType.Consumption,
                                   FlowTypeName = "耗料",
                                   MfgOrderId = r.MfgOrderId,
                                   MfgOrderNo = mo.MfgOrderNo,
                                   InventoryId = r.InventoryId,
                                   InventoryCode = inv.InventoryCode,
                                   InventoryName = inv.InventoryName,
                                   BatchNo = r.BatchNo ?? "",
                                   Qty = r.ConsumedQty,
                                   ConsumptionMode = r.ConsumptionMode,
                                   OpUserId = r.ConsumedBy,
                                   OpUserName = u != null ? u.UserName : "",
                                   OpDateTime = r.ConsumedAt,
                                   Memo = r.Memo
                               });
            }

            if (!flowType.HasValue || flowType == (int)LineSideFlowType.Return)
            {
                var q = _DbContext.MaterialReturn.AsNoTracking();
                if (mfgOrderId.HasValue) q = q.Where(r => r.MfgOrderId == mfgOrderId.Value);
                if (inventoryId.HasValue) q = q.Where(r => r.InventoryId == inventoryId.Value);
                if (normalizedBatch != null) q = q.Where(r => (r.BatchNo ?? "") == normalizedBatch);
                if (moFilter != null) q = q.Where(r => moFilter.Contains(r.MfgOrderId));

                flows.AddRange(from r in q
                               join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                               join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                               join u in _DbContext.User.AsNoTracking() on r.ReturnedBy equals u.UserId into ug
                               from u in ug.DefaultIfEmpty()
                               select new LineSideFlowRecordDto
                               {
                                   Id = r.Id,
                                   FlowType = (int)LineSideFlowType.Return,
                                   FlowTypeName = "退料",
                                   MfgOrderId = r.MfgOrderId,
                                   MfgOrderNo = mo.MfgOrderNo,
                                   InventoryId = r.InventoryId,
                                   InventoryCode = inv.InventoryCode,
                                   InventoryName = inv.InventoryName,
                                   BatchNo = r.BatchNo ?? "",
                                   Qty = r.ReturnQty,
                                   OpUserId = r.ReturnedBy,
                                   OpUserName = u != null ? u.UserName : "",
                                   OpDateTime = r.ReturnedAt,
                                   Memo = r.ReturnReason
                               });
            }

            return flows.OrderByDescending(f => f.OpDateTime).ToList();
        }

        private List<PendingRequirementDto> BuildPendingRequirements(HashSet<int> moFilter)
        {
            var reqQuery = _DbContext.MaterialRequirement.AsNoTracking();
            if (moFilter != null)
                reqQuery = reqQuery.Where(r => moFilter.Contains(r.MfgOrderId));

            var requestAgg = reqQuery
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId })
                .Select(g => new
                {
                    g.Key.MfgOrderId,
                    g.Key.InventoryId,
                    RequestQty = g.Sum(x => x.RequestQty),
                    LastRequestAt = g.Max(x => x.RequestAt)
                }).ToList();

            var moIds = requestAgg.Select(r => r.MfgOrderId).Distinct().ToHashSet();
            if (moIds.Count == 0)
                return new List<PendingRequirementDto>();

            var receivedAgg = _DbContext.MaterialRecive.AsNoTracking()
                .Where(r => moIds.Contains(r.MfgOrderId))
                .GroupBy(r => new { r.MfgOrderId, r.InventoryId })
                .Select(g => new
                {
                    g.Key.MfgOrderId,
                    g.Key.InventoryId,
                    ReceivedQty = g.Sum(x => x.ReceivedQty)
                }).ToDictionary(r => new MoInvKey(r.MfgOrderId, r.InventoryId));

            var moWcMap = GetActiveMoWorkCenterMap()
                .Where(m => moIds.Contains(m.MfgOrderId))
                .GroupBy(m => m.MfgOrderId)
                .ToDictionary(g => g.Key, g => g.First().WorkCenterId);

            var moInfos = _DbContext.MfgOrder.AsNoTracking()
                .Where(m => moIds.Contains(m.MfgOrderId))
                .ToDictionary(m => m.MfgOrderId);

            var invInfos = _DbContext.Inventory.AsNoTracking()
                .ToDictionary(i => i.InventoryId);

            var wcInfos = _DbContext.WorkCenter.AsNoTracking()
                .ToDictionary(w => w.WorkCenterId);

            var result = new List<PendingRequirementDto>();
            foreach (var item in requestAgg)
            {
                var key = new MoInvKey(item.MfgOrderId, item.InventoryId);
                receivedAgg.TryGetValue(key, out var recv);
                var receivedQty = recv?.ReceivedQty ?? 0;
                var pending = item.RequestQty - receivedQty;
                if (pending <= 0)
                    continue;

                moWcMap.TryGetValue(item.MfgOrderId, out var wcId);
                moInfos.TryGetValue(item.MfgOrderId, out var mo);
                invInfos.TryGetValue(item.InventoryId, out var inv);
                wcInfos.TryGetValue(wcId, out var wc);

                result.Add(new PendingRequirementDto
                {
                    MfgOrderId = item.MfgOrderId,
                    MfgOrderNo = mo?.MfgOrderNo ?? "",
                    WorkCenterId = wcId,
                    WorkCenterCode = wc?.WorkCenterCode ?? "",
                    WorkCenterName = wc?.WorkCenterName ?? "",
                    InventoryId = item.InventoryId,
                    InventoryCode = inv?.InventoryCode ?? "",
                    InventoryName = inv?.InventoryName ?? "",
                    RequestQty = item.RequestQty,
                    ReceivedQty = receivedQty,
                    PendingReceiveQty = pending,
                    LastRequestAt = item.LastRequestAt
                });
            }

            return result.OrderByDescending(p => p.PendingReceiveQty).ToList();
        }

        private LineSideTraceResultDto BuildTraceResult(string entryType, string entryValue, List<LineSideFlowRecordDto> flows)
        {
            var result = new LineSideTraceResultDto
            {
                TraceEntryType = entryType,
                TraceEntryValue = entryValue
            };

            var entryNodeId = $"entry:{entryType}:{entryValue}";
            result.Nodes.Add(new LineSideTraceNodeDto
            {
                NodeId = entryNodeId,
                NodeType = entryType,
                Title = entryType,
                SubTitle = entryValue,
                Detail = $"追溯入口 {entryType}={entryValue}"
            });

            var moIds = flows.Select(f => f.MfgOrderId).Distinct().ToList();
            var moWcMap = GetActiveMoWorkCenterMap().Where(m => moIds.Contains(m.MfgOrderId)).ToList();

            foreach (var moId in moIds)
            {
                var moNodeId = $"mo:{moId}";
                var moNo = flows.First(f => f.MfgOrderId == moId).MfgOrderNo;
                result.Nodes.Add(new LineSideTraceNodeDto
                {
                    NodeId = moNodeId,
                    NodeType = "MfgOrder",
                    Title = moNo,
                    SubTitle = $"MO#{moId}",
                    Detail = "制造订单"
                });
                result.Links.Add(new LineSideTraceLinkDto { FromNodeId = entryNodeId, ToNodeId = moNodeId, Relation = "关联" });
            }

            foreach (var link in moWcMap)
            {
                var wcNodeId = $"wc:{link.WorkCenterId}";
                if (!result.Nodes.Any(n => n.NodeId == wcNodeId))
                {
                    var wc = _DbContext.WorkCenter.AsNoTracking().FirstOrDefault(w => w.WorkCenterId == link.WorkCenterId);
                    result.Nodes.Add(new LineSideTraceNodeDto
                    {
                        NodeId = wcNodeId,
                        NodeType = "WorkCenter",
                        Title = wc?.WorkCenterName ?? link.WorkCenterId.ToString(),
                        SubTitle = wc?.WorkCenterCode ?? "",
                        Detail = "工作中心"
                    });
                }

                result.Links.Add(new LineSideTraceLinkDto
                {
                    FromNodeId = $"mo:{link.MfgOrderId}",
                    ToNodeId = wcNodeId,
                    Relation = "在制归属"
                });
            }

            foreach (var flow in flows)
            {
                var flowNodeId = $"flow:{flow.FlowType}:{flow.Id}";
                result.Nodes.Add(new LineSideTraceNodeDto
                {
                    NodeId = flowNodeId,
                    NodeType = "MaterialFlow",
                    Title = flow.FlowTypeName,
                    SubTitle = $"{flow.InventoryCode} / {flow.BatchNo}",
                    Detail = $"数量 {flow.Qty} @ {flow.OpDateTime:yyyy-MM-dd HH:mm}"
                });
                result.Links.Add(new LineSideTraceLinkDto
                {
                    FromNodeId = $"mo:{flow.MfgOrderId}",
                    ToNodeId = flowNodeId,
                    Relation = flow.FlowTypeName
                });
            }

            return result;
        }

        private static string NormalizeBatchNo(string batchNo) => batchNo ?? "";

        #endregion

        #region 工序在制品聚合

        private List<WorkCenterProductionWipSummaryDto> BuildWorkCenterProductionWipSummaries(int? siteId, int? areaId, int? workCenterId)
        {
            var workCenters = QueryWorkCentersInScope(siteId, areaId, workCenterId);
            if (workCenters.Count == 0)
                return new List<WorkCenterProductionWipSummaryDto>();

            var details = QueryProductionWipDetails(null).ToList();
            var statAt = DateTime.Now;

            return workCenters.Select(wc =>
            {
                var wcDetails = details.Where(d => d.WorkCenterId == wc.WorkCenterId).ToList();
                return new WorkCenterProductionWipSummaryDto
                {
                    WorkCenterId = wc.WorkCenterId,
                    AreaId = wc.AreaId,
                    AreaName = wc.AreaName,
                    WorkCenterCode = wc.WorkCenterCode,
                    WorkCenterName = wc.WorkCenterName,
                    InProcessWorkOrderCount = wcDetails.Count,
                    PlanQty = wcDetails.Sum(d => d.PlanQty),
                    ReportedQty = wcDetails.Sum(d => d.ReportedQty),
                    BadQty = wcDetails.Sum(d => d.BadQty),
                    ProductionWipQty = wcDetails.Sum(d => d.ProductionWipQty),
                    StatAt = statAt
                };
            }).ToList();
        }

        /// <summary>
        /// 查询执行中工单的工序在制品明细；workCenterId 为空时返回全部。
        /// </summary>
        private IQueryable<ProductionWipDetailDto> QueryProductionWipDetails(int? workCenterId)
        {
            var inProcessStatus = (int)WorkOrderStatus.InProcess;
            var activeStatus = (int)RcdStatus.Active;

            var query = from woca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                        where woca.RcdStatus == activeStatus
                        join wo in _DbContext.WorkOrder.AsNoTracking() on woca.WorkOrderId equals wo.WorkOrderId
                        where wo.WorkOrderStatus == inProcessStatus
                        join wc in _DbContext.WorkCenter.AsNoTracking() on woca.WorkCenterId equals wc.WorkCenterId
                        join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                        join prod in _DbContext.Inventory.AsNoTracking() on wo.ProductId equals prod.InventoryId
                        join op in _DbContext.RoutingOperation.AsNoTracking() on wo.OperationId equals op.OperationId into opg
                        from op in opg.DefaultIfEmpty()
                        where !workCenterId.HasValue || woca.WorkCenterId == workCenterId.Value
                        select new ProductionWipDetailDto
                        {
                            WorkOrderId = wo.WorkOrderId,
                            WorkOrderNo = wo.WorkOrderNo,
                            MfgOrderId = wo.MfgOrderId,
                            MfgOrderNo = mo.MfgOrderNo,
                            WorkCenterId = wc.WorkCenterId,
                            WorkCenterCode = wc.WorkCenterCode,
                            WorkCenterName = wc.WorkCenterName,
                            OperationId = wo.OperationId,
                            OperationName = op != null ? op.OperationName : "",
                            OperationSn = op != null ? op.OperationSn : (int?)null,
                            ProductId = wo.ProductId,
                            ProductCode = prod.InventoryCode,
                            ProductName = prod.InventoryName,
                            WorkOrderStatus = wo.WorkOrderStatus,
                            PlanQty = wo.Qty,
                            ReportedQty = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Sum(w => (decimal?)w.Qty) ?? 0,
                            BadQty = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Sum(w => (decimal?)w.BadQty) ?? 0,
                            StartDateTime = wo.StartDateTime,
                            LastReportAt = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Max(w => (DateTime?)w.WorkCpltOrderDate.ToDateTime(TimeOnly.MinValue))
                        };

            return query.ToList().Select(d =>
            {
                d.ProductionWipQty = d.PlanQty - d.ReportedQty;
                return d;
            }).AsQueryable();
        }

        #endregion

        #region 内部类型

        private sealed class MoWorkCenterLink
        {
            public int MfgOrderId { get; set; }
            public int WorkCenterId { get; set; }
        }

        private sealed class WorkCenterBaseInfo
        {
            public int WorkCenterId { get; set; }
            public int AreaId { get; set; }
            public string AreaName { get; set; }
            public int SiteId { get; set; }
            public string WorkCenterCode { get; set; }
            public string WorkCenterName { get; set; }
        }

        private sealed class BatchAggRow
        {
            public int MfgOrderId { get; set; }
            public int InventoryId { get; set; }
            public string BatchNo { get; set; }
            public decimal ReceivedQty { get; set; }
            public decimal ConsumedQty { get; set; }
            public decimal ReturnedQty { get; set; }
            public DateTime? LastReceiveAt { get; set; }
            public DateTime? LastConsumeAt { get; set; }
        }

        private readonly struct BatchKey : IEquatable<BatchKey>
        {
            public BatchKey(int mfgOrderId, int inventoryId, string batchNo)
            {
                MfgOrderId = mfgOrderId;
                InventoryId = inventoryId;
                BatchNo = batchNo ?? "";
            }

            public int MfgOrderId { get; }
            public int InventoryId { get; }
            public string BatchNo { get; }

            public bool Equals(BatchKey other) =>
                MfgOrderId == other.MfgOrderId && InventoryId == other.InventoryId && BatchNo == other.BatchNo;

            public override bool Equals(object obj) => obj is BatchKey other && Equals(other);

            public override int GetHashCode() => HashCode.Combine(MfgOrderId, InventoryId, BatchNo);
        }

        private readonly struct MoInvKey : IEquatable<MoInvKey>
        {
            public MoInvKey(int mfgOrderId, int inventoryId)
            {
                MfgOrderId = mfgOrderId;
                InventoryId = inventoryId;
            }

            public int MfgOrderId { get; }
            public int InventoryId { get; }

            public bool Equals(MoInvKey other) =>
                MfgOrderId == other.MfgOrderId && InventoryId == other.InventoryId;

            public override bool Equals(object obj) => obj is MoInvKey other && Equals(other);

            public override int GetHashCode() => HashCode.Combine(MfgOrderId, InventoryId);
        }

        #endregion
    }
}
