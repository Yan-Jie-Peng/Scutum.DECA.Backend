using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 数据可视化：Area 下 WorkCenter / WorkOrder 概要
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "DataViz")]
    public class DataVizController : ControllerBase
    {
        private readonly IDataVizService _Service; 

        public DataVizController(IDataVizService service)
        {
            _Service = service;
        }

        /// <summary>
        /// Area 下 WorkCenter 当下概要（基本信息、在制工单、主设备当日运行时长、当日 KPI）
        /// </summary>
        [HttpPost]
        public ExecResult<List<WorkCenterOverviewDto>> GetAreaWorkCenterOverview(string areaIds)
        {
            return ExecResult.Success(_Service.GetAreaWorkCenterOverview(areaIds));
        }

        /// <summary>
        /// Area 下 WorkOrder 概要（基本信息、关联 MfgOrder、工时/产量/产能）
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<WorkOrderOverviewDto>> GetAreaWorkOrderOverview(string areaIds, [FromBody] QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetAreaWorkOrderOverview(areaIds, queryCondition));
        }
    }
}
