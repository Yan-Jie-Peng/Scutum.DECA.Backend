using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 金蝶接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Kingdee")]
    public class KingdeeController : ControllerBase
    {
        private readonly IKingdeeService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        public KingdeeController(IKingdeeService service)
        {
            _Service = service;
        }

        /// <summary>
        /// 原材料（根据物料属性：FErpClsID来区分）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetKingdeeMaterialList()
        {
            _Service.GetKingdeeMaterialList();
            return ExecResult.Success();
        }

        /// <summary>
        /// 产成品（根据物料属性：FErpClsID来区分）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetKingdeeProductList()
        {
            _Service.GetKingdeeProductList();
            return ExecResult.Success();
        }

        /// <summary>
        /// 同步金蝶模具并分页返回本地工装（注塑模）列表。
        /// </summary>
        [HttpPost]
        public ExecResult GetKingdeeMoldList()
        {
            _Service.GetKingdeeMoldList();
            return ExecResult.Success();
        }

        /// <summary>
        /// 从金蝶按开工日期拉取生产订单并分页返回。
        /// beginDateTime/endDateTime 默认从查询字符串绑定；<see cref="QueryPager"/> 从请求体绑定（PageIndex 从 1 开始）。
        /// 日期按本地日历日的起止包含（含 end 日当天）。
        /// </summary>
        [HttpPost]
        public ExecResult GetKingdeeMoList([FromQuery] DateTime beginDateTime, [FromQuery] DateTime endDateTime, [FromBody] QueryPager pager)
        {
            var qry = _Service.GetKingdeeMoList(beginDateTime, endDateTime, pager);
            return ExecResult.Success(qry);
        }

        [HttpPost]
        public ExecResult CreateKingdeeMoList(List<MfgOrderDto> entities)
        {
            _Service.CreateKingdeeMoList(entities);
            return ExecResult.Success();
        }
    }
}
