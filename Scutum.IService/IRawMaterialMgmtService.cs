using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 原材料管理服务接口
    /// </summary>
    public interface IRawMaterialMgmtService
    {
        #region 枚举

        List<EnumEntry<ConsumptionMode, int>> GetConsumptionModeList();
        List<EnumEntry<MaterialReciveStatus, int>> GetMaterialReciveStatusList();

        #endregion

        #region 物料需求

        int CreateMaterialRequirement(MaterialRequirementDto entity);

        void UpdateMaterialRequirement(MaterialRequirementDto entity);

        void DeleteMaterialRequirementByID(int id);

        MaterialRequirementDto GetMaterialRequirementByID(int id);

        QueryResult<MaterialRequirementDto> GetMaterialRequirementList(QueryCondition queryCondition);

        #endregion

        #region 收料
        void ConfirmMaterialRecive(List<MaterialRequirementDto> entities, int userId);
        int CreateMaterialRecive(MaterialReciveDto entity);

        void UpdateMaterialRecive(MaterialReciveDto entity);

        void DeleteMaterialReciveByID(int id);

        MaterialReciveDto GetMaterialReciveByID(int id);

        QueryResult<MaterialReciveDto> GetMaterialReciveList(QueryCondition queryCondition);
        QueryResult<MfgOrderMaterialReciveDto> GetMaterialReciveMfgOrderList(QueryCondition queryCondition);

        #endregion

        #region 耗料

        int CreateMaterialConsumption(MaterialConsumptionDto entity);

        void UpdateMaterialConsumption(MaterialConsumptionDto entity);

        void DeleteMaterialConsumptionByID(int id);

        MaterialConsumptionDto GetMaterialConsumptionByID(int id);

        QueryResult<MaterialConsumptionDto> GetMaterialConsumptionList(QueryCondition queryCondition);

        #endregion

        #region 退料

        int CreateMaterialReturn(MaterialReturnDto entity);

        void UpdateMaterialReturn(MaterialReturnDto entity);

        void DeleteMaterialReturnByID(int id);

        MaterialReturnDto GetMaterialReturnByID(int id);

        QueryResult<MaterialReturnDto> GetMaterialReturnList(QueryCondition queryCondition);

        #endregion

        #region OnsiteCurrentStock 现场当前库存

        int CreateOnsiteCurrentStock(OnsiteCurrentStockDto entity);

        void UpdateOnsiteCurrentStock(OnsiteCurrentStockDto entity);

        void DeleteOnsiteCurrentStockByID(int id);

        OnsiteCurrentStockDto GetOnsiteCurrentStockByID(int id);

        QueryResult<OnsiteCurrentStockDto> GetOnsiteCurrentStockList(QueryCondition queryCondition);

        #endregion

        #region OnsiteStockRecord 现场库存记录

        int CreateOnsiteStockRecord(OnsiteStockRecordDto entity);

        void UpdateOnsiteStockRecord(OnsiteStockRecordDto entity);

        void DeleteOnsiteStockRecordByID(int id);

        OnsiteStockRecordDto GetOnsiteStockRecordByID(int id);

        QueryResult<OnsiteStockRecordDto> GetOnsiteStockRecordList(QueryCondition queryCondition);

        #endregion

        #region OnsiteStorageMateriaDef 现场存储物料定义

        int CreateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity);

        void UpdateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity);

        void DeleteOnsiteStorageMateriaDefByID(int id);

        OnsiteStorageMateriaDefDto GetOnsiteStorageMateriaDefByID(int id);

        QueryResult<OnsiteStorageMateriaDefDto> GetOnsiteStorageMateriaDefList(QueryCondition queryCondition);

        #endregion

        #region OnsiteStorageZone 现场存储区域

        int CreateOnsiteStorageZone(OnsiteStorageZoneDto entity);

        void UpdateOnsiteStorageZone(OnsiteStorageZoneDto entity);

        void DeleteOnsiteStorageZoneByID(int id);

        OnsiteStorageZoneDto GetOnsiteStorageZoneByID(int id);

        QueryResult<OnsiteStorageZoneDto> GetOnsiteStorageZoneList(QueryCondition queryCondition);

        #endregion

    }
}
