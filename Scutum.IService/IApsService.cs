using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 计划排程服务：排产排程
    /// </summary>
    public interface IApsService
    {
        #region WorkingSchedule

        /// <summary>
        /// 同步指定工厂、指定部门、指定年份的标准工作日历（数据源：https://timor.tech/api/holiday）
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="siteId">工厂</param>
        /// <param name="deptId">部门</param>
        void SyncCalendar(int year, int siteId, int deptId);

        /// <summary>
        /// 获取工作日历
        /// </summary>
        /// <param name="queryCondition">查询条件</param>
        /// <returns></returns>
        QueryResult<WorkingCalendarDto> GetWorkingCalendar(QueryCondition queryCondition);

        /// <summary>
        /// 单独设置工作日历
        /// </summary>
        /// <param name="dto"></param>
        void SetWorkingCalendar(WorkingCalendarDto dto);

        #endregion


        #region ProdPlan

        List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(string queryString);

        List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder(string mqueryString);

        /// <summary>
        /// 将指定工单取消排产：Suspended 时失效工作中心分配，Scheduled 时删除分配记录，状态回退为 Created。
        /// </summary>
        void SetUnscheduledWorkOrder(List<int> workOrderIds);

        /// <summary>
        /// 批量排产制造订单：更新计划时间、按工序拆单并绑定工作中心，工单直接下达（Scheduled）；不修改制造订单状态。
        /// </summary>
        /// <returns>本次新建的工单 Id 列表</returns>
        List<int> ScheduleMfgOrderList(List<MfgOrderUnscheduledDto> entities);

        /// <summary>
        /// 批量排产工单：绑定工作中心、更新计划时间并下达（Scheduled）。
        /// </summary>
        void ScheduleWorkOrderList(List<WorkOrderUnscheduledDto> entities);

        #endregion



    }
}
