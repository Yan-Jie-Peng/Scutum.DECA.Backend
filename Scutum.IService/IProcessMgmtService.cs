using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 工艺管理：BOM、作业规程（Sop）、工艺路线（Routing）
    /// </summary>
    public interface IProcessMgmtService
    {
        #region Bom

        List<EnumEntry<ToleranceCtlType, int>> GetToleranceCtlTypeList();

        List<EnumEntry<ProductType, int>> GetProductTypeList();

        int CreateBom(BomDto entity);

        void UpdateBom(BomDto entity);

        void CheckBom(int id, int userid);

        void UnCheckBom(int id, int userid);

        void ReleaseBom(int id, int userId);

        void UnReleaseBom(int id, int userId);

        void ObsoleteBom(int id, int userId);

        void DeleteBomById(int id);

        BomDto GetBomById(int id);

        QueryResult<BomDto> GetBomList(QueryCondition queryCondition);

        #endregion

        #region Sop

        List<EnumEntry<SopStatus, int>> GetSopStatusList();

        int CreateSop(SopDto entity);

        void UpdateSop(SopDto entity);

        void CheckSop(int id, int userId);

        void UnCheckSop(int id, int userId);

        void ReleaseSop(int id, int userId);

        void UnReleaseSop(int id, int userId);

        void ObsoleteSop(int id, int userId);

        void DeleteSopById(int id);

        SopDto GetSopById(int id);

        QueryResult<SopDto> GetSopList(QueryCondition queryCondition);

        #endregion

        #region Routing

        List<EnumEntry<RoutingType, int>> GetRoutingTypeList();

        List<EnumEntry<RoutingScope, int>> GetRoutingScopeList();

        List<EnumEntry<RoutingStatus, int>> GetRoutingStatusList();

        int CreateRouting(RoutingDto entity);

        void UpdateRouting(RoutingDto entity);

        void DeleteRoutingById(int routingId);

        void CheckRouting(int id, int userid);

        void UnCheckRouting(int id, int userid);

        void ReleaseRouting(int id, int userId);

        void UnReleaseRouting(int id, int userId);

        void ObsoleteRouting(int id, int userId);

        RoutingDto GetRoutingById(int id);

        QueryResult<RoutingDto> GetRoutingList(QueryCondition queryCondition);

        int CreateRoutingOperation(RoutingOperationDto entity);

        void UpdateRoutingOperation(RoutingOperationDto entity);

        void DeleteRoutingOperationById(int id);

        RoutingOperationDto GetRoutingOperationById(int id);

        QueryResult<RoutingOperationDto> GetRoutingOperationList(QueryCondition queryCondition);

        void SaveRoutingOperation(int routingId, List<RoutingOperationDto> entities);

        List<EnumEntry<WiType, int>> GetWiTypeList();

        int CreateOperationStep(OperationStepDto entity);

        void UpdateOperationStep(OperationStepDto entity);

        void DeleteOperationStepById(int id);

        OperationStepDto GetOperationStepById(int id);

        QueryResult<OperationStepDto> GetOperationStepList(QueryCondition queryCondition);

        void SaveOperationStep(int operationId, List<OperationStepDto> entities);

        void CreateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity);

        void UpdateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity);

        void DeleteRoutingCenterAsgmtById(int id);

        RoutingCenterAsgmtDto GetRoutingCenterAsgmtById(int id);

        QueryResult<RoutingCenterAsgmtDto> GetRoutingCenterAsgmtList(QueryCondition queryCondition);

        void SaveRoutingCenterAsgmt(int operationId, List<RoutingCenterAsgmtDto> entities);

        void CreateRoutingParamAsgmt(RoutingParamAsgmtDto entity);

        void UpdateRoutingParamAsgmt(RoutingParamAsgmtDto entity);

        void DeleteRoutingParamAsgmtById(int id);

        RoutingParamAsgmtDto GetRoutingParamAsgmtById(int id);

        QueryResult<RoutingParamAsgmtDto> GetRoutingParamAsgmtList(QueryCondition queryCondition);

        void SaveRoutingParamAsgmt(int operationId, List<RoutingParamAsgmtDto> entities);

        void CreateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity);

        void UpdateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity);

        void DeleteRoutingUnitAsgmtById(int id);

        RoutingUnitAsgmtDto GetRoutingUnitAsgmtById(int id);

        QueryResult<RoutingUnitAsgmtDto> GetRoutingUnitAsgmtList(QueryCondition queryCondition);

        void SaveRoutingUnitAsgmt(int stepId, List<RoutingUnitAsgmtDto> entities);

        void CreateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity);

        void UpdateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity);

        void DeleteRoutingToolingAsgmtById(int id);

        RoutingToolingAsgmtDto GetRoutingToolingAsgmtById(int id);

        QueryResult<RoutingToolingAsgmtDto> GetRoutingToolingAsgmtList(QueryCondition queryCondition);

        void SaveRoutingToolingAsgmt(int stepId, List<RoutingToolingAsgmtDto> entities);

        RoutingImportBatchResultDto ImportRoutingRows(RoutingImportRequestDto request);

        List<RoutingImportRowDto> ExportNoRoutingProduct(int areaId);

        #endregion
    }
}
