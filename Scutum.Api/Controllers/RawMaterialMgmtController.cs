using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 原材料管理接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "RawMaterialMgmt")]
    public class RawMaterialMgmtController : ControllerBase
    {
        private readonly IRawMaterialMgmtService _Service;

        public RawMaterialMgmtController(IRawMaterialMgmtService service)
        {
            _Service = service;
        }

        #region 枚举

        /// <summary>
        /// 查询耗料方式列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<ConsumptionMode, int>>> GetConsumptionModeList()
        {
            return ExecResult.Success(_Service.GetConsumptionModeList());
        }

        [HttpPost]
        public ExecResult<List<EnumEntry<Core.MaterialReciveStatus, int>>> GetMaterialReciveStatusList()
        {
            return ExecResult.Success(_Service.GetMaterialReciveStatusList());
        }

        #endregion

        #region MaterialRequirement 物料需求

        [HttpPost]
        public ExecResult<int> CreateMaterialRequirement(MaterialRequirementDto entity)
        {
            var result = _Service.CreateMaterialRequirement(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateMaterialRequirement(MaterialRequirementDto entity)
        {
            _Service.UpdateMaterialRequirement(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteMaterialRequirementById(int id)
        {
            _Service.DeleteMaterialRequirementByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<MaterialRequirementDto> GetMaterialRequirementById(int id)
        {
            var result = _Service.GetMaterialRequirementByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<MaterialRequirementDto>> GetMaterialRequirementList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialRequirementList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 收料

        [HttpPost]
        public ExecResult<QueryResult<MfgOrderMaterialReciveDto>> GetMaterialReciveMfgOrderList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialReciveMfgOrderList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult ConfirmMaterialRecive(List<MaterialRequirementDto> entities, int userId)
        {
            _Service.ConfirmMaterialRecive(entities, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult<int> CreateMaterialRecive(MaterialReciveDto entity)
        {
            var result = _Service.CreateMaterialRecive(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateMaterialRecive(MaterialReciveDto entity)
        {
            _Service.UpdateMaterialRecive(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteMaterialReciveById(int id)
        {
            _Service.DeleteMaterialReciveByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<MaterialReciveDto> GetMaterialReciveById(int id)
        {
            var result = _Service.GetMaterialReciveByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<MaterialReciveDto>> GetMaterialReciveList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialReciveList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 耗料

        [HttpPost]
        public ExecResult<int> CreateMaterialConsumption(MaterialConsumptionDto entity)
        {
            var result = _Service.CreateMaterialConsumption(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateMaterialConsumption(MaterialConsumptionDto entity)
        {
            _Service.UpdateMaterialConsumption(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteMaterialConsumptionById(int id)
        {
            _Service.DeleteMaterialConsumptionByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<MaterialConsumptionDto> GetMaterialConsumptionById(int id)
        {
            var result = _Service.GetMaterialConsumptionByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<MaterialConsumptionDto>> GetMaterialConsumptionList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialConsumptionList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 退料

        [HttpPost]
        public ExecResult<int> CreateMaterialReturn(MaterialReturnDto entity)
        {
            var result = _Service.CreateMaterialReturn(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateMaterialReturn(MaterialReturnDto entity)
        {
            _Service.UpdateMaterialReturn(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteMaterialReturnById(int id)
        {
            _Service.DeleteMaterialReturnByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<MaterialReturnDto> GetMaterialReturnById(int id)
        {
            var result = _Service.GetMaterialReturnByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<MaterialReturnDto>> GetMaterialReturnList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialReturnList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteCurrentStock 现场当前库存

        [HttpPost]
        public ExecResult<int> CreateOnsiteCurrentStock(OnsiteCurrentStockDto entity)
        {
            var result = _Service.CreateOnsiteCurrentStock(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateOnsiteCurrentStock(OnsiteCurrentStockDto entity)
        {
            _Service.UpdateOnsiteCurrentStock(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteOnsiteCurrentStockById(int id)
        {
            _Service.DeleteOnsiteCurrentStockByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<OnsiteCurrentStockDto> GetOnsiteCurrentStockById(int id)
        {
            var result = _Service.GetOnsiteCurrentStockByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<OnsiteCurrentStockDto>> GetOnsiteCurrentStockList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteCurrentStockList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteStockRecord 现场库存记录

        [HttpPost]
        public ExecResult<int> CreateOnsiteStockRecord(OnsiteStockRecordDto entity)
        {
            var result = _Service.CreateOnsiteStockRecord(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateOnsiteStockRecord(OnsiteStockRecordDto entity)
        {
            _Service.UpdateOnsiteStockRecord(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteOnsiteStockRecordById(int id)
        {
            _Service.DeleteOnsiteStockRecordByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<OnsiteStockRecordDto> GetOnsiteStockRecordById(int id)
        {
            var result = _Service.GetOnsiteStockRecordByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<OnsiteStockRecordDto>> GetOnsiteStockRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteStockRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteStorageMateriaDef 现场存储物料定义

        [HttpPost]
        public ExecResult<int> CreateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity)
        {
            var result = _Service.CreateOnsiteStorageMateriaDef(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity)
        {
            _Service.UpdateOnsiteStorageMateriaDef(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteOnsiteStorageMateriaDefById(int id)
        {
            _Service.DeleteOnsiteStorageMateriaDefByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<OnsiteStorageMateriaDefDto> GetOnsiteStorageMateriaDefById(int id)
        {
            var result = _Service.GetOnsiteStorageMateriaDefByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<OnsiteStorageMateriaDefDto>> GetOnsiteStorageMateriaDefList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteStorageMateriaDefList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteStorageZone 现场存储区域

        [HttpPost]
        public ExecResult<int> CreateOnsiteStorageZone(OnsiteStorageZoneDto entity)
        {
            var result = _Service.CreateOnsiteStorageZone(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateOnsiteStorageZone(OnsiteStorageZoneDto entity)
        {
            _Service.UpdateOnsiteStorageZone(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteOnsiteStorageZoneById(int id)
        {
            _Service.DeleteOnsiteStorageZoneByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<OnsiteStorageZoneDto> GetOnsiteStorageZoneById(int id)
        {
            var result = _Service.GetOnsiteStorageZoneByID(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<QueryResult<OnsiteStorageZoneDto>> GetOnsiteStorageZoneList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteStorageZoneList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
