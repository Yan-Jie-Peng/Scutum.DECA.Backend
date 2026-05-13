using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// Energy接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EnergyMgmt")]
    public class EnergyMgmtController : ControllerBase
    {
        private IEnergyMgmtService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public EnergyMgmtController(IEnergyMgmtService service)
        {
            _Service = service;
        }

        #region Energy

        [HttpPost]
        public ExecResult GetImageList()
        {
            var result = _Service.GetEnergyImageList();
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult GetEnergyTmpl()
        {
            var result = _Service.GetEnergyTmpl();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建Energy
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEnergy(EnergyDto entity)
        {
            _Service.CreateEnergy(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑Energy
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateEnergy(EnergyDto entity)
        {
            _Service.UpdateEnergy(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Energy
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteEnergyById(int id)
        {
            _Service.DeleteEnergyById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Energy
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetEnergyById(int id)
        {
            var result = _Service.GetEnergyById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Energy列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEnergyList(QueryCondition queryCondition)
        {
            var result = _Service.GetEnergyList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region EnergyPriceProp

        /// <summary>
        /// 创建EnergyPriceProp
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEnergyPriceProp(EnergyPricePropDto entity)
        {
            _Service.CreateEnergyPriceProp(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑EnergyPriceProp
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateEnergyPriceProp(EnergyPricePropDto entity)
        {
            _Service.UpdateEnergyPriceProp(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除EnergyPriceProp
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteEnergyPricePropById(int id)
        {
            _Service.DeleteEnergyPricePropById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询EnergyPriceProp
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetEnergyPricePropById(int id)
        {
            var result = _Service.GetEnergyPricePropById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询EnergyPriceProp列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEnergyPricePropList(QueryCondition queryCondition)
        {
            var result = _Service.GetEnergyPricePropList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region EnergyPrice

        /// <summary>
        /// 创建EnergyPrice
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEnergyPrice(EnergyPriceDto entity)
        {
            _Service.CreateEnergyPrice(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑EnergyPrice
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateEnergyPrice(EnergyPriceDto entity)
        {
            _Service.UpdateEnergyPrice(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除EnergyPrice
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteEnergyPriceById(int id)
        {
            _Service.DeleteEnergyPriceById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询EnergyPrice
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetEnergyPriceById(int id)
        {
            var result = _Service.GetEnergyPriceById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询EnergyPrice列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEnergyPriceList(QueryCondition queryCondition)
        {
            var result = _Service.GetEnergyPriceList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region EnergyStage

        /// <summary>
        /// 查询EnergyStage列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEnergyStageList(QueryCondition queryCondition)
        {
            var result = _Service.GetEnergyStageList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region EnergyConsRecord

        /// <summary>
        /// ���������༶��Դ��������
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEnergyConsRecords(List<Data.Dtos.EnergyConsRecordDto> entities)
        {
            _Service.CreateEnergyConsRecords(entities);
            return ExecResult.Success();

        }

        /// <summary>
        /// ������ѯ�༶��Դ��������
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEnergyConsRecords(QueryCondition queryCondition)
        {
            var result = _Service.GetEnergyConsRecords(queryCondition);
            return ExecResult.Success(result);

        }

        /// <summary>
        /// ����������Ʒ��Դ��������
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateEnergyPdConsRecords(List<Data.Dtos.EnergyPdConsRecordDto> entities)
        {
            _Service.CreateEnergyPdConsRecords(entities);
            return ExecResult.Success();

        }

        /// <summary>
        /// ������ѯ��Ʒ��Դ��������
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetEnergyPdConsRecords(QueryCondition queryCondition)
        {
            var result = _Service.GetEnergyPdConsRecords(queryCondition);
            return ExecResult.Success(result);

        }

        #endregion

        #region Meter

        /// <summary>
        /// 创建仪表
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateMeter(MeterDto entity)
        {
            _Service.CreateMeter(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑仪表
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateMeter(MeterDto entity)
        {
            _Service.UpdateMeter(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除仪表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteMeterById(int id)
        {
            _Service.DeleteMeterById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult EnableMeter(int id)
        {
            _Service.EnableMeter(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DisableMeter(int id)
        {
            _Service.DisableMeter(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询仪表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetMeterById(int id)
        {
            var result = _Service.GetMeterById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询仪表列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetMeterList(QueryCondition queryCondition)
        {
            var result = _Service.GetMeterList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 能源报表

        [HttpPost]
        [AllowAnonymous]
        public ExecResult EnergyConsumptionDailyAggregated()
        {
            //_Service.EnergyConsumptionDailyAggregated();
            return ExecResult.Success();
        }

        //[HttpPost]
        //public ExecResult AreaEnergyConsumption(int areaId, DateTime startTime, DateTime endTime)
        //{
        //    var result = _Service.AreaEnergyConsumption(areaId, startTime, endTime);
        //    return ExecResult.Success(result);

        //}

        //[HttpPost]
        //public ExecResult DailyAreaEnergyConsumption(int areaId, int energyId, DateTime startTime, DateTime endTime)
        //{
        //    var result = _Service.DailyAreaEnergyConsumption(areaId, energyId, startTime, endTime);
        //    return ExecResult.Success(result);

        //}

        //[HttpPost]
        //public ExecResult DailyWorkCenterEnergyConsumption(int workCenterId, int energyId, DateTime startTime, DateTime endTime)
        //{
        //    var result = _Service.DailyWorkCenterEnergyConsumption(workCenterId, energyId, startTime, endTime);
        //    return ExecResult.Success(result);

        //}

        //[HttpPost]
        //public ExecResult DailyWorkUnitEnergyConsumption(int workUnitId, int energyId, DateTime startTime, DateTime endTime)
        //{
        //    var result = _Service.DailyWorkUnitEnergyConsumption(workUnitId, energyId, startTime, endTime);
        //    return ExecResult.Success(result);

        //}

        //[HttpPost]
        //public ExecResult DailyWorkUnitEnergyConsumptionAnalysis(int workUnitId, DateTime startTime, DateTime endTime)
        //{
        //    var result = _Service.DailyWorkUnitEnergyConsumptionAnalysis(workUnitId, startTime, endTime);
        //    return ExecResult.Success(result);

        //}

        #endregion
    }
}
