using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 质检管理服务接口：SIP、InspOrder
    /// </summary>
    public interface IQualityMgmtService
    {
        #region 枚举

        List<EnumEntry<InspValueType, int>> GetInspValueTypeList();

        List<EnumEntry<DefectSeverity, int>> GetDefectSeverityList();

        List<EnumEntry<SipType, int>> GetSipTypeList();

        List<EnumEntry<InspType, int>> GetInspTypeList();

        List<EnumEntry<SamplingType, int>> GetSamplingTypeList();

        List<EnumEntry<InspLevel, int>> GetInspLevelList();

        List<EnumEntry<SipStatus, int>> GetSipStatusList();

        List<EnumEntry<InspOrderStatus, int>> GetInspOrderStatusList();

        List<EnumEntry<ControlPlanType, int>> GetControlPlanTypeList();

        List<EnumEntry<ControlPlanStatus, int>> GetControlPlanStatusList();

        List<EnumEntry<SamplingPlanStatus, int>> GetSamplingPlanStatusList();

        List<EnumEntry<ControlPlanStage, int>> GetControlPlanStageList();

        List<EnumEntry<CharacteristicType, int>> GetCharacteristicTypeList();

        List<EnumEntry<InspOrderResult, int>> GetInspOrderResultList();

        List<EnumEntry<InspItemResult, int>> GetInspItemResultList();

        List<DictionaryDto> GetDefectClass();

        #endregion

        #region 缺陷 Defect

        void CreateDefect(DefectDto entity);

        void CreateDefectList(List<DefectDto> entities);

        void UpdateDefect(DefectDto entity);

        void DeleteDefectById(int id);

        DefectDto GetDefectById(int id);

        QueryResult<DefectDto> GetDefectList(QueryCondition queryCondition);

        #endregion

        #region 项目类型

        void CreateInspItemType(InspItemTypeDto entity);

        void UpdateInspItemType(InspItemTypeDto entity);

        void DeleteInspItemTypeById(int id);

        InspItemTypeDto GetInspItemTypeById(int id);

        QueryResult<InspItemTypeDto> GetInspItemTypeList(QueryCondition queryCondition);

        #endregion

        #region 质检白名单

        void CreateInspWhiteSetting(InspWhiteSettingDto entity);

        void UpdateInspWhiteSetting(InspWhiteSettingDto entity);

        void DeleteInspWhiteSettingById(int id);

        InspWhiteSettingDto GetInspWhiteSettingById(int id);

        QueryResult<InspWhiteSettingDto> GetInspWhiteSettingList(QueryCondition queryCondition);

        #endregion

        #region 抽样方案 SamplingPlan

        int CreateSamplingPlan(SamplingPlanDto entity);

        void UpdateSamplingPlan(SamplingPlanDto entity);

        void DeleteSamplingPlanById(int id);

        void ReviewSamplingPlan(int id, int userId);

        void UnReviewSamplingPlan(int id, int userId);

        void ObsoleteSamplingPlan(int id, int userId);

        SamplingPlanDto GetSamplingPlanById(int id);

        QueryResult<SamplingPlanDto> GetSamplingPlanList(QueryCondition queryCondition);

        #endregion

        #region 质检规程 Sip

        int CreateSip(SipDto entity);

        void UpdateSip(SipDto entity);

        void UpdateSipDetail(SipDto entity);

        void DeleteSipById(int id);

        void ReviewSip(int id, int userId);

        void UnReviewSip(int id, int userId);

        void ReleaseSip(int id, int userId);

        void UnReleaseSip(int id, int userId);

        void ObsoleteSip(int id, int userId);

        SipDto GetSipById(int id);

        QueryResult<SipDto> GetSipList(QueryCondition queryCondition);

        void CopySip(int id, int userId, List<int> inventoryIds);

        /// <summary>
        /// 查询区域未关闭工单产品中待维护的 SIP（未创建 / 已创建未发布）
        /// </summary>
        List<PendingSipProductDto> GetPendingSipProductList(PendingSipProductQueryDto query);

        #endregion

        #region 控制计划 ControlPlan

        int CreateControlPlan(ControlPlanDto entity);

        void UpdateControlPlan(ControlPlanDto entity);

        void DeleteControlPlanById(int id);

        void ReviewControlPlan(int id, int userId);

        void UnReviewControlPlan(int id, int userId);

        void ReleaseControlPlan(int id, int userId);

        void UnReleaseControlPlan(int id, int userId);

        void ObsoleteControlPlan(int id, int userId);

        ControlPlanDto GetControlPlanById(int id);

        QueryResult<ControlPlanDto> GetControlPlanList(QueryCondition queryCondition);

        int CreateControlPlanDefect(ControlPlanDefectDto entity);

        void UpdateControlPlanDefect(ControlPlanDefectDto entity);

        void DeleteControlPlanDefectById(int id);

        ControlPlanDefectDto GetControlPlanDefectById(int id);

        QueryResult<ControlPlanDefectDto> GetControlPlanDefectList(QueryCondition queryCondition);

        #endregion

        #region 质检单 InspOrder

        int CreateInspOrder(InspOrderDto entity);
        int GenerateInspOrder(InspOrderDto entity);

        /// <summary>
        /// 按运行中工单与首件检审核时间槽位，推送待检巡检单；
        /// 同时清理已完工/已关闭工单上仍待检的巡检单。返回本次新生成数量。
        /// </summary>
        int PushPatrolInspOrders();

        void UpdateInspOrder(InspOrderDto entity);

        void DeleteInspOrderById(int id);

        //void SaveInspOrder(InspOrderDto entity);

        void ReviewInspOrder(int id, int userId);

        void UnReviewInspOrder(int id, int userId);

        void JudgeInspOrder(int id, int userId, int result);

        void JudgeUnQualified(int id, int userId, string memo);

        void UnJudgeInspOrder(int id, int userId);

        FirstArticleInspOrderDto GetFirstArticleInspOrderById(int id);

        List<FirstArticleInspOrderDto> GetFirstArticleInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult);

        PatrolInspOrderDto GetPatrolInspOrderById(int id);

        List<PatrolInspOrderDto> GetPatrolInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult);

        FinalInspOrderDto GetFinalInspOrderById(int id);

        List<FinalInspOrderDto> GetFinalInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult);

        InspOrderPageResultDto GetInspOrderPage(InspOrderPageQueryDto query);

        string GetErpAvailableQty(string mfgOrderNo);

        string GetErpAvailableQtyWithInTransit(string mfgOrderNo);

        QueryResult<InspOrderDefectDetailDto> GetInspOrderDefectDetails(QueryCondition queryCondition);

        void SaveInspOrderDefect(int inspOrderId, decimal UnQualifiedQty, List<InspOrderDefectDetailDto> defectDetails);

        void SetNonInspOrder(int workOrderId, int userId, string memo);

        void CancelNonInspOrder(int workOrderId);

        List<SpcSipInspItemOptionDto> GetSpcSipInspItems(int inventoryId, int inspType);

        SpcAnalysisReportDto GetSpcAnalysisReport(DateOnly startDate, DateOnly endDate, int? areaId, int inventoryId, int inspType, int sipInspItemId);
        #endregion
    }
}
