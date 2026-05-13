using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 工艺管理：程式、调机、配方、BOM、路线、WI
    /// </summary>
    public interface IProcessMgmtService
    {
        #region Bom

        List<Core.EnumEntry<Core.ToleranceCtlType, int>> GetToleranceCtlTypeList();

        List<Core.EnumEntry<Core.ProductType, int>> GetProductTypeList();

        int CreateBom(BomDto entity);

        void UpdateBom(BomDto entity);

        void CheckBom(int id, int userid);

        void UnCheckBom(int id, int userid);

        void DeleteBomById(int id);

        BomDto GetBomById(int id);

        QueryResult<BomDto> GetBomList(QueryCondition queryCondition);

        #endregion

        #region Procedure

        List<Core.EnumEntry<Core.ProcedureModelType, int>> GetProcedureModelTypeList();

        List<Core.EnumEntry<Core.InOutType, int>> GetInOutTypeList();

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

        #region RecipeProcedure

        List<Core.EnumEntry<Core.RecipeModelType, int>> GetRecipeModelTypeList();

        int CreateRecipeProcedure(RecipeProcedureDto entity);

        void UpdateRecipeProcedure(RecipeProcedureDto entity);

        void DeleteRecipeProcedureByID(int id);

        RecipeProcedureDto GetRecipeProcedureByID(int id);

        QueryResult<RecipeProcedureDto> GetRecipeProcedureList(QueryCondition queryCondition);

        #endregion

        #region RecipeUnitProcedure

        int CreateRecipeUnitProcedure(RecipeUnitProcedureDto entity);

        void UpdateRecipeUnitProcedure(RecipeUnitProcedureDto entity);

        void DeleteRecipeUnitProcedureByID(int id);

        RecipeUnitProcedureDto GetRecipeUnitProcedureByID(int id);

        QueryResult<RecipeUnitProcedureDto> GetRecipeUnitProcedureList(QueryCondition queryCondition);

        #endregion

        #region RecipeParamItem

        int CreateRecipeParamItem(RecipeParamItemDto entity);

        void UpdateRecipeParamItem(RecipeParamItemDto entity);

        void DeleteRecipeParamItemByID(int id);

        RecipeParamItemDto GetRecipeParamItemByID(int id);

        QueryResult<RecipeParamItemDto> GetRecipeParamItemList(QueryCondition queryCondition);

        #endregion

        #region Routing
        List<Core.EnumEntry<Core.RoutingType, int>> GetRoutingTypeList();
        List<Core.EnumEntry<Core.RoutingScope, int>> GetRoutingScopeList();
        List<Core.EnumEntry<Core.RoutingStatus, int>> GetRoutingStatusList();

        /// <summary>
        /// 创建工艺路线及其工序、工步等完整层级数据（逐层解析并处理）
        /// </summary>
        /// <param name="entity">包含工序、工步及各类分配的工艺路线DTO</param>
        /// <returns>新创建的工艺路线Id</returns>
        int CreateRouting(RoutingDto entity);

        /// <summary>
        /// 更新工艺路线及其工序、工步等完整层级数据（增量更新，非全删全插）
        /// </summary>
        /// <param name="entity">包含工序、工步及各类分配的工艺路线DTO</param>
        void UpdateRouting(RoutingDto entity);

        /// <summary>
        /// 删除工艺路线及其工序、工步等全部层级数据。仅当工艺路线为编制状态（RoutingStatus=100）时允许删除。
        /// </summary>
        /// <param name="routingId">工艺路线Id</param>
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
        List<Core.EnumEntry<Core.WiType, int>> GetWiTypeList();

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

        #region RoutingOutputAsgmt

        void CreateRoutingOutputAsgmt(RoutingOutputAsgmtDto entity);

        void UpdateRoutingOutputAsgmt(RoutingOutputAsgmtDto entity);

        void DeleteRoutingOutputAsgmtById(int id);

        RoutingOutputAsgmtDto GetRoutingOutputAsgmtById(int id);

        QueryResult<RoutingOutputAsgmtDto> GetRoutingOutputAsgmtList(QueryCondition queryCondition);

        void SaveRoutingOutputAsgmt(int operationId, List<RoutingOutputAsgmtDto> entities);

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

        #region RoutingInputAsgmt

        void CreateRoutingInputAsgmt(RoutingInputAsgmtDto entity);

        void UpdateRoutingInputAsgmt(RoutingInputAsgmtDto entity);

        void DeleteRoutingInputAsgmtById(int id);

        RoutingInputAsgmtDto GetRoutingInputAsgmtById(int id);

        QueryResult<RoutingInputAsgmtDto> GetRoutingInputAsgmtList(QueryCondition queryCondition);

        void SaveRoutingInputAsgmt(int stepId, List<RoutingInputAsgmtDto> entities);

        #endregion

        #region RoutingCheckpointAsgmt

        void CreateRoutingCheckpointAsgmt(RoutingCheckpointAsgmtDto entity);

        void UpdateRoutingCheckpointAsgmt(RoutingCheckpointAsgmtDto entity);

        void DeleteRoutingCheckpointAsgmtById(int id);

        RoutingCheckpointAsgmtDto GetRoutingCheckpointAsgmtById(int id);

        QueryResult<RoutingCheckpointAsgmtDto> GetRoutingCheckpointAsgmtList(QueryCondition queryCondition);

        void SaveRoutingCheckpointAsgmt(int stepId, List<RoutingCheckpointAsgmtDto> entities);

        #endregion

        #region RoutingToolingAsgmt

        void CreateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity);

        void UpdateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity);

        void DeleteRoutingToolingAsgmtById(int id);

        RoutingToolingAsgmtDto GetRoutingToolingAsgmtById(int id);

        QueryResult<RoutingToolingAsgmtDto> GetRoutingToolingAsgmtList(QueryCondition queryCondition);

        void SaveRoutingToolingAsgmt(int stepId, List<RoutingToolingAsgmtDto> entities);

        #endregion

        #region WorkInstruction

        void CreateWorkInstruction(WorkInstructionDto entity);

        void UpdateWorkInstruction(WorkInstructionDto entity);

        void DeleteWorkInstructionById(int id);

        WorkInstructionDto GetWorkInstructionById(int id);

        QueryResult<WorkInstructionDto> GetWorkInstructionList(QueryCondition queryCondition);

        void SaveWorkInstruction(int stepId, List<WorkInstructionDto> entities);

        #endregion

        #region TuningOrder

        //void CreateTuningOrder(TuningOrderDto entity);

        //void UpdateTuningOrder(TuningOrderDto entity);

        //void DeleteTuningOrderByID(int id);

        //TuningOrderDto GetTuningOrderByID(int id);

        //QueryResult<TuningOrderDto> GetTuningOrderList(QueryCondition queryCondition);

        #endregion
    }
}
