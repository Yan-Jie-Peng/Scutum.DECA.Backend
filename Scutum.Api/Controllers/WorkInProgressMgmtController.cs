using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 在制品管理：线边追溯（按 MO）与工序在制品只读查询（现场物料仓见 RawMaterialMgmt）。
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "WorkInProgressMgmt")]
    public class WorkInProgressMgmtController : ControllerBase
    {
        private readonly IWorkInProgressMgmtService _Service;

        public WorkInProgressMgmtController(IWorkInProgressMgmtService service)
        {
            _Service = service;
        }

        #region 线边追溯

        /// <summary>
        /// 按制造订单线边追溯
        /// </summary>
        [HttpGet]
        public ExecResult GetLineSideTraceByMfgOrderId(int mfgOrderId)
        {
            var result = _Service.GetLineSideTraceByMfgOrderId(mfgOrderId);
            return ExecResult.Success(result);
        }

        #endregion

        #region 工序在制品

        /// <summary>
        /// 按区域查询工序在制品明细（仅返回在制品数量大于 0 的执行中工单）
        /// </summary>
        [HttpGet]
        public ExecResult GetProductionWipList(int areaId)
        {
            var result = _Service.GetProductionWipList(areaId);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
