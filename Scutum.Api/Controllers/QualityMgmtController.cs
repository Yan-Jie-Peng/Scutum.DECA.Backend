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

        /// <summary>不良原因-缺陷等级</summary>
        [HttpPost]
        public ExecResult GetInspDefectSeverityList() => ExecResult.Success(_Service.GetInspDefectSeverityList());

        /// <summary>不良原因-缺陷类别</summary>
        [HttpPost]
        public ExecResult GetInspDefectCategoryList() => ExecResult.Success(_Service.GetInspDefectCategoryList());

        /// <summary>质检规程类型（来料检/过程检/终检/出货检）</summary>
        [HttpPost]
        public ExecResult GetSipTypeList() => ExecResult.Success(_Service.GetSipTypeList());

        /// <summary>检验类型（首件检/巡检/全检/抽样检等）</summary>
        [HttpPost]
        public ExecResult GetInspTypeList() => ExecResult.Success(_Service.GetInspTypeList());

        /// <summary>抽样方法（系统抽样/随机抽样）</summary>
        [HttpPost]
        public ExecResult GetSamplingMethodList() => ExecResult.Success(_Service.GetSamplingMethodList());

        /// <summary>抽检间隔类型（无/数量/时间）</summary>
        [HttpPost]
        public ExecResult GetSamplingIntervalTypeList() => ExecResult.Success(_Service.GetSamplingIntervalTypeList());

        /// <summary>质检单状态</summary>
        [HttpPost]
        public ExecResult GetInspOrderStatusList() => ExecResult.Success(_Service.GetInspOrderStatusList());

        #endregion

        #region 不良原因 InspDefect

        [HttpPost]
        public ExecResult CreateInspDefect(InspDefectDto entity)
        {
            _Service.CreateInspDefect(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateInspDefect(InspDefectDto entity)
        {
            _Service.UpdateInspDefect(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteInspDefectById(int id)
        {
            _Service.DeleteInspDefectById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetInspDefectById(int id) => ExecResult.Success(_Service.GetInspDefectById(id));

        [HttpPost]
        public ExecResult GetInspDefectList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetInspDefectList(queryCondition));

        #endregion

        #region 检测项目 InspItem

        [HttpPost]
        public ExecResult CreateInspItem(InspItemDto entity)
        {
            _Service.CreateInspItem(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult UpdateInspItem(InspItemDto entity)
        {
            _Service.UpdateInspItem(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteInspItemById(int id)
        {
            _Service.DeleteInspItemById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetInspItemById(int id) => ExecResult.Success(_Service.GetInspItemById(id));

        [HttpPost]
        public ExecResult GetInspItemList(QueryCondition queryCondition) =>
            ExecResult.Success(_Service.GetInspItemList(queryCondition));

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
        public ExecResult ApproveSip(int id, int userId)
        {
            _Service.ApproveSip(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnApproveSip(int id, int userId)
        {
            _Service.UnApproveSip(id, userId);
            return ExecResult.Success();
        }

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

        [HttpGet]
        public ExecResult StartInspOrder(int id, int userId)
        {
            _Service.StartInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult SaveInspOrder(InspOrderDto entity)
        {
            _Service.SaveInspOrder(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult SubmitInspOrder(int id, int userId)
        {
            _Service.SubmitInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnSubmitInspOrder(int id, int userId)
        {
            _Service.UnSubmitInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult ReviewInspOrder(int id, int userId)
        {
            _Service.ReviewInspOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult CloseInspOrder(int id, int userId)
        {
            _Service.CloseInspOrder(id, userId);
            return ExecResult.Success();
        }

        #endregion
    }
}
