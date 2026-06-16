using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 成品管理：区域时间段成品产出查询，及按 MO 钻取物料与工单（只读）。
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "FinishedGoodsMgmt")]
    public class FinishedGoodsMgmtController : ControllerBase
    {
        private readonly IFinishedGoodsMgmtService _Service;

        public FinishedGoodsMgmtController(IFinishedGoodsMgmtService service)
        {
            _Service = service;
        }

        #region 成品产出

        /// <summary>
        /// 按区域与时间段查询成品产出明细（仅已审核，按 ProdCpltOrderDate 过滤）
        /// </summary>
        [HttpGet]
        public ExecResult<List<FinishedGoodsOutputDto>> GetFinishedGoodsOutputList(
            int areaId,
            DateTime beginDateTime,
            DateTime endDateTime,
            int? productId = null)
        {
            var result = _Service.GetFinishedGoodsOutputList(areaId, beginDateTime, endDateTime, productId);
            return ExecResult.Success(result);
        }

        #endregion

        #region MO 钻取

        /// <summary>
        /// 按制造订单查询物料使用明细（叫料/收料/耗料/退料全流水）
        /// </summary>
        [HttpGet]
        public ExecResult<MfgOrderMaterialUsageDto> GetMfgOrderMaterialUsage(int mfgOrderId)
        {
            var result = _Service.GetMfgOrderMaterialUsage(mfgOrderId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按制造订单查询关联工单清单
        /// </summary>
        [HttpGet]
        public ExecResult<List<FinishedGoodsWorkOrderDto>> GetWorkOrderListByMfgOrderId(int mfgOrderId)
        {
            var result = _Service.GetWorkOrderListByMfgOrderId(mfgOrderId);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
