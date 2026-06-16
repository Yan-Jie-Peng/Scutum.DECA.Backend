using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "PerfAnalysis")]
    public class PerfAnalysisController : ControllerBase
    {
        private IPerfAnalysisService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public PerfAnalysisController(IPerfAnalysisService service)
        {
            _Service = service;
        }

        #region 设备相关

        [HttpPost]
        public ExecResult<List<DailyOeeDto>> GetWorkCenterOeeRate(int workCenterId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetWorkCenterOeeRate(workCenterId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<DailyOeeDto>> GetEqOeeRate(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqOeeRate(eqId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<OutputAndCtDto>> GetWorkCenterOutputAndCtRate(int workCenterId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetWorkCenterOutputAndCtRate(workCenterId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<OutputAndCtDto>> GetEqOutputAndCtRate(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqOutputAndCtRate(eqId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<EqCrossSectionalDataDto>> GetEqCrossSectionalDataList(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqCrossSectionalDataList(eqId, eqParamTypeId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<DailyOutputDto>> GetEqOutputStatistic(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqOutputStatistic(eqId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<OeeDto> GetEqOeeStatistic(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqOeeStatistic(eqId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        #endregion

        #region 订单相关

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<WorkOrderOutputResultDto> GetWoOutputById(int workOrderId)
        {
            var result = _Service.GetWoOutputById(workOrderId);
            return ExecResult.Success(result);
        }

        #endregion

        #region 生产相关

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<AreaDayAggDto> GetAreaDailyKpi(List<int> areaIds, DateTime statsDateTime)
        {
            var result = _Service.GetAreaDailyKpi(areaIds, statsDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<IList<AreaDayAggDto>> GetAreaPeriodKpi(List<int> areaIds, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetAreaPeriodKpi(areaIds, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
