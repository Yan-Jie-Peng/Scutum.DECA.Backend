using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 工艺管理：程式、BOM、路线、作业规程（Sop）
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

        void DeleteBomById(int id);

        BomDto GetBomById(int id);

        QueryResult<BomDto> GetBomList(QueryCondition queryCondition);

        #endregion

        #region Procedure

        List<EnumEntry<ProcedureModelType, int>> GetProcedureModelTypeList();

        List<EnumEntry<InOutType, int>> GetInOutTypeList();

        int CreateProcedure(ProcedureDto entity);

        void UpdateProcedure(ProcedureDto entity);

        void DeleteProcedureByID(int id);

        ProcedureDto GetProcedureByID(int id);

        QueryResult<ProcedureDto> GetProcedureList(QueryCondition queryCondition);

        #endregion

        #region UnitProcedure

        int CreateUnitProcedure(UnitProcedureDto entity);

        void UpdateUnitProcedure(UnitProcedureDto entity);

        void DeleteUnitProcedureByID(int id);

        UnitProcedureDto GetUnitProcedureByID(int id);

        QueryResult<UnitProcedureDto> GetUnitProcedureList(QueryCondition queryCondition);

        #endregion

        #region ProcedureTag

        int CreateProcedureTag(ProcedureTagDto entity);

        void UpdateProcedureTag(ProcedureTagDto entity);

        void DeleteProcedureTagByID(int id);

        ProcedureTagDto GetProcedureTagByID(int id);

        QueryResult<ProcedureTagDto> GetProcedureTagList(QueryCondition queryCondition);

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

        RoutingDto GetRoutingById(int id);

        QueryResult<RoutingDto> GetRoutingList(QueryCondition queryCondition);

        #endregion

        #region RoutingOperation

        int CreateRoutingOperation(RoutingOperationDto entity);

        void UpdateRoutingOperation(RoutingOperationDto entity);

        void DeleteRoutingOperationById(int id);

        RoutingOperationDto GetRoutingOperationById(int id);

        QueryResult<RoutingOperationDto> GetRoutingOperationList(QueryCondition queryCondition);

        void SaveRoutingOperation(int routingId, List<RoutingOperationDto> entities);

        #endregion

        #region OperationStep

        List<EnumEntry<WiType, int>> GetWiTypeList();

        int CreateOperationStep(OperationStepDto entity);

        void UpdateOperationStep(OperationStepDto entity);

        void DeleteOperationStepById(int id);

        OperationStepDto GetOperationStepById(int id);

        QueryResult<OperationStepDto> GetOperationStepList(QueryCondition queryCondition);

        void SaveOperationStep(int operationId, List<OperationStepDto> entities);

        #endregion

        #region RoutingCenterAsgmt

        void CreateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity);

        void UpdateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity);

        void DeleteRoutingCenterAsgmtById(int id);

        RoutingCenterAsgmtDto GetRoutingCenterAsgmtById(int id);

        QueryResult<RoutingCenterAsgmtDto> GetRoutingCenterAsgmtList(QueryCondition queryCondition);

        void SaveRoutingCenterAsgmt(int operationId, List<RoutingCenterAsgmtDto> entities);

        #endregion

        #region RoutingParamAsgmt

        void CreateRoutingParamAsgmt(RoutingParamAsgmtDto entity);

        void UpdateRoutingParamAsgmt(RoutingParamAsgmtDto entity);

        void DeleteRoutingParamAsgmtById(int id);

        RoutingParamAsgmtDto GetRoutingParamAsgmtById(int id);

        QueryResult<RoutingParamAsgmtDto> GetRoutingParamAsgmtList(QueryCondition queryCondition);

        void SaveRoutingParamAsgmt(int operationId, List<RoutingParamAsgmtDto> entities);

        #endregion

        #region RoutingUnitAsgmt

        void CreateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity);

        void UpdateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity);

        void DeleteRoutingUnitAsgmtById(int id);

        RoutingUnitAsgmtDto GetRoutingUnitAsgmtById(int id);

        QueryResult<RoutingUnitAsgmtDto> GetRoutingUnitAsgmtList(QueryCondition queryCondition);

        void SaveRoutingUnitAsgmt(int stepId, List<RoutingUnitAsgmtDto> entities);

        #endregion

        #region RoutingToolingAsgmt

        void CreateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity);

        void UpdateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity);

        void DeleteRoutingToolingAsgmtById(int id);

        RoutingToolingAsgmtDto GetRoutingToolingAsgmtById(int id);

        QueryResult<RoutingToolingAsgmtDto> GetRoutingToolingAsgmtList(QueryCondition queryCondition);

        void SaveRoutingToolingAsgmt(int stepId, List<RoutingToolingAsgmtDto> entities);

        #endregion

        #region Sop

        List<EnumEntry<SopStatus, int>> GetSopStatusList();

        int CreateSop(SopDto entity);

        void UpdateSop(SopDto entity);

        void CheckSop(int id, int userId);

        void UnCheckSop(int id, int userId);

        void DeleteSopById(int id);

        SopDto GetSopById(int id);

        QueryResult<SopDto> GetSopList(QueryCondition queryCondition);

        #endregion

        #region WorkInstruction

        void CreateWorkInstruction(WorkInstructionDto entity);

        void UpdateWorkInstruction(WorkInstructionDto entity);

        void DeleteWorkInstructionById(int id);

        WorkInstructionDto GetWorkInstructionById(int id);

        QueryResult<WorkInstructionDto> GetWorkInstructionList(QueryCondition queryCondition);

        void SaveWorkInstruction(int sopId, List<WorkInstructionDto> entities);

        #endregion
    }
}
