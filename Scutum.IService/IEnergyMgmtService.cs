using System;
using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 能源管理服务
    /// </summary>
    public interface IEnergyMgmtService
    {
        #region Energy

        List<string> GetEnergyImageList();

        List<EnergyTmplDto> GetEnergyTmpl();

        void CreateEnergy(EnergyDto entity);

        void UpdateEnergy(EnergyDto entity);

        void DeleteEnergyById(int id);

        EnergyDto GetEnergyById(int id);

        QueryResult<EnergyDto> GetEnergyList(QueryCondition queryCondition);

        #endregion

        #region EnergyPriceProp

        void CreateEnergyPriceProp(EnergyPricePropDto entity);

        void UpdateEnergyPriceProp(EnergyPricePropDto entity);

        void DeleteEnergyPricePropById(int id);

        EnergyPricePropDto GetEnergyPricePropById(int id);

        QueryResult<EnergyPricePropDto> GetEnergyPricePropList(QueryCondition queryCondition);

        #endregion

        #region EnergyPrice

        void CreateEnergyPrice(EnergyPriceDto entity);

        void UpdateEnergyPrice(EnergyPriceDto entity);

        void DeleteEnergyPriceById(int id);

        EnergyPriceDto GetEnergyPriceById(int id);

        QueryResult<EnergyPriceDto> GetEnergyPriceList(QueryCondition queryCondition);

        #endregion

        #region EnergyStage

        QueryResult<EnergyStageDto> GetEnergyStageList(QueryCondition queryCondition);

        #endregion

        #region EnergyConsRecord

        void CreateEnergyConsRecords(IList<EnergyConsRecordDto> entities);

        QueryResult<EnergyConsRecordDto> GetEnergyConsRecords(QueryCondition queryCondition);

        void CreateEnergyPdConsRecords(List<EnergyPdConsRecordDto> entities);

        QueryResult<EnergyPdConsRecordDto> GetEnergyPdConsRecords(QueryCondition queryCondition);

        #endregion

        #region Meter

        void CreateMeter(MeterDto entity);

        void UpdateMeter(MeterDto entity);

        void EnableMeter(int id);

        void DisableMeter(int id);

        void DeleteMeterById(int id);

        MeterDto GetMeterById(int id);

        QueryResult<MeterDto> GetMeterList(QueryCondition queryCondition);

        #endregion

        #region 能源报表

        //EnergyConsumptionAnalysisDto AreaEnergyConsumption(int areaId, DateTime startTime, DateTime endTime);

        //List<DailyEnergyConsumptionDto> DailyAreaEnergyConsumption(int areaId, int energyId, DateTime startTime, DateTime endTime);

        //List<DailyEnergyConsumptionDto> DailyWorkCenterEnergyConsumption(int workCenterId, int energyId, DateTime startTime, DateTime endTime);

        //List<DailyEnergyConsumptionDto> DailyWorkUnitEnergyConsumption(int workUnitId, int energyId, DateTime startTime, DateTime endTime);

        //List<DailyEnergyConsumptionAnalysisDto> DailyWorkUnitEnergyConsumptionAnalysis(int workUnitId, DateTime startTime, DateTime endTime);

        //List<DailyEnergyConsumptionAnalysisDto> DailyAreaEnergyConsumption(int areaId, DateTime startTime, DateTime endTime);

        #endregion
    }
}
