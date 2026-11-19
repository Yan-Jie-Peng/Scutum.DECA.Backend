using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 排产计划接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Aps")]
    public class ApsController : ControllerBase
    {
        private readonly IApsService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public ApsController(IApsService service)
        {
            _Service = service;
        }

        #region ProdPlan


        /// <summary>
        /// 获取未排产的生产订单
        /// </summary>
        /// <param name="queryString"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<MfgOrderUnscheduledDto>> GetUnscheduledMfgOrder(string queryString)
        {
            var result = _Service.GetUnscheduledMfgOrder(queryString);
            return ExecResult.Success(result);
        }


        /// <summary>
        /// 获取释放资源的挂起工单
        /// </summary>
        /// <param name="queryString"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<WorkOrderUnscheduledDto>> GetUnscheduledWorkOrder(string queryString)
        {
            var result = _Service.GetUnscheduledWorkOrder(queryString);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 批量排产制造订单（拆单并直接下达工单）
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<int>> ScheduleMfgOrderList(List<MfgOrderUnscheduledDto> entities)
        {
            var ids = _Service.ScheduleMfgOrderList(entities);
            return ExecResult.Success(ids);
        }

        /// <summary>
        /// 批量排产工单（绑定工作中心并下达）
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult ScheduleWorkOrderList(List<WorkOrderUnscheduledDto> entities)
        {
            _Service.ScheduleWorkOrderList(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消排产：释放工作中心并将工单状态回退为 Created
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SetUnscheduledWorkOrder(List<int> workOrderIds)
        {
            _Service.SetUnscheduledWorkOrder(workOrderIds);
            return ExecResult.Success();
        }

        #endregion

        #region WorkingSchedule

        /// <summary>
        /// 同步指定工厂、指定部门的年度日历（数据来源 timor.tech 节假日 API）
        /// </summary>
        /// <param name="year">需要同步的年份</param>
        /// <param name="siteId">工厂</param>
        /// <param name="deptId">部门</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SyncCalendar(int year, int siteId, int deptId)
        {
            if (year < DateTime.Now.Year)
                throw new Exception("不可同步过去的年份日历");
            _Service.SyncCalendar(year, siteId, deptId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询工作日历
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<WorkingCalendarDto>> GetWorkingCalendar(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkingCalendar(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 单独设置工作日历
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SetWorkingCalendar(WorkingCalendarDto dto)
        {
            _Service.SetWorkingCalendar(dto);
            return ExecResult.Success();
        }

        #endregion
    }
}
