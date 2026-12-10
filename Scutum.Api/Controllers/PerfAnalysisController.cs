using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 绩效分析：指标定义、立方查询、Fact/Cube 补算
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "PerfAnalysis")]
    public class PerfAnalysisController : ControllerBase
    {
        private static readonly SemaphoreSlim RebuildGate = new(1, 1);

        private readonly IPerfAnalysisService _Service;
        private readonly IServiceScopeFactory _ScopeFactory;
        private readonly ILogger<PerfAnalysisController> _Logger;

        public PerfAnalysisController(
            IPerfAnalysisService service,
            IServiceScopeFactory scopeFactory,
            ILogger<PerfAnalysisController> logger)
        {
            _Service = service;
            _ScopeFactory = scopeFactory;
            _Logger = logger;
        }

        #region Indicator

        [HttpPost]
        public ExecResult CreateIndicator(IndicatorDto entity)
        {
            _Service.CreateIndicator(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateIndicator(IndicatorDto entity)
        {
            _Service.UpdateIndicator(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteIndicatorById(int id)
        {
            _Service.DeleteIndicatorByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<IndicatorDto> GetIndicatorById(int id)
        {
            return ExecResult.Success(_Service.GetIndicatorByID(id));
        }

        [HttpPost]
        public ExecResult<QueryResult<IndicatorDto>> GetIndicatorList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetIndicatorList(queryCondition));
        }

        [HttpGet]
        public ExecResult<List<EnumEntry<IndicatorType, int>>> GetIndicatorTypeList()
        {
            return ExecResult.Success(_Service.GetIndicatorTypeList());
        }

        [HttpGet]
        public ExecResult<List<EnumEntry<TimeGranularity, int>>> GetTimeGranularityList()
        {
            return ExecResult.Success(_Service.GetTimeGranularityList());
        }

        [HttpGet]
        public ExecResult<List<EnumEntry<SpaceGranularity, int>>> GetSpaceGranularityList()
        {
            return ExecResult.Success(_Service.GetSpaceGranularityList());
        }

        #endregion

        #region IndicatorDef

        [HttpPost]
        public ExecResult CreateIndicatorDef(IndicatorDefDto entity)
        {
            _Service.CreateIndicatorDef(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateIndicatorDef(IndicatorDefDto entity)
        {
            _Service.UpdateIndicatorDef(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteIndicatorDefById(int id)
        {
            _Service.DeleteIndicatorDefByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<IndicatorDefDto> GetIndicatorDefById(int id)
        {
            return ExecResult.Success(_Service.GetIndicatorDefByID(id));
        }

        [HttpPost]
        public ExecResult<QueryResult<IndicatorDefDto>> GetIndicatorDefList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetIndicatorDefList(queryCondition));
        }

        #endregion

        #region IndicatorCube

        [HttpPost]
        public ExecResult<QueryResult<IndicatorCubeDto>> GetIndicatorCubeList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetIndicatorCubeList(queryCondition));
        }

        [HttpPost]
        public ExecResult<List<IndicatorCubeDto>> QueryIndicatorCube(IndicatorCubeQueryDto query)
        {
            return ExecResult.Success(_Service.QueryIndicatorCube(query));
        }

        #endregion

        #region Rebuild

        [HttpPost]
        public ExecResult RebuildFact(DateTime fromDate, DateTime toDate)
        {
            _Service.RebuildFact(DateOnly.FromDateTime(fromDate), DateOnly.FromDateTime(toDate));
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult RebuildCube(DateTime fromDate, DateTime toDate)
        {
            _Service.RebuildCube(DateOnly.FromDateTime(fromDate), DateOnly.FromDateTime(toDate));
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult RebuildWorkCenterAgg(DateTime fromDate, DateTime toDate)
        {
            _Service.RebuildWorkCenterAgg(DateOnly.FromDateTime(fromDate), DateOnly.FromDateTime(toDate));
            return ExecResult.Success();
        }

        /// <summary>
        /// 清空并重算指定日期范围内的设备状态段，以及 FactEq。
        /// 重算可能超过网关等待时间，因此立即返回，在后台执行。
        /// </summary>
        [HttpPost]
        public ExecResult RebuildEqStatusAndFact(DateTime fromDate, DateTime toDate)
        {
            var from = DateOnly.FromDateTime(fromDate);
            var to = DateOnly.FromDateTime(toDate);
            if (to < from)
                throw new BusinessException("结束日期不能早于开始日期。");
            if (!RebuildGate.Wait(0))
                throw new BusinessException("已有重算在进行，请稍后再试。");

            _ = Task.Run(() =>
            {
                try
                {
                    using var scope = _ScopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IPerfAnalysisService>();
                    service.RebuildEqStatusAndFact(from, to);
                    _Logger.LogWarning("RebuildEqStatusAndFact 完成 {From} 至 {To}", from, to);
                }
                catch (Exception ex)
                {
                    _Logger.LogError(ex, "RebuildEqStatusAndFact 失败 {From} 至 {To}", from, to);
                }
                finally
                {
                    RebuildGate.Release();
                }
            });

            return ExecResult.Success((object)"已开始重算，请稍后查询结果，不要重复提交。");
        }

        #endregion

        #region Fact

        /// <summary>
        /// 按设备与时间范围查询状态段。查询起点落在某段中间时，该段开始时间改为查询起点；超出查询终点的结束时间改为查询终点。
        /// </summary>
        [HttpGet]
        public ExecResult<List<EqStatusConcatDto>> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            return ExecResult.Success(_Service.GetEqStatusConcatList(eqId, beginDateTime, endDateTime));
        }

        /// <summary>
        /// 按设备与统计日查询状态段（开动率明细弹框与列表 StatsDate 汇总对齐）。
        /// </summary>
        [HttpGet]
        public ExecResult<List<EqStatusConcatDto>> GetEqStatusConcatListByStatsDate(int eqId, DateOnly statsDate)
        {
            return ExecResult.Success(_Service.GetEqStatusConcatListByStatsDate(eqId, statsDate));
        }

        [HttpPost]
        public ExecResult<QueryResult<FactEqDto>> GetFactEqList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetFactEqList(queryCondition));
        }

        [HttpPost]
        public ExecResult<QueryResult<FactLaborDto>> GetFactLaborList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetFactLaborList(queryCondition));
        }

        [HttpPost]
        public ExecResult<QueryResult<FactQualityDto>> GetFactQualityList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetFactQualityList(queryCondition));
        }

        [HttpPost]
        public ExecResult<QueryResult<FactProdDto>> GetFactProdList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetFactProdList(queryCondition));
        }

        /// <summary>
        /// 开动率分析（汇总 + 趋势）。
        /// filterConditions：QueryDate、AreaId、WorkCenterId、TrendType；不要传 pageCondition。
        /// </summary>
        [HttpPost]
        public ExecResult<OperatingRateAnalysisDto> GetOperatingRateAnalysis(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetOperatingRateAnalysis(queryCondition));
        }

        /// <summary>
        /// 开动率明细分页（按生产中心）。
        /// filterConditions：QueryDate、AreaId、WorkCenterId；pageCondition 分页。
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<OperatingRateDetailDto>> GetOperatingRateDetailList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetOperatingRateDetailList(queryCondition));
        }

        /// <summary>
        /// 维保统计 KPI。filterConditions：BeginDate、EndDate、AreaId、EqClassId、EqId；不要传 pageCondition。
        /// </summary>
        [HttpPost]
        public ExecResult<MaintStatsSummaryDto> GetMaintStatsSummary(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetMaintStatsSummary(queryCondition));
        }

        /// <summary>点检日趋势。filterConditions 同上；不要传 pageCondition。</summary>
        [HttpPost]
        public ExecResult<List<InspTrendPointDto>> GetInspTrend(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetInspTrend(queryCondition));
        }

        /// <summary>故障类型分布。filterConditions 同上；不要传 pageCondition。</summary>
        [HttpPost]
        public ExecResult<List<FailureTypeShareDto>> GetFailureTypeShareList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetFailureTypeShareList(queryCondition));
        }

        /// <summary>同类故障再报修率。filterConditions 同上；不要传 pageCondition。</summary>
        [HttpPost]
        public ExecResult<List<FailureRerepairRowDto>> GetFailureRerepairList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetFailureRerepairList(queryCondition));
        }

        /// <summary>机台故障排行 TOP10。filterConditions 同上；不要传 pageCondition。</summary>
        [HttpPost]
        public ExecResult<List<EqFailureRankRowDto>> GetEqFailureRankList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetEqFailureRankList(queryCondition));
        }

        #endregion
    }
}
