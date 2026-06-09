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
        public ExecResult GetEqStatusList() => ExecResult.Success(_Service.GetEqStatusList());

        [HttpPost]
        public ExecResult GetEqSpecStatusList() => ExecResult.Success(_Service.GetEqSpecStatusList());

        [HttpPost]
        public ExecResult GetEqInspOrderStatusList() => ExecResult.Success(_Service.GetEqInspOrderStatusList());

        [HttpPost]
        public ExecResult GetEqMaintOrderStatusList() => ExecResult.Success(_Service.GetEqMaintOrderStatusList());

        [HttpPost]
        public ExecResult GetEqRepairReqStatusList() => ExecResult.Success(_Service.GetEqRepairReqStatusList());

        [HttpPost]
        public ExecResult GetEqRepairOrderStatusList() => ExecResult.Success(_Service.GetEqRepairOrderStatusList());

        [HttpPost]
        public ExecResult GetEqMaintCycleTypeList() => ExecResult.Success(_Service.GetEqMaintCycleTypeList());

        [HttpPost]
        public ExecResult GetEqRepairPriorityList() => ExecResult.Success(_Service.GetEqRepairPriorityList());

        [HttpPost]
        public ExecResult GetInspItemTypeList() => ExecResult.Success(_Service.GetInspItemTypeList());

        [HttpPost]
        public ExecResult GetInspValueTypeList() => ExecResult.Success(_Service.GetInspValueTypeList());

        [HttpPost]
        public ExecResult GetDefectSeverityList() => ExecResult.Success(_Service.GetDefectSeverityList());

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
        public ExecResult GetEqClassById(int id) => ExecResult.Success(_Service.GetEqClassByID(id));

        [HttpPost]
        public ExecResult GetEqClassList(QueryCondition queryCondition) =>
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
        public ExecResult GetEqFailureById(int id) => ExecResult.Success(_Service.GetEqFailureById(id));

        [HttpPost]
        public ExecResult GetEqFailureList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqFailureList(queryCondition));

        #endregion

        #region EqInspSpec

        [HttpPost]
        public ExecResult CreateEqInspSpec(EqInspSpecDto entity) =>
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
        public ExecResult GetEqInspSpecById(int id) => ExecResult.Success(_Service.GetEqInspSpecById(id));

        [HttpPost]
        public ExecResult GetEqInspSpecList(QueryCondition queryCondition) =>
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
        public ExecResult CreateEqMaintSpec(EqMaintSpecDto entity) =>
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
        public ExecResult GetEqMaintSpecById(int id) => ExecResult.Success(_Service.GetEqMaintSpecById(id));

        [HttpPost]
        public ExecResult GetEqMaintSpecList(QueryCondition queryCondition) =>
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
        public ExecResult CreateEqInspOrder(EqInspOrderDto entity) =>
            ExecResult.Success(_Service.CreateEqInspOrder(entity));

        [HttpPost]
        public ExecResult UpdateEqInspOrder(EqInspOrderDto entity)
        {
            _Service.UpdateEqInspOrder(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqInspOrderById(int id)
        {
            _Service.DeleteEqInspOrderById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetEqInspOrderById(int id) => ExecResult.Success(_Service.GetEqInspOrderById(id));

        [HttpPost]
        public ExecResult GetEqInspOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqInspOrderList(queryCondition));

        [HttpPost]
        public ExecResult StartEqInspOrder(int id, int userId)
        {
            _Service.StartEqInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CompleteEqInspOrder(int id, int userId)
        {
            _Service.CompleteEqInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CloseEqInspOrder(int id, int userId)
        {
            _Service.CloseEqInspOrder(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region EqMaintOrder

        [HttpPost]
        public ExecResult CreateEqMaintOrder(EqMaintOrderDto entity) =>
            ExecResult.Success(_Service.CreateEqMaintOrder(entity));

        [HttpPost]
        public ExecResult UpdateEqMaintOrder(EqMaintOrderDto entity)
        {
            _Service.UpdateEqMaintOrder(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteEqMaintOrderById(int id)
        {
            _Service.DeleteEqMaintOrderById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetEqMaintOrderById(int id) => ExecResult.Success(_Service.GetEqMaintOrderById(id));

        [HttpPost]
        public ExecResult GetEqMaintOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqMaintOrderList(queryCondition));

        [HttpPost]
        public ExecResult StartEqMaintOrder(int id, int userId)
        {
            _Service.StartEqMaintOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CompleteEqMaintOrder(int id, int userId)
        {
            _Service.CompleteEqMaintOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CloseEqMaintOrder(int id, int userId)
        {
            _Service.CloseEqMaintOrder(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region EqRepairReq

        [HttpPost]
        public ExecResult CreateEqRepairReq(EqRepairReqDto entity) =>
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
        public ExecResult GetEqRepairReqById(int id) => ExecResult.Success(_Service.GetEqRepairReqById(id));

        [HttpPost]
        public ExecResult GetEqRepairReqList(QueryCondition queryCondition) =>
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

        [HttpPost]
        public ExecResult CreateEqRepairOrderFromReq(int eqRepairReqId, EqRepairOrderDto entity) =>
            ExecResult.Success(_Service.CreateEqRepairOrderFromReq(eqRepairReqId, entity));

        #endregion

        #region EqRepairOrder

        [HttpPost]
        public ExecResult UpdateEqRepairOrder(EqRepairOrderDto entity)
        {
            _Service.UpdateEqRepairOrder(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetEqRepairOrderById(int id) => ExecResult.Success(_Service.GetEqRepairOrderById(id));

        [HttpPost]
        public ExecResult GetEqRepairOrderList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetEqRepairOrderList(queryCondition));

        [HttpPost]
        public ExecResult StartEqRepairOrder(int id, int userId)
        {
            _Service.StartEqRepairOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CompleteEqRepairOrder(int id, int userId)
        {
            _Service.CompleteEqRepairOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult CloseEqRepairOrder(int id, int userId)
        {
            _Service.CloseEqRepairOrder(id, userId);
            return ExecResult.Success();
        }

        #endregion
    }
}
