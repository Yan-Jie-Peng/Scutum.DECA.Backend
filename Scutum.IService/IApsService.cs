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

        #region ProdPlan

        List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(QueryCondition queryCondition);

        List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder();

        #endregion

        #region WorkingSchedule

        void SyncCalendar(int year);

        QueryResult<WorkingCalendarDto> GetWorkingCalendar(QueryCondition queryCondition);

        #endregion

    }
}
