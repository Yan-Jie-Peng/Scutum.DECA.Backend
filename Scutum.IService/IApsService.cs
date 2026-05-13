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

        int GenerateProdPlan(ProdPlanDto prodPlanDto);

        void CleanUpProdPlan(int prodPlanId);

        ProdPlanDto GetProdPlanById(int prodPlanId);

        QueryResult<ProdPlanDto> GetProdPlanList(QueryCondition queryCondition);

        List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(QueryCondition queryCondition);

        List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder();

        List<Core.EnumEntry<Core.ApsFactor, int>> GetApsFactorList();

        #endregion

        #region WorkingSchedule

        void SyncCalendar(int year);

        QueryResult<WorkingCalendarDto> GetWorkingCalendar(QueryCondition queryCondition);

        void SaveWorkingCalendarDef(WorkingCalendarDefDto entity);

        QueryResult<WorkingCalendarDefDto> GetWorkingCalendarDef(QueryCondition queryCondition);

        void SaveWorkingSchedule(WorkingCalendarDto entity);

        void ClearLaborSchedule(int workingCalendarId, int siteId);

        void DeleteWorkingCalendarDef(int workingCalendarDefId, int siteId);

        #endregion

    }
}
