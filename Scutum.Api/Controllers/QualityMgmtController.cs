using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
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

        public QualityMgmtController(IQualityMgmtService service)
        {
            _Service = service;
        }

        #region 枚举

        /// <summary>检测项目类型</summary>
        [HttpPost]
        public ExecResult GetInspItemTypeList() => ExecResult.Success(_Service.GetInspItemTypeList());

        /// <summary>检测值类型（计数型/计量型）</summary>
        [HttpPost]
        public ExecResult GetInspValueTypeList() => ExecResult.Success(_Service.GetInspValueTypeList());

        /// <summary>缺陷严重度</summary>
        [HttpPost]
        public ExecResult GetDefectSeverityList() => ExecResult.Success(_Service.GetDefectSeverityList());

        /// <summary>质检规程类型（来料检/过程检/终检/出货检）</summary>
        [HttpPost]
        public ExecResult GetSipTypeList() => ExecResult.Success(_Service.GetSipTypeList());

        /// <summary>检验类型（首件检/巡检/全检/抽样检等）</summary>
        [HttpPost]
        public ExecResult GetInspTypeList() => ExecResult.Success(_Service.GetInspTypeList());

        /// <summary>抽样类型</summary>
        [HttpPost]
        public ExecResult GetSamplingTypeList() => ExecResult.Success(_Service.GetSamplingTypeList());

        /// <summary>检验等级</summary>
        [HttpPost]
        public ExecResult GetInspLevelList() => ExecResult.Success(_Service.GetInspLevelList());

        /// <summary>质检规程状态</summary>
        [HttpPost]
        public ExecResult GetSipStatusList() => ExecResult.Success(_Service.GetSipStatusList());

        /// <summary>质检单状态</summary>
        [HttpPost]
        public ExecResult GetInspOrderStatusList() => ExecResult.Success(_Service.GetInspOrderStatusList());

        /// <summary>控制计划类型</summary>
        [HttpPost]
        public ExecResult GetControlPlanTypeList() => ExecResult.Success(_Service.GetControlPlanTypeList());

        /// <summary>控制计划状态</summary>
        [HttpPost]
        public ExecResult GetControlPlanStatusList() => ExecResult.Success(_Service.GetControlPlanStatusList());

        /// <summary>抽样方案状态</summary>
        [HttpPost]
        public ExecResult GetSamplingPlanStatusList() => ExecResult.Success(_Service.GetSamplingPlanStatusList());

        /// <summary>控制计划阶段</summary>
        [HttpPost]
        public ExecResult GetControlPlanStageList() => ExecResult.Success(_Service.GetControlPlanStageList());

        /// <summary>控制计划特性类型</summary>
        [HttpPost]
        public ExecResult GetCharacteristicTypeList() => ExecResult.Success(_Service.GetCharacteristicTypeList());

        #endregion

        #region 缺陷 Defect

        [HttpPost]
        public ExecResult CreateDefect(DefectDto entity)
        {
            _Service.CreateDefect(entity);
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
        public ExecResult GetDefectById(int id) => ExecResult.Success(_Service.GetDefectById(id));

        [HttpPost]
        public ExecResult GetDefectList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetDefectList(queryCondition));

        #endregion

        #region 抽样方案 SamplingPlan

        [HttpPost]
        public ExecResult CreateSamplingPlan(SamplingPlanDto entity) =>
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
        public ExecResult GetSamplingPlanById(int id) => ExecResult.Success(_Service.GetSamplingPlanById(id));

        [HttpPost]
        public ExecResult GetSamplingPlanList(QueryCondition queryCondition) =>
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
        public ExecResult CreateSip(SipDto entity) => ExecResult.Success(_Service.CreateSip(entity));

        [HttpPost]
        public ExecResult UpdateSip(SipDto entity)
        {
            _Service.UpdateSip(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteSipById(int id)
        {
            _Service.DeleteSipById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetSipById(int id) => ExecResult.Success(_Service.GetSipById(id));

        [HttpPost]
        public ExecResult GetSipList(QueryCondition queryCondition) =>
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

        #endregion

        #region 控制计划 ControlPlan

        [HttpPost]
        public ExecResult CreateControlPlan(ControlPlanDto entity) =>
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
        public ExecResult GetControlPlanById(int id) => ExecResult.Success(_Service.GetControlPlanById(id));

        [HttpPost]
        public ExecResult GetControlPlanList(QueryCondition queryCondition) =>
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
        public ExecResult CreateControlPlanDefect(ControlPlanDefectDto entity) =>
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
        public ExecResult GetControlPlanDefectById(int id) =>
            ExecResult.Success(_Service.GetControlPlanDefectById(id));

        [HttpPost]
        public ExecResult GetControlPlanDefectList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetControlPlanDefectList(queryCondition));

        #endregion

        #region 质检单 InspOrder

        [HttpPost]
        public ExecResult CreateInspOrder(InspOrderDto entity) => ExecResult.Success(_Service.CreateInspOrder(entity));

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
        public ExecResult GetInspOrderById(int id) => ExecResult.Success(_Service.GetInspOrderById(id));

        [HttpPost]
        public ExecResult GetInspOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetInspOrderList(queryCondition));

        [HttpPost]
        public ExecResult SaveInspOrder(InspOrderDto entity)
        {
            _Service.SaveInspOrder(entity);
            return ExecResult.Success();
        }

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
        public ExecResult ReleaseInspOrder(int id, int userId)
        {
            _Service.ReleaseInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnReleaseInspOrder(int id, int userId)
        {
            _Service.UnReleaseInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ObsoleteInspOrder(int id, int userId)
        {
            _Service.ObsoleteInspOrder(id, userId);
            return ExecResult.Success();
        }

        #endregion
    }
}
