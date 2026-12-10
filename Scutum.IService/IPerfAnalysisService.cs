using System;
using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 绩效服务：Fact 聚合、Indicator/Def 维护、IndicatorCube 上卷与查询
    /// </summary>
    public interface IPerfAnalysisService
    {
        #region Indicator

        void CreateIndicator(IndicatorDto entity);

        void UpdateIndicator(IndicatorDto entity);

        void DeleteIndicatorByID(int id);

        IndicatorDto GetIndicatorByID(int id);

        QueryResult<IndicatorDto> GetIndicatorList(QueryCondition queryCondition);

        List<EnumEntry<IndicatorType, int>> GetIndicatorTypeList();

        List<EnumEntry<TimeGranularity, int>> GetTimeGranularityList();

        List<EnumEntry<SpaceGranularity, int>> GetSpaceGranularityList();

        #endregion

        #region IndicatorDef

        void CreateIndicatorDef(IndicatorDefDto entity);

        void UpdateIndicatorDef(IndicatorDefDto entity);

        void DeleteIndicatorDefByID(int id);

        IndicatorDefDto GetIndicatorDefByID(int id);

        QueryResult<IndicatorDefDto> GetIndicatorDefList(QueryCondition queryCondition);

        #endregion

        #region IndicatorCube

        QueryResult<IndicatorCubeDto> GetIndicatorCubeList(QueryCondition queryCondition);

        List<IndicatorCubeDto> QueryIndicatorCube(IndicatorCubeQueryDto query);

        #endregion

        #region Aggregate / Rebuild

        /// <summary>
        /// 聚合指定日期范围内的 Fact*（含起止日）
        /// </summary>
        void AggregateFacts(DateOnly fromDate, DateOnly toDate);

        /// <summary>
        /// 按生效 IndicatorDef 从 Fact* 上卷 IndicatorCube
        /// </summary>
        void AggregateIndicatorCube(DateOnly fromDate, DateOnly toDate);

        void RebuildFact(DateOnly fromDate, DateOnly toDate);

        void RebuildCube(DateOnly fromDate, DateOnly toDate);

        /// <summary>
        /// 按工作中心+统计日写入 WorkCenterAgg
        /// </summary>
        void AggregateWorkCenterAgg(DateOnly fromDate, DateOnly toDate);

        void RebuildWorkCenterAgg(DateOnly fromDate, DateOnly toDate);

        /// <summary>
        /// 按四层优先级重写设备状态段，并重算该日期范围的 FactEq。
        /// </summary>
        void RebuildEqStatusAndFact(DateOnly fromDate, DateOnly toDate);

        #endregion

        List<EqStatusConcatDto> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime);

        /// <summary>
        /// 开动率弹框：按生产中心 + 查询日返回与列表同源的四态汇总及状态段。
        /// </summary>
        OperatingRateDayStatusDto GetOperatingRateDayStatus(int workCenterId, DateOnly queryDate);

        QueryResult<FactEqDto> GetFactEqList(QueryCondition queryCondition);
        QueryResult<FactLaborDto> GetFactLaborList(QueryCondition queryCondition);
        QueryResult<FactProdDto> GetFactProdList(QueryCondition queryCondition);
        QueryResult<FactQualityDto> GetFactQualityList(QueryCondition queryCondition);

        /// <summary>
        /// 开动率分析：查询日汇总 + 日/周/月趋势。
        /// 筛选：QueryDate（必填）、AreaId、WorkCenterId、TrendType（day/week/month，默认 day）。
        /// 勿传 pageCondition。
        /// </summary>
        OperatingRateAnalysisDto GetOperatingRateAnalysis(QueryCondition queryCondition);

        /// <summary>
        /// 开动率明细分页（按生产中心，查询日）。
        /// 筛选：QueryDate（必填）、AreaId、WorkCenterId；pageCondition 分页。
        /// </summary>
        QueryResult<OperatingRateDetailDto> GetOperatingRateDetailList(QueryCondition queryCondition);

        /// <summary>
        /// 维保统计 KPI。筛选：BeginDate、EndDate（必填）、AreaId、EqClassId、EqId。勿传 pageCondition。
        /// </summary>
        MaintStatsSummaryDto GetMaintStatsSummary(QueryCondition queryCondition);

        /// <summary>点检日趋势（次数 + 合格率）。筛选同上。勿传 pageCondition。</summary>
        List<InspTrendPointDto> GetInspTrend(QueryCondition queryCondition);

        /// <summary>故障类型分布。筛选同上。勿传 pageCondition。</summary>
        List<FailureTypeShareDto> GetFailureTypeShareList(QueryCondition queryCondition);

        /// <summary>同类故障再报修率。筛选同上。勿传 pageCondition。</summary>
        List<FailureRerepairRowDto> GetFailureRerepairList(QueryCondition queryCondition);

        /// <summary>机台故障排行 TOP10。筛选同上。勿传 pageCondition。</summary>
        List<EqFailureRankRowDto> GetEqFailureRankList(QueryCondition queryCondition);
    }
}
