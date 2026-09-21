using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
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
        private readonly IPerfAnalysisService _Service;

        public PerfAnalysisController(IPerfAnalysisService service)
        {
            _Service = service;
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

        #endregion

        #region Fact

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

        #endregion
    }
}
