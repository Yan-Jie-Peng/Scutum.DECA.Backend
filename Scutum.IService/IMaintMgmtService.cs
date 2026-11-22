using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 设备维护管理：分类、点检、保养、维修
    /// </summary>
    public interface IMaintMgmtService
    {
        #region 枚举

        List<EnumEntry<EqStatus, int>> GetEqStatusList();

        List<EnumEntry<EqSpecStatus, int>> GetEqSpecStatusList();

        List<EnumEntry<EqInspOrderStatus, int>> GetEqInspOrderStatusList();

        List<EnumEntry<EqMaintOrderStatus, int>> GetEqMaintOrderStatusList();

        List<EnumEntry<EqRepairReqStatus, int>> GetEqRepairReqStatusList();

        List<EnumEntry<EqRepairOrderStatus, int>> GetEqRepairOrderStatusList();

        List<EnumEntry<EqMaintCycleType, int>> GetEqMaintCycleTypeList();

        //List<EnumEntry<InspItemType, int>> GetInspItemTypeList();

        List<EnumEntry<InspValueType, int>> GetInspValueTypeList();

        List<EnumEntry<DefectSeverity, int>> GetDefectSeverityList();

        #endregion

        #region EqClass

        void CreateEqClass(EqClassDto entity);

        void UpdateEqClass(EqClassDto entity);

        void DeleteEqClassByID(int id);

        EqClassDto GetEqClassByID(int id);

        QueryResult<EqClassDto> GetEqClassList(QueryCondition queryCondition);

        #endregion

        #region EqFailure

        void CreateEqFailure(EqFailureDto entity);

        void UpdateEqFailure(EqFailureDto entity);

        void DeleteEqFailureById(int id);

        EqFailureDto GetEqFailureById(int id);

        QueryResult<EqFailureDto> GetEqFailureList(QueryCondition queryCondition);

        #endregion

        #region EqInspSpec

        int CreateEqInspSpec(EqInspSpecDto entity);

        void UpdateEqInspSpec(EqInspSpecDto entity);

        void DeleteEqInspSpecById(int id);

        EqInspSpecDto GetEqInspSpecById(int id);

        QueryResult<EqInspSpecDto> GetEqInspSpecList(QueryCondition queryCondition);

        void ReviewEqInspSpec(int id, int userId);

        void UnReviewEqInspSpec(int id, int userId);

        void ReleaseEqInspSpec(int id, int userId);

        void UnReleaseEqInspSpec(int id, int userId);

        void ObsoleteEqInspSpec(int id, int userId);

        #endregion

        #region EqMaintSpec

        int CreateEqMaintSpec(EqMaintSpecDto entity);

        void UpdateEqMaintSpec(EqMaintSpecDto entity);

        void DeleteEqMaintSpecById(int id);

        EqMaintSpecDto GetEqMaintSpecById(int id);

        QueryResult<EqMaintSpecDto> GetEqMaintSpecList(QueryCondition queryCondition);

        void ReviewEqMaintSpec(int id, int userId);

        void UnReviewEqMaintSpec(int id, int userId);

        void ReleaseEqMaintSpec(int id, int userId);

        void UnReleaseEqMaintSpec(int id, int userId);

        void ObsoleteEqMaintSpec(int id, int userId);

        #endregion

        #region EqInspOrder

        int CreateEqInspOrder(EqInspOrderDto entity);

        void UpdateEqInspOrder(EqInspOrderDto entity);

        void SubmitEqInspOrder(EqInspOrderDto entity);

        void UnSubmitEqInspOrder(int id, int userId);

        void ReviewEqInspOrder(int id, int userId);

        void UnReviewEqInspOrder(int id, int userId);

        void DeleteEqInspOrderById(int id);

        EqInspOrderDto GetEqInspOrderById(int id);

        QueryResult<EqInspOrderDto> GetEqInspOrderList(QueryCondition queryCondition);

        #endregion

        #region EqMaintOrder

        int CreateEqMaintOrder(EqMaintOrderDto entity);

        void UpdateEqMaintOrder(EqMaintOrderDto entity);

        void SubmitEqMaintOrder(EqMaintOrderDto entity);

        void UnSubmitEqMaintOrder(int id, int userId);

        void ReviewEqMaintOrder(int id, int userId);

        void UnReviewEqMaintOrder(int id, int userId);

        void DeleteEqMaintOrderById(int id);

        EqMaintOrderDto GetEqMaintOrderById(int id);

        QueryResult<EqMaintOrderDto> GetEqMaintOrderList(QueryCondition queryCondition);

        #endregion

        #region EqRepairReq

        int CreateEqRepairReq(EqRepairReqDto entity);

        void UpdateEqRepairReq(EqRepairReqDto entity);

        void DeleteEqRepairReqById(int id);

        EqRepairReqDto GetEqRepairReqById(int id);

        QueryResult<EqRepairReqDto> GetEqRepairReqList(QueryCondition queryCondition);

        void ApproveEqRepairReq(int id, int userId);

        void UnApproveEqRepairReq(int id, int userId);

        #endregion

        #region EqRepairOrder

        int CreateEqRepairOrder(int eqRepairReqId, EqRepairOrderDto entity);

        void UpdateEqRepairOrder(EqRepairOrderDto entity);

        void DeleteEqRepairOrderById(int id);

        EqRepairOrderDto GetEqRepairOrderById(int id);

        QueryResult<EqRepairOrderDto> GetEqRepairOrderList(QueryCondition queryCondition);

        void ApproveEqRepairOrder(int id, int userId);

        void UnApproveEqRepairOrder(int id, int userId);

        void StartEqRepairOrder(int id, int userId, int assignTo = 0);

        void CompleteEqRepairOrder(int id, int userId, string rootCause);

        void ConfirmEqRepairOrder(int id, int userId, bool? repairResult);

        #endregion

        #region 周期任务

        /// <summary>
        /// 按已发布规程的当前分钟时间点，为已维护部门且该部门当日工作的启用设备生成创建待作业的点检单和保养单。
        /// </summary>
        int PushEqCycleOrders();

        #endregion
    }
}
