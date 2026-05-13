using System;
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
        /// 生成排产计划：按输入的生产订单与排产因子拆分工单并排布
        /// </summary>
        /// <param name="prodPlanDto">计划头、输入项（MfgOrderId+优先级）、排产因子</param>
        /// <returns>生产计划Id</returns>
        [HttpPost]
        public ExecResult GenerateProdPlan(ProdPlanDto prodPlanDto)
        {
            var prodPlanId = _Service.GenerateProdPlan(prodPlanDto);
            return ExecResult.Success(prodPlanId);
        }

        /// <summary>
        /// 清理排产计划：删除该计划及其生成的草稿工单
        /// </summary>
        /// <param name="prodPlanId">生产计划Id</param>
        [HttpPost]
        public ExecResult CleanUpProdPlan(int prodPlanId)
        {
            _Service.CleanUpProdPlan(prodPlanId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据Id获取排产计划（含输入项、排产因子、输出工单）
        /// </summary>
        /// <param name="prodPlanId">生产计划Id</param>
        [HttpGet]
        public ExecResult GetProdPlanById(int prodPlanId)
        {
            var result = _Service.GetProdPlanById(prodPlanId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取排产历史
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetProdPlanList(QueryCondition queryCondition)
        {
            var result = _Service.GetProdPlanList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取未排产的生产订单
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetUnscheduledMfgOrder(QueryCondition queryCondition)
        {
            var result = _Service.GetUnscheduledMfgOrder(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取释放资源的挂起工单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetUnscheduledWorkOrder()
        {
            var result = _Service.GetUnscheduledWorkOrder();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取排产因子
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetApsFactorList()
        {
            var result = _Service.GetApsFactorList();
            return ExecResult.Success(result);
        }

        #endregion

        #region WorkingSchedule

        /// <summary>
        /// ͬ同步年度日历
        /// </summary>
        /// <param name="year">需要同步的年份</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SyncCalendar(int year)
        {
            if (year < DateTime.Now.Year)
                throw new Exception("不可同步过去的年份日历");
            _Service.SyncCalendar(year);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询工作日历
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetWorkingCalendar(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkingCalendar(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工作日历出勤人数
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveWorkingCalendarDef(WorkingCalendarDefDto entity)
        {
            _Service.SaveWorkingCalendarDef(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询工作日历出勤人数
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetWorkingCalendarDef(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkingCalendarDef(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 删除工作日历出勤人数
        /// </summary>
        /// <param name="workingCalendarDefId"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteWorkingCalendarDef(int workingCalendarDefId, int siteId)
        {
            _Service.DeleteWorkingCalendarDef(workingCalendarDefId, siteId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveWorkingSchedule(WorkingCalendarDto entity)
        {
            _Service.SaveWorkingSchedule(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="workingCalendarId"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult ClearLaborSchedule(int workingCalendarId, int siteId)
        {
            _Service.ClearLaborSchedule(workingCalendarId, siteId);
            return ExecResult.Success();
        }

        #endregion
    }
}
