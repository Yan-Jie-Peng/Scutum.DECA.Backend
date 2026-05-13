using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 物料控制服务接口
    /// </summary>
    public interface IMaterialControlService
    {
        #region MaterialReq 物料需求

        int CreateMaterialReq(MaterialReqDto entity);

        void UpdateMaterialReq(MaterialReqDto entity);

        void DeleteMaterialReqByID(int id);

        MaterialReqDto GetMaterialReqByID(int id);

        QueryResult<MaterialReqDto> GetMaterialReqList(QueryCondition queryCondition);

        #endregion

        #region MaterialReqDetail 物料需求明细

        int CreateMaterialReqDetail(MaterialReqDetailDto entity);

        void UpdateMaterialReqDetail(MaterialReqDetailDto entity);

        void DeleteMaterialReqDetailByID(int id);

        MaterialReqDetailDto GetMaterialReqDetailByID(int id);

        QueryResult<MaterialReqDetailDto> GetMaterialReqDetailList(QueryCondition queryCondition);

        QueryResult<MaterialReqDetailDto> GetMaterialReqDetailListByMaterialReqId(int materialReqId);

        #endregion

        #region MaterialReqToOsr 物料需求与现场库存记录关联

        int CreateMaterialReqToOsr(MaterialReqToOsrDto entity);

        void UpdateMaterialReqToOsr(MaterialReqToOsrDto entity);

        void DeleteMaterialReqToOsrByID(int id);

        MaterialReqToOsrDto GetMaterialReqToOsrByID(int id);

        QueryResult<MaterialReqToOsrDto> GetMaterialReqToOsrList(QueryCondition queryCondition);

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
