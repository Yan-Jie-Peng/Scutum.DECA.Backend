using System;
using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 绩效服务：系统涉及关键性能指标，Ind Dto与Rpt的Dto的区别在Rpt呈现具体内容，有丰富的扩展信息及查询条件，指标聚焦于数值
    /// </summary>
    public interface IPerfAnalysisService
    {
        #region 设备相关

        List<DailyOeeDto> GetWorkCenterOeeRate(int workCenterId, DateTime beginDateTime, DateTime endDateTime);

        List<DailyOeeDto> GetEqOeeRate(int eqId, DateTime beginDateTime, DateTime endDateTime);

        List<OutputAndCtDto> GetWorkCenterOutputAndCtRate(int workCenterId, DateTime beginDateTime, DateTime endDateTime);

        List<OutputAndCtDto> GetEqOutputAndCtRate(int eqId, DateTime beginDateTime, DateTime endDateTime);

        List<EqCrossSectionalDataDto> GetEqCrossSectionalDataList(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime);

        List<DailyOutputDto> GetEqOutputStatistic(int eqId, DateTime beginDateTime, DateTime endDateTime);

        OeeDto GetEqOeeStatistic(int eqId, DateTime beginDateTime, DateTime endDateTime);

        #endregion

        #region 工单相关

        WorkOrderOutputResultDto GetWoOutputById(int workOrderId);

        #endregion

        #region 生产相关

        AreaDayAggDto GetAreaDailyKpi(List<int> areaIds, DateTime statsDateTime);

        IList<AreaDayAggDto> GetAreaPeriodKpi(List<int> areaIds, DateTime beginDateTime, DateTime endDateTime);

        #endregion

    }
}
