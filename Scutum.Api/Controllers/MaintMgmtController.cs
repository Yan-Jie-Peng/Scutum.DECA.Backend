using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 设备维护管理：分类、点检、保养、维修
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MaintMgmt")]
    public class MaintMgmtController : ControllerBase
    {
        private readonly IMaintMgmtService _Service;
        private readonly IHttpContextAccessor _ContextAccessor;

        public MaintMgmtController(IMaintMgmtService service, IHttpContextAccessor contextAccessor)
        {
            _Service = service;
            _ContextAccessor = contextAccessor;
        }

        #region 枚举

        [HttpPost]
        public ExecResult<List<EnumEntry<EqStatus, int>>> GetEqStatusList() => ExecResult.Success(_Service.GetEqStatusList());

        [HttpPost]
        public ExecResult<List<EnumEntry<EqSpecStatus, int>>> GetEqSpecStatusList() => ExecResult.Success(_Service.GetEqSpecStatusList());

        [HttpPost]
        public ExecResult<List<EnumEntry<EqInspOrderStatus, int>>> GetEqInspOrderStatusList() => ExecResult.Success(_Service.GetEqInspOrderStatusList());

        [HttpPost]
        public ExecResult<List<EnumEntry<EqMaintOrderStatus, int>>> GetEqMaintOrderStatusList() => ExecResult.Success(_Service.GetEqMaintOrderStatusList());

        [HttpPost]
        public ExecResult<List<EnumEntry<EqRepairReqStatus, int>>> GetEqRepairReqStatusList() => ExecResult.Success(_Service.GetEqRepairReqStatusList());

        [HttpPost]
        public ExecResult<List<EnumEntry<EqRepairOrderStatus, int>>> GetEqRepairOrderStatusList() => ExecResult.Success(_Service.GetEqRepairOrderStatusList());

        [HttpPost]
        public ExecResult<List<EnumEntry<EqMaintCycleType, int>>> GetEqMaintCycleTypeList() => ExecResult.Success(_Service.GetEqMaintCycleTypeList());

        //[HttpPost]
        //public ExecResult<List<EnumEntry<InspItemType, int>>> GetInspItemTypeList() => ExecResult.Success(_Service.GetInspItemTypeList());

        [HttpPost]
        public ExecResult<List<EnumEntry<InspValueType, int>>> GetInspValueTypeList() => ExecResult.Success(_Service.GetInspValueTypeList());

        [HttpPost]
        public ExecResult<List<EnumEntry<DefectSeverity, int>>> GetDefectSeverityList() => ExecResult.Success(_Service.GetDefectSeverityList());

        #endregion

        #region EqClass

        [HttpPost]
        public ExecResult CreateEqClass(EqClassDto entity)
        {
            _Service.CreateEqClass(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateEqClass(EqClassDto entity)
        {
            _Service.UpdateEqClass(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqClassById(int id)
        {
            _Service.DeleteEqClassByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqClassDto> GetEqClassById(int id) => ExecResult.Success(_Service.GetEqClassByID(id));

        [HttpPost]
        public ExecResult<QueryResult<EqClassDto>> GetEqClassList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqClassList(queryCondition));

        #endregion

        #region EqFailure

        [HttpPost]
        public ExecResult CreateEqFailure(EqFailureDto entity)
        {
            _Service.CreateEqFailure(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateEqFailure(EqFailureDto entity)
        {
            _Service.UpdateEqFailure(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqFailureById(int id)
        {
            _Service.DeleteEqFailureById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqFailureDto> GetEqFailureById(int id) => ExecResult.Success(_Service.GetEqFailureById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqFailureDto>> GetEqFailureList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqFailureList(queryCondition));

        #endregion

        #region EqInspSpec

        [HttpPost]
        public ExecResult<int> CreateEqInspSpec(EqInspSpecDto entity) =>
            ExecResult.Success(_Service.CreateEqInspSpec(entity));

        [HttpPost]
        public ExecResult UpdateEqInspSpec(EqInspSpecDto entity)
        {
            _Service.UpdateEqInspSpec(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqInspSpecById(int id)
        {
            _Service.DeleteEqInspSpecById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqInspSpecDto> GetEqInspSpecById(int id) => ExecResult.Success(_Service.GetEqInspSpecById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqInspSpecDto>> GetEqInspSpecList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqInspSpecList(queryCondition));

        [HttpPost]
        public ExecResult ReviewEqInspSpec(int id, int userId)
        {
            _Service.ReviewEqInspSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnReviewEqInspSpec(int id, int userId)
        {
            _Service.UnReviewEqInspSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ReleaseEqInspSpec(int id, int userId)
        {
            _Service.ReleaseEqInspSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnReleaseEqInspSpec(int id, int userId)
        {
            _Service.UnReleaseEqInspSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ObsoleteEqInspSpec(int id, int userId)
        {
            _Service.ObsoleteEqInspSpec(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region EqMaintSpec

        [HttpPost]
        public ExecResult<int> CreateEqMaintSpec(EqMaintSpecDto entity) =>
            ExecResult.Success(_Service.CreateEqMaintSpec(entity));

        [HttpPost]
        public ExecResult UpdateEqMaintSpec(EqMaintSpecDto entity)
        {
            _Service.UpdateEqMaintSpec(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqMaintSpecById(int id)
        {
            _Service.DeleteEqMaintSpecById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqMaintSpecDto> GetEqMaintSpecById(int id) => ExecResult.Success(_Service.GetEqMaintSpecById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqMaintSpecDto>> GetEqMaintSpecList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqMaintSpecList(queryCondition));

        [HttpPost]
        public ExecResult ReviewEqMaintSpec(int id, int userId)
        {
            _Service.ReviewEqMaintSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnReviewEqMaintSpec(int id, int userId)
        {
            _Service.UnReviewEqMaintSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ReleaseEqMaintSpec(int id, int userId)
        {
            _Service.ReleaseEqMaintSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnReleaseEqMaintSpec(int id, int userId)
        {
            _Service.UnReleaseEqMaintSpec(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ObsoleteEqMaintSpec(int id, int userId)
        {
            _Service.ObsoleteEqMaintSpec(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region EqInspOrder

        [HttpPost]
        public ExecResult<int> CreateEqInspOrder(EqInspOrderDto entity) =>
            ExecResult.Success(_Service.CreateEqInspOrder(entity));

        [HttpPost]
        public ExecResult UpdateEqInspOrder(EqInspOrderDto entity)
        {
            _Service.UpdateEqInspOrder(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult SubmitEqInspOrder(EqInspOrderDto entity)
        {
            _Service.SubmitEqInspOrder(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnSubmitEqInspOrder(int id, int userId)
        {
            _Service.UnSubmitEqInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ReviewEqInspOrder(int id, int userId)
        {
            _Service.ReviewEqInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnReviewEqInspOrder(int id, int userId)
        {
            _Service.UnReviewEqInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqInspOrderById(int id)
        {
            _Service.DeleteEqInspOrderById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqInspOrderDto> GetEqInspOrderById(int id) => ExecResult.Success(_Service.GetEqInspOrderById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqInspOrderDto>> GetEqInspOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqInspOrderList(queryCondition));

        #endregion

        #region EqMaintOrder

        [HttpPost]
        public ExecResult<int> CreateEqMaintOrder(EqMaintOrderDto entity) =>
            ExecResult.Success(_Service.CreateEqMaintOrder(entity));

        [HttpPost]
        public ExecResult UpdateEqMaintOrder(EqMaintOrderDto entity)
        {
            _Service.UpdateEqMaintOrder(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult SubmitEqMaintOrder(EqMaintOrderDto entity)
        {
            _Service.SubmitEqMaintOrder(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnSubmitEqMaintOrder(int id, int userId)
        {
            _Service.UnSubmitEqMaintOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ReviewEqMaintOrder(int id, int userId)
        {
            _Service.ReviewEqMaintOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnReviewEqMaintOrder(int id, int userId)
        {
            _Service.UnReviewEqMaintOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqMaintOrderById(int id)
        {
            _Service.DeleteEqMaintOrderById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqMaintOrderDto> GetEqMaintOrderById(int id) => ExecResult.Success(_Service.GetEqMaintOrderById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqMaintOrderDto>> GetEqMaintOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqMaintOrderList(queryCondition));

        #endregion

        #region EqRepairReq

        [HttpPost]
        public ExecResult<int> CreateEqRepairReq(EqRepairReqDto entity) =>
            ExecResult.Success(_Service.CreateEqRepairReq(entity));

        [HttpPost]
        public ExecResult UpdateEqRepairReq(EqRepairReqDto entity)
        {
            _Service.UpdateEqRepairReq(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqRepairReqById(int id)
        {
            _Service.DeleteEqRepairReqById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqRepairReqDto> GetEqRepairReqById(int id) => ExecResult.Success(_Service.GetEqRepairReqById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqRepairReqDto>> GetEqRepairReqList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqRepairReqList(queryCondition));

        [HttpPost]
        public ExecResult ApproveEqRepairReq(int id, int userId)
        {
            _Service.ApproveEqRepairReq(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnApproveEqRepairReq(int id, int userId)
        {
            _Service.UnApproveEqRepairReq(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region EqRepairOrder
        [HttpPost]
        public ExecResult<int> CreateEqRepairOrder(int eqRepairReqId, EqRepairOrderDto entity) =>
            ExecResult.Success(_Service.CreateEqRepairOrder(eqRepairReqId, entity));

        [HttpPost]
        public ExecResult UpdateEqRepairOrder(EqRepairOrderDto entity)
        {
            _Service.UpdateEqRepairOrder(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqRepairOrderById(int id)
        {
            _Service.DeleteEqRepairOrderById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<EqRepairOrderDto> GetEqRepairOrderById(int id) => ExecResult.Success(_Service.GetEqRepairOrderById(id));

        [HttpPost]
        public ExecResult<QueryResult<EqRepairOrderDto>> GetEqRepairOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqRepairOrderList(queryCondition));

        [HttpPost]
        public ExecResult ApproveEqRepairOrder(int id, int userId)
        {
            _Service.ApproveEqRepairOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UnApproveEqRepairOrder(int id, int userId)
        {
            _Service.UnApproveEqRepairOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult StartEqRepairOrder(int id, int userId, int assignTo = 0)
        {
            _Service.StartEqRepairOrder(id, userId, assignTo);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CompleteEqRepairOrder(int id, int userId, string rootCause)
        {
            _Service.CompleteEqRepairOrder(id, userId, rootCause);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult ConfirmEqRepairOrder(int id, int userId, bool? repairResult)
        {
            _Service.ConfirmEqRepairOrder(id, userId, repairResult);
            return ExecResult.Success();
        }

        #endregion
    }
}
