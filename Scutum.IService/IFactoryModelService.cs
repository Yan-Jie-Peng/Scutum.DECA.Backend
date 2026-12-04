using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;

namespace Scutum.IService
{
    /// <summary>
    /// 工厂模型服务：Enterprise、Site、Area、WorkCenter、WorkUnit、Eq、StorageZone、StorageUnit
    /// </summary>
    public interface IFactoryModelService
    {
        List<Core.EnumEntry<Core.PhysicalModelType, int>> GetPhysicalModelTypeList();

        List<Core.EnumEntry<Core.StorageType, int>> GetStorageTypeList();

        #region Enterprise

        void SetEnterprise(EnterpriseDto entity);

        EnterpriseDto GetEnterprise();

        #endregion

        #region Site

        int CreateSite(SiteDto entity);

        void UpdateSite(SiteDto entity);

        void DeleteSiteById(int id);

        SiteDto GetSiteById(int id);

        QueryResult<SiteDto> GetSiteList(QueryCondition queryCondition);

        #endregion

        #region Area

        void CreateArea(AreaDto entity);

        void UpdateArea(AreaDto entity);

        void DeleteAreaById(int id);

        AreaDto GetAreaById(int id);

        QueryResult<AreaDto> GetAreaList(QueryCondition queryCondition);

        #endregion

        #region WorkCenter

        List<Core.EnumEntry<Core.WorkCenterType, int>> GetWorkCenterTypeList();

        int CreateWorkCenter(WorkCenterDto entity);

        void UpdateWorkCenter(WorkCenterDto entity);

        void DeleteWorkCenterById(int id);

        WorkCenterDto GetWorkCenterById(int id);

        QueryResult<WorkCenterDto> GetWorkCenterList(QueryCondition queryCondition);

        #endregion

        #region WorkUnit

        int CreateWorkUnit(WorkUnitDto entity);

        void UpdateWorkUnit(WorkUnitDto entity);

        void DeleteWorkUnitById(int id);

        WorkUnitDto GetWorkUnitById(int id);

        QueryResult<WorkUnitDto> GetWorkUnitList(QueryCondition queryCondition);

        void CreateWorkUnitEq(EqDto entity, int workUnitId, bool isHost);

        void UpdateWorkUnitEq(EqDto entity, int workUnitId, bool isHost);

        List<EqDto> GetWorkUnitEqList(int workUnitId);

        void SaveUnitEqAsgmt(int workUnitId, List<EqDto> entities);

        #endregion

        #region Eq

        List<Core.EnumEntry<Core.EqFuncType, int>> GetEqFuncTypeList();

        void CreateEq(EqDto entity);

        void UpdateEq(EqDto entity);

        void DeleteEq(int eqId);

        void EnableEq(int id);

        void DisableEq(int id);

        EqDto GetEqById(int id);

        /// <summary>
        /// 获取设备列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        QueryResult<EqDto> GetEqList(QueryCondition queryCondition);

        #region EqParam

        /// <summary>
        /// 获取设备参数的实时值
        /// </summary>
        /// <param name="eqId">设备Id</param>
        /// <param name="eqParamTypeId">设备参数类型Id</param>
        /// <returns></returns>
        List<EqParamItemDto> GetEqParamRealTimeData(int eqId, int eqParamTypeId);

        /// <summary>
        /// 获取设备参数的历史记录
        /// </summary>
        /// <param name="eqId">设备Id</param>
        /// <param name="eqParamTypeId">设备参数类型Id</param>
        /// <param name="beginDateTime">开始时间</param>
        /// <param name="endDateTime">结束时间</param>
        /// <returns></returns>
        List<EqParamItemDto> GetEqParamHistoricalData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime);

        /// <summary>
        /// 获取设备参数的变更记录
        /// </summary>
        /// <param name="eqId">设备Id</param>
        /// <param name="paramId">参数Id</param>
        /// <param name="beginDateTime">开始时间</param>
        /// <param name="endDateTime">结束时间</param>
        /// <returns></returns>
        List<EqParamItemDto> GetEqParamChangedData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime);

        /// <summary>
        /// 获取设备参数的时序记录
        /// </summary>
        /// <param name="eqId">设备Id</param>
        /// <param name="paramId">参数Id</param>
        /// <param name="beginDateTime">开始时间</param>
        /// <param name="endDateTime">结束时间</param>
        /// <returns></returns>
        List<TagValueDto> GetEqParamTimeSeriesData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime);

        /// <summary>
        /// 获取设备参数发生计次记录
        /// </summary>
        /// <param name="eqId">设备Id</param>
        /// <param name="eqParamTypeId">参数Id</param>
        /// <param name="targetParamValue">目标参数值</param>
        /// <param name="beginDateTime">开始时间</param>
        /// <param name="endDateTime">结束时间</param>
        /// <returns></returns>
        List<TagValueToCountDto> GetEqParamToCountData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime);

        /// <summary>
        /// 获取设备参数发生计时记录
        /// </summary>
        /// <param name="eqId">设备Id</param>
        /// <param name="eqParamTypeId">参数Id</param>
        /// <param name="targetParamValue">目标参数值</param>
        /// <param name="beginDateTime">开始时间</param>
        /// <param name="endDateTime">结束时间</param>
        /// <returns></returns>
        List<TagValueToTimeDto> GetEqParamToTimeData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime);

        List<EqStatusConcatDto> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime);

        List<EqParamItemDto> GetEqParamsChangedData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime);

        /// <summary>
        /// 参数变更记录分页列表（设备报表）。
        /// 筛选：BeginDateTime/EndDateTime（必填）、AreaId、EqId、ParamId（均可选，0/不传表示不限）。
        /// </summary>
        QueryResult<EqParamItemDto> GetEqParamChangeRecordList(QueryCondition queryCondition);

        /// <summary>
        /// 设备报警分析汇总：趋势、设备 TOP10、类型 TOP8。
        /// 筛选：BeginDateTime/EndDateTime（必填）、AreaId、WorkCenterId（均可选，0/不传表示不限）。
        /// 勿传 pageCondition。
        /// </summary>
        EqAlarmAnalysisDto GetEqAlarmAnalysis(QueryCondition queryCondition);

        /// <summary>
        /// 设备报警明细分页列表（最新在前）。
        /// 筛选：BeginDateTime/EndDateTime（必填）、AreaId、WorkCenterId（可选）；pageCondition 分页。
        /// </summary>
        QueryResult<EqAlarmDto> GetEqAlarmDetailList(QueryCondition queryCondition);

        #endregion

        #endregion

        #region StorageZone

        void CreateStorageZone(StorageZoneDto entity);

        void UpdateStorageZone(StorageZoneDto entity);

        void DeleteStorageZoneById(int id);

        StorageZoneDto GetStorageZoneById(int id);

        QueryResult<StorageZoneDto> GetStorageZoneList(QueryCondition queryCondition);

        #endregion

        #region StorageUnit

        void CreateStorageUnit(StorageUnitDto entity);

        void UpdateStorageUnit(StorageUnitDto entity);

        void DeleteStorageUnitById(int id);

        StorageUnitDto GetStorageUnitById(int id);

        QueryResult<StorageUnitDto> GetStorageUnitList(QueryCondition queryCondition);

        #endregion
    }
}
