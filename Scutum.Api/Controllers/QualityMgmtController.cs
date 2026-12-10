using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Erp;
using Scutum.Erp.Models;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 质检管理：不良原因、检测项目、质检规程、质检单
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "QualityMgmt")]
    public class QualityMgmtController : ControllerBase
    {
        private readonly IQualityMgmtService _Service;
        private readonly IDigiwinGatewayClient _Erp;

        public QualityMgmtController(IQualityMgmtService service, IDigiwinGatewayClient erp)
        {
            _Service = service;
            _Erp = erp;
        }

        #region 枚举

        /// <summary>检测值类型（计数型/计量型）</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<InspValueType, int>>> GetInspValueTypeList() => ExecResult.Success(_Service.GetInspValueTypeList());

        /// <summary>缺陷严重度</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<DefectSeverity, int>>> GetDefectSeverityList() => ExecResult.Success(_Service.GetDefectSeverityList());

        /// <summary>质检规程类型（来料检/过程检/终检/出货检）</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<SipType, int>>> GetSipTypeList() => ExecResult.Success(_Service.GetSipTypeList());

        /// <summary>检验类型（首件检/巡检/全检/抽样检等）</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<InspType, int>>> GetInspTypeList() => ExecResult.Success(_Service.GetInspTypeList());

        /// <summary>抽样类型</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<SamplingType, int>>> GetSamplingTypeList() => ExecResult.Success(_Service.GetSamplingTypeList());

        /// <summary>检验等级</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<InspLevel, int>>> GetInspLevelList() => ExecResult.Success(_Service.GetInspLevelList());

        /// <summary>质检规程状态</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<SipStatus, int>>> GetSipStatusList() => ExecResult.Success(_Service.GetSipStatusList());

        /// <summary>质检单状态</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<InspOrderStatus, int>>> GetInspOrderStatusList() => ExecResult.Success(_Service.GetInspOrderStatusList());

        /// <summary>控制计划类型</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<ControlPlanType, int>>> GetControlPlanTypeList() => ExecResult.Success(_Service.GetControlPlanTypeList());

        /// <summary>控制计划状态</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<ControlPlanStatus, int>>> GetControlPlanStatusList() => ExecResult.Success(_Service.GetControlPlanStatusList());

        /// <summary>抽样方案状态</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<SamplingPlanStatus, int>>> GetSamplingPlanStatusList() => ExecResult.Success(_Service.GetSamplingPlanStatusList());

        /// <summary>控制计划阶段</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<ControlPlanStage, int>>> GetControlPlanStageList() => ExecResult.Success(_Service.GetControlPlanStageList());

        /// <summary>控制计划特性类型</summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<CharacteristicType, int>>> GetCharacteristicTypeList() => ExecResult.Success(_Service.GetCharacteristicTypeList());

        [HttpPost]
        public ExecResult<List<EnumEntry<InspOrderResult, int>>> GetInspOrderResultList() => ExecResult.Success(_Service.GetInspOrderResultList());

        [HttpPost]
        public ExecResult<List<EnumEntry<InspItemResult, int>>> GetInspItemResultList() => ExecResult.Success(_Service.GetInspItemResultList());

        /// <summary>
        /// 获取缺陷分类
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<List<DictionaryDto>> GetDefectClass()
        {
            var result = _Service.GetDefectClass();
            return ExecResult.Success(result);
        }

        #endregion

        #region 缺陷 Defect

        [HttpPost]
        public ExecResult CreateDefect(DefectDto entity)
        {
            _Service.CreateDefect(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CreateDefectList(List<DefectDto> entities)
        {
            _Service.CreateDefectList(entities);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateDefect(DefectDto entity)
        {
            _Service.UpdateDefect(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteDefectById(int id)
        {
            _Service.DeleteDefectById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<DefectDto> GetDefectById(int id) => ExecResult.Success(_Service.GetDefectById(id));

        [HttpPost]
        public ExecResult<QueryResult<DefectDto>> GetDefectList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetDefectList(queryCondition));

        #endregion

        #region 项目类型

        [HttpPost]
        public ExecResult CreateInspItemType(InspItemTypeDto entity)
        {
            _Service.CreateInspItemType(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateInspItemType(InspItemTypeDto entity)
        {
            _Service.UpdateInspItemType(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteInspItemTypeById(int id)
        {
            _Service.DeleteInspItemTypeById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<InspItemTypeDto> GetInspItemTypeById(int id) => ExecResult.Success(_Service.GetInspItemTypeById(id));

        [HttpPost]
        public ExecResult<QueryResult<InspItemTypeDto>> GetInspItemTypeList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetInspItemTypeList(queryCondition));

        #endregion

        #region 抽样方案 SamplingPlan

        [HttpPost]
        public ExecResult<int> CreateSamplingPlan(SamplingPlanDto entity) =>
            ExecResult.Success(_Service.CreateSamplingPlan(entity));

        [HttpPost]
        public ExecResult UpdateSamplingPlan(SamplingPlanDto entity)
        {
            _Service.UpdateSamplingPlan(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteSamplingPlanById(int id)
        {
            _Service.DeleteSamplingPlanById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<SamplingPlanDto> GetSamplingPlanById(int id) => ExecResult.Success(_Service.GetSamplingPlanById(id));

        [HttpPost]
        public ExecResult<QueryResult<SamplingPlanDto>> GetSamplingPlanList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetSamplingPlanList(queryCondition));

        [HttpGet]
        public ExecResult ReviewSamplingPlan(int id, int userId)
        {
            _Service.ReviewSamplingPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReviewSamplingPlan(int id, int userId)
        {
            _Service.UnReviewSamplingPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ObsoleteSamplingPlan(int id, int userId)
        {
            _Service.ObsoleteSamplingPlan(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region 质检规程 Sip

        [HttpPost]
        public ExecResult<int> CreateSip(SipDto entity) => ExecResult.Success(_Service.CreateSip(entity));

        [HttpPost]
        public ExecResult UpdateSip(SipDto entity)
        {
            _Service.UpdateSip(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateSipDetail(SipDto entity)
        {
            _Service.UpdateSipDetail(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteSipById(int id)
        {
            _Service.DeleteSipById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<SipDto> GetSipById(int id) => ExecResult.Success(_Service.GetSipById(id));

        [HttpPost]
        public ExecResult<QueryResult<SipDto>> GetSipList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetSipList(queryCondition));

        [HttpGet]
        public ExecResult ReviewSip(int id, int userId)
        {
            _Service.ReviewSip(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReviewSip(int id, int userId)
        {
            _Service.UnReviewSip(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ReleaseSip(int id, int userId)
        {
            _Service.ReleaseSip(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReleaseSip(int id, int userId)
        {
            _Service.UnReleaseSip(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ObsoleteSip(int id, int userId)
        {
            _Service.ObsoleteSip(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CopySip(int id, int userId, List<int> inventoryIds)
        {
            _Service.CopySip(id, userId, inventoryIds);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询区域未关闭工单产品中待维护的 SIP（未创建 / 已创建未发布）
        /// </summary>
        [HttpPost]
        public ExecResult<List<PendingSipProductDto>> GetPendingSipProductList(PendingSipProductQueryDto query) =>
            ExecResult.Success(_Service.GetPendingSipProductList(query));

        #endregion

        #region 控制计划 ControlPlan

        [HttpPost]
        public ExecResult<int> CreateControlPlan(ControlPlanDto entity) =>
            ExecResult.Success(_Service.CreateControlPlan(entity));

        [HttpPost]
        public ExecResult UpdateControlPlan(ControlPlanDto entity)
        {
            _Service.UpdateControlPlan(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteControlPlanById(int id)
        {
            _Service.DeleteControlPlanById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<ControlPlanDto> GetControlPlanById(int id) => ExecResult.Success(_Service.GetControlPlanById(id));

        [HttpPost]
        public ExecResult<QueryResult<ControlPlanDto>> GetControlPlanList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetControlPlanList(queryCondition));

        [HttpGet]
        public ExecResult ReviewControlPlan(int id, int userId)
        {
            _Service.ReviewControlPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReviewControlPlan(int id, int userId)
        {
            _Service.UnReviewControlPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ReleaseControlPlan(int id, int userId)
        {
            _Service.ReleaseControlPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReleaseControlPlan(int id, int userId)
        {
            _Service.UnReleaseControlPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ObsoleteControlPlan(int id, int userId)
        {
            _Service.ObsoleteControlPlan(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult<int> CreateControlPlanDefect(ControlPlanDefectDto entity) =>
            ExecResult.Success(_Service.CreateControlPlanDefect(entity));

        [HttpPost]
        public ExecResult UpdateControlPlanDefect(ControlPlanDefectDto entity)
        {
            _Service.UpdateControlPlanDefect(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteControlPlanDefectById(int id)
        {
            _Service.DeleteControlPlanDefectById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<ControlPlanDefectDto> GetControlPlanDefectById(int id) =>
            ExecResult.Success(_Service.GetControlPlanDefectById(id));

        [HttpPost]
        public ExecResult<QueryResult<ControlPlanDefectDto>> GetControlPlanDefectList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetControlPlanDefectList(queryCondition));

        #endregion

        #region 质检白名单设置

        [HttpPost]
        public ExecResult CreateInspWhiteSetting(InspWhiteSettingDto entity)
        {
            _Service.CreateInspWhiteSetting(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateInspWhiteSetting(InspWhiteSettingDto entity)
        {
            _Service.UpdateInspWhiteSetting(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteInspWhiteSettingById(int id)
        {
            _Service.DeleteInspWhiteSettingById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<InspWhiteSettingDto> GetInspWhiteSettingById(int id) => ExecResult.Success(_Service.GetInspWhiteSettingById(id));

        [HttpPost]
        public ExecResult<QueryResult<InspWhiteSettingDto>> GetInspWhiteSettingList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetInspWhiteSettingList(queryCondition));

        #endregion

        #region 质检单 InspOrder

        [HttpPost]
        public ExecResult<int> CreateInspOrder(InspOrderDto entity) => ExecResult.Success(_Service.CreateInspOrder(entity));

        [HttpPost]
        public ExecResult<int> GenerateInspOrder(InspOrderDto entity) => ExecResult.Success(_Service.GenerateInspOrder(entity));

        [HttpPost]
        public ExecResult UpdateInspOrder(InspOrderDto entity)
        {
            _Service.UpdateInspOrder(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteInspOrderById(int id)
        {
            _Service.DeleteInspOrderById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<FirstArticleInspOrderDto> GetFirstArticleInspOrderById(int id) => ExecResult.Success(_Service.GetFirstArticleInspOrderById(id));

        [HttpPost]
        public ExecResult<List<FirstArticleInspOrderDto>> GetFirstArticleInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult) =>
            ExecResult.Success(_Service.GetFirstArticleInspOrderList(areaId, startDate, endDate, inspOrderNo, mfgOrderNo, orderStatus, inventoryId, inventoryCode, batchNo, inspResult));

        [HttpGet]
        public ExecResult<PatrolInspOrderDto> GetPatrolInspOrderById(int id) => ExecResult.Success(_Service.GetPatrolInspOrderById(id));

        [HttpPost]
        public ExecResult<List<PatrolInspOrderDto>> GetPatrolInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult) =>
            ExecResult.Success(_Service.GetPatrolInspOrderList(areaId, startDate, endDate, inspOrderNo, mfgOrderNo, orderStatus, inventoryId, inventoryCode, batchNo, inspResult));

        [HttpGet]
        public ExecResult<FinalInspOrderDto> GetFinalInspOrderById(int id) => ExecResult.Success(_Service.GetFinalInspOrderById(id));

        [HttpPost]
        public ExecResult<List<FinalInspOrderDto>> GetFinalInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult) =>
            ExecResult.Success(_Service.GetFinalInspOrderList(areaId, startDate, endDate, inspOrderNo, mfgOrderNo, orderStatus, inventoryId, inventoryCode, batchNo, inspResult));

        /// <summary>
        /// 质检单通用分页列表。InspType：1000 首件检、1100 巡检、1300 FQC。
        /// 只返回表头；检验明细和图片请走对应的按单查询。
        /// 开始日期、结束日期、单据状态可不传；不传则不按该项筛选。
        /// 单据状态可传多个，用英文逗号分隔，例如 "0,100"；单个数字也可传。
        /// Summary 为当前查询条件下各状态笔数，以及已判定、已审核的合格/不合格笔数。
        /// </summary>
        [HttpPost]
        public ExecResult<InspOrderPageResultDto> GetInspOrderPage(InspOrderPageQueryDto query) =>
            ExecResult.Success(_Service.GetInspOrderPage(query));

        /// <summary>
        /// SPC：按产品+检验类型取最新已发布 SIP 的数值型项目
        /// </summary>
        [HttpGet]
        public ExecResult<List<SpcSipInspItemOptionDto>> GetSpcSipInspItems(int inventoryId, int inspType) =>
            ExecResult.Success(_Service.GetSpcSipInspItems(inventoryId, inspType));

        /// <summary>
        /// SPC 分析报表（I-MR，界面称 X̄-R）
        /// </summary>
        [HttpPost]
        public ExecResult<SpcAnalysisReportDto> GetSpcAnalysisReport(DateOnly startDate, DateOnly endDate, int? areaId, int inventoryId, int inspType, int sipInspItemId) =>
            ExecResult.Success(_Service.GetSpcAnalysisReport(startDate, endDate, areaId, inventoryId, inspType, sipInspItemId));

        [HttpGet]
        public ExecResult ReviewInspOrder(int id, int userId)
        {
            _Service.ReviewInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReviewInspOrder(int id, int userId)
        {
            _Service.UnReviewInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult JudgeUnQualified(int id, int userId, string memo)
        {
            _Service.JudgeUnQualified(id, userId, memo);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult JudgeInspOrder(int id, int userId, int result)
        {
            _Service.JudgeInspOrder(id, userId, result);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnJudgeInspOrder(int id, int userId)
        {
            _Service.UnJudgeInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult<string> GetErpAvailableQty(string mfgOrderNo)
        {
            var result = _Service.GetErpAvailableQty(mfgOrderNo);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<string> GetErpAvailableQtyWithInTransit(string mfgOrderNo)
        {
            var result = _Service.GetErpAvailableQtyWithInTransit(mfgOrderNo);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult SaveInspOrderDefect(int inspOrderId, decimal UnQualifiedQty, List<InspOrderDefectDetailDto> defectDetails)
        {
            _Service.SaveInspOrderDefect(inspOrderId, UnQualifiedQty, defectDetails);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult<QueryResult<InspOrderDefectDetailDto>> GetInspOrderDefectDetails(QueryCondition queryCondition) =>
    ExecResult.Success(_Service.GetInspOrderDefectDetails(queryCondition));

        /// <summary>
        /// 设置工单免首检
        /// </summary>
        /// <param name="workOrderId"></param>
        /// <param name="userId"></param>
        /// <param name="memo"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult SetNonInspOrder(int workOrderId, int userId, string memo)
        {
            _Service.SetNonInspOrder(workOrderId, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消工单免首检
        /// </summary>
        /// <param name="workOrderId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CancelNonInspOrder(int workOrderId)
        {
            _Service.CancelNonInspOrder(workOrderId);
            return ExecResult.Success();
        }

        #endregion

        #region ERP FQC

        /// <summary>
        /// 推送 FQC 检验单到鼎捷 ERP（CreateFQCDataRequest）。
        /// 返回 ERP 判定结果：Success=true 时 ReturnValue 为 ERP FQC 单号(qcf01)；
        /// Success=false 时 Code/Description 为 ERP 返回的拒绝原因。
        /// </summary>
        /// <param name="request">FQC 单据内容（日期 yyyy/MM/dd、时间 HH:mm、数量为数字字符串）。</param>
        /// <param name="cancellationToken"></param>
        [HttpPost]
        public async Task<ExecResult<DigiwinCallResult<string>>> CreateErpFqc(CreateFqcDataRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _Erp.CreateFqcDataAsync(request, cancellationToken);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
