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
        /// 同步指定工厂、指定年份的标准工作日历（数据源：https://timor.tech/api/holiday）
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="siteId">工厂</param>
        void SyncCalendar(int year, int siteId);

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

        List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(QueryCondition queryCondition);


        List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder();

        #endregion



    }
}
