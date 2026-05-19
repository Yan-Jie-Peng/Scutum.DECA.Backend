using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IToolingMgmtService
    {
        #region ToolingType

        void CreateToolingType(ToolingTypeDto entity);

        void UpdateToolingType(ToolingTypeDto entity);

        void DeleteToolingTypeByID(int id);

        ToolingTypeDto GetToolingTypeByID(int id);

        QueryResult<ToolingTypeDto> GetToolingTypeList(QueryCondition queryCondition);

        #endregion

        #region Tooling

        void CreateToolingList(List<ToolingDto> entities);

        void CreateTooling(ToolingDto entity);

        void UpdateTooling(ToolingDto entity);

        void DeleteToolingByID(int id);

        ToolingDto GetToolingByID(int id);

        ToolingDto GetToolingByCode(string code);

        QueryResult<ToolingDto> GetToolingList(QueryCondition queryCondition);

        #endregion

        #region ToolingStorageZone

        void CreateToolingStorageZone(ToolingStorageZoneDto entity);

        void UpdateToolingStorageZone(ToolingStorageZoneDto entity);

        void DeleteToolingStorageZoneByID(int id);

        ToolingStorageZoneDto GetToolingStorageZoneByID(int id);

        QueryResult<ToolingStorageZoneDto> GetToolingStorageZoneList(QueryCondition queryCondition);

        #endregion

        #region ToolingStockRecord

        void CreateToolingStockRecord(ToolingStockRecordDto entity);

        void UpdateToolingStockRecord(ToolingStockRecordDto entity);

        void DeleteToolingStockRecordByID(int id);

        ToolingStockRecordDto GetToolingStockRecordByID(int id);

        QueryResult<ToolingStockRecordDto> GetToolingStockRecordList(QueryCondition queryCondition);

        QueryResult<ToolingCurrentStockDto> GetToolingCurrentStock(QueryCondition queryCondition);

        #endregion
    }
}
