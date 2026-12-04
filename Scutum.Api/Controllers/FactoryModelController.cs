using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 企业、工厂、区域、生产中心、生产单元、存储区、存储单元接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "FactoryModel")]
    public class FactoryModelController : ControllerBase
    {
        private readonly IFactoryModelService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public FactoryModelController(IFactoryModelService service)
        {
            _Service = service;
        }

        /// <summary>
        /// 查询PhysicalModelType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.PhysicalModelType, int>>> GetPhysicalModelTypeList()
        {
            var result = _Service.GetPhysicalModelTypeList();
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.StorageType, int>>> GetStorageTypeList()
        {
            var result = _Service.GetStorageTypeList();
            return ExecResult.Success(result);
        }

        #region Enterprise

        /// <summary>
        /// 创建企业信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult SetEnterprise(EnterpriseDto entity)
        {
            _Service.SetEnterprise(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 获取企业信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<EnterpriseDto> GetEnterprise()
        {
            var result = _Service.GetEnterprise();
            return ExecResult.Success(result);
        }

        #endregion

        #region Site

        /// <summary>
        /// 创建工厂
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateSite(SiteDto entity)
        {
            _Service.CreateSite(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑工厂
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateSite(SiteDto entity)
        {
            _Service.UpdateSite(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除工厂
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteSiteById(int id)
        {
            _Service.DeleteSiteById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询工厂
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<SiteDto> GetSiteById(int id)
        {
            var result = _Service.GetSiteById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工厂列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SiteDto>> GetSiteList(QueryCondition queryCondition)
        {
            var result = _Service.GetSiteList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Area

        /// <summary>
        /// 创建区域
        /// </summary>
        /// <param name="entity">区域实体</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateArea(AreaDto entity)
        {
            _Service.CreateArea(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑区域
        /// </summary>
        /// <param name="entity">区域实体</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateArea(AreaDto entity)
        {
            _Service.UpdateArea(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除区域
        /// </summary>
        /// <param name="id">区域ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteAreaById(int id)
        {
            _Service.DeleteAreaById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询区域
        /// </summary>
        /// <param name="id">区域ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<AreaDto> GetAreaById(int id)
        {
            var result = _Service.GetAreaById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询区域列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分�?/param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<AreaDto>> GetAreaList(QueryCondition queryCondition)
        {
            var result = _Service.GetAreaList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region WorkCenter

        /// <summary>
        /// 查询WorkCenterType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.WorkCenterType, int>>> GetWorkCenterTypeList()
        {
            var result = _Service.GetWorkCenterTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建生产中心
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<int> CreateWorkCenter(WorkCenterDto entity)
        {
            var result = _Service.CreateWorkCenter(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑生产中心
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateWorkCenter(WorkCenterDto entity)
        {
            _Service.UpdateWorkCenter(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除生产中心
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteWorkCenterById(int id)
        {
            _Service.DeleteWorkCenterById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询生产中心
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<WorkCenterDto> GetWorkCenterById(int id)
        {
            var result = _Service.GetWorkCenterById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询生产中心列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<WorkCenterDto>> GetWorkCenterList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkCenterList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region WorkUnit

        /// <summary>
        /// 创建生产单元
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<int> CreateWorkUnit(WorkUnitDto entity)
        {
            var result = _Service.CreateWorkUnit(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑生产单元
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateWorkUnit(WorkUnitDto entity)
        {
            _Service.UpdateWorkUnit(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除生产单元
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteWorkUnitById(int id)
        {
            _Service.DeleteWorkUnitById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询生产单元
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<WorkUnitDto> GetWorkUnitById(int id)
        {
            var result = _Service.GetWorkUnitById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询生产单元列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<WorkUnitDto>> GetWorkUnitList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkUnitList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult CreateWorkUnitEq(EqDto entity, int workUnitId, bool isHost)
        {
            _Service.CreateWorkUnitEq(entity, workUnitId, isHost);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateWorkUnitEq(EqDto entity, int workUnitId, bool isHost)
        {
            _Service.UpdateWorkUnitEq(entity, workUnitId, isHost);
            return ExecResult.Success();
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<EqDto>> GetWorkUnitEqList(int workUnitId)
        {
            var result = _Service.GetWorkUnitEqList(workUnitId);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult SaveUnitEqAsgmt(List<EqDto> entities, int workUnitId)
        {
            _Service.SaveUnitEqAsgmt(workUnitId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region Eq

        /// <summary>
        /// 查询EqFuncType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.EqFuncType, int>>> GetEqFuncTypeList()
        {
            var result = _Service.GetEqFuncTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建Eq
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEq(EqDto entity)
        {
            _Service.CreateEq(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑Eq
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateEq(EqDto entity)
        {
            _Service.UpdateEq(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Eq
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteEqById(int id)
        {
            _Service.DeleteEq(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 启用Eq
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult EnableEqById(int id)
        {
            _Service.EnableEq(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 停用Eq
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DisableEqById(int id)
        {
            _Service.DisableEq(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Eq
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<EqDto> GetEqById(int id)
        {
            var result = _Service.GetEqById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Eq列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<EqDto>> GetEqList(QueryCondition queryCondition)
        {
            var result = _Service.GetEqList(queryCondition);
            return ExecResult.Success(result);
        }

        #region EqParam

        /// <summary>
        /// 查询实时数据
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="eqParamTypeId"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EqParamItemDto>> GetEqParamRealTimeData(int eqId, int eqParamTypeId)
        {
            var result = _Service.GetEqParamRealTimeData(eqId, eqParamTypeId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询历史数据
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="eqParamTypeId"></param>
        /// <param name="beginDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EqParamItemDto>> GetEqParamHistoricalData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqParamHistoricalData(eqId, eqParamTypeId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询变更记录
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="paramId"></param>
        /// <param name="beginDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EqParamItemDto>> GetEqParamChangedData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqParamChangedData(eqId, paramId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="paramId"></param>
        /// <param name="beginDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<TagValueDto>> GetEqParamTimeSeriesData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqParamTimeSeriesData(eqId, paramId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="eqParamTypeId"></param>
        /// <param name="targetParamValue"></param>
        /// <param name="beginDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<TagValueToCountDto>> GetEqParamToCountData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqParamToCountData(eqId, eqParamTypeId, targetParamValue, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="eqParamTypeId"></param>
        /// <param name="targetParamValue"></param>
        /// <param name="beginDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<TagValueToTimeDto>> GetEqParamToTimeData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqParamToTimeData(eqId, eqParamTypeId, targetParamValue, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<EqStatusConcatDto>> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqStatusConcatList(eqId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询变更记录
        /// </summary>
        /// <param name="eqId"></param>
        /// <param name="eqParamTypeId"></param>
        /// <param name="beginDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EqParamItemDto>> GetEqParamsChangedData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            var result = _Service.GetEqParamsChangedData(eqId, eqParamTypeId, beginDateTime, endDateTime);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 参数变更记录分页列表（设备报表用）。
        /// filterConditions：BeginDateTime、EndDateTime、AreaId、EqId、ParamId；pageCondition 分页。
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<EqParamItemDto>> GetEqParamChangeRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetEqParamChangeRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 设备报警分析汇总（趋势 / 设备 TOP10 / 类型 TOP8）。
        /// filterConditions：BeginDateTime、EndDateTime、AreaId、WorkCenterId（后两者可选）。不要传 pageCondition。
        /// </summary>
        [HttpPost]
        public ExecResult<EqAlarmAnalysisDto> GetEqAlarmAnalysis(QueryCondition queryCondition)
        {
            var result = _Service.GetEqAlarmAnalysis(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 设备报警明细分页列表（最新在前）。
        /// filterConditions：BeginDateTime、EndDateTime、AreaId、WorkCenterId（后两者可选）；pageCondition 分页。
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<EqAlarmDto>> GetEqAlarmDetailList(QueryCondition queryCondition)
        {
            var result = _Service.GetEqAlarmDetailList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #endregion

        #region StorageZone

        /// <summary>
        /// 创建存储区
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateStorageZone(StorageZoneDto entity)
        {
            _Service.CreateStorageZone(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑存储区
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateStorageZone(StorageZoneDto entity)
        {
            _Service.UpdateStorageZone(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除存储区
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteStorageZoneById(int id)
        {
            _Service.DeleteStorageZoneById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询存储区
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<StorageZoneDto> GetStorageZoneById(int id)
        {
            var result = _Service.GetStorageZoneById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询存储区列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<StorageZoneDto>> GetStorageZoneList(QueryCondition queryCondition)
        {
            var result = _Service.GetStorageZoneList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region StorageUnit

        /// <summary>
        /// 创建存储单元
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateStorageUnit(StorageUnitDto entity)
        {
            _Service.CreateStorageUnit(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑存储单元
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateStorageUnit(StorageUnitDto entity)
        {
            _Service.UpdateStorageUnit(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除存储单元
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteStorageUnitById(int id)
        {
            _Service.DeleteStorageUnitById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询存储单元
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<StorageUnitDto> GetStorageUnitById(int id)
        {
            var result = _Service.GetStorageUnitById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询存储单元列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<StorageUnitDto>> GetStorageUnitList(QueryCondition queryCondition)
        {
            var result = _Service.GetStorageUnitList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
