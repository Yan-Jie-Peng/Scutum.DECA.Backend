using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;

namespace Scutum.IService
{
    /// <summary>
    /// 订单管理服务：订单的维护（创建、修改、删除）及资源分配；工单的维护（创建、修改、删除）、调度、完工及资源分配等等
    /// </summary>
    public interface IOrderMgmtService
    {
        #region 枚举
        List<Core.EnumEntry<Core.WorkOrderType, int>> GetWorkOrderTypeList();
        List<Core.EnumEntry<Core.ErpOrderStatus, int>> GetErpOrderStatusList();

        #endregion

        #region MfgOrderType

        void CreateMfgOrderType(MfgOrderTypeDto entity);

        void UpdateMfgOrderType(MfgOrderTypeDto entity);

        void DeleteMfgOrderTypeByID(int id);

        MfgOrderTypeDto GetMfgOrderTypeByID(int id);

        QueryResult<MfgOrderTypeDto> GetMfgOrderTypeList(QueryCondition queryCondition);

        #endregion

        #region MfgOrder

        void CreateMfgOrder(MfgOrderDto entity);

        void UpdateMfgOrder(MfgOrderDto entity);

        void DeleteMfgOrderByID(int id);

        void CheckMfgOrder(int id, int userId);

        void UnCheckMfgOrder(int id, int userId);

        void CloseMfgOrder(int id, int userId);

        void CpltMfgOrder(int id, int userId);

        /// <summary>
        /// 为制造订单自动复制一个同Area下制造订单的Routing
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        void AutoCloneRoutingForMfgOrder(int id, int userId);

        MfgOrderDto GetMfgOrderByID(int id);

        QueryResult<MfgOrderDto> GetMfgOrderList(QueryCondition queryCondition);

        #endregion

        #region WorkOrder

        void CreateWorkOrder(WorkOrderDto entity);

        void UpdateWorkOrder(WorkOrderDto entity);

        void DeleteWorkOrderByID(int id);

        void CheckWorkOrder(int id, int userId);

        void UnCheckWorkOrder(int id, int userId);

        void CheckWorkOrders(List<int> id, int userId);

        void UnCheckWorkOrders(List<int> id, int userId);

        void SplitWorkOrder(List<WorkOrderDto> entities);

        void SaveWorkOrder(List<WorkOrderDto> entities);

        void StartWorkOrder(int id, int userId, string memo = "");

        void ResumeWorkOrder(int id, int userId, string memo = "");

        void CloseWorkOrder(int id, int userId, string memo = "");

        void CpltWorkOrder(int id, int userId, string memo = "");

        void UnCloseWorkOrder(int id, int userId, string memo = "");

        void UnCpltWorkOrder(int id, int userId, string memo = "");

        void SuspendWorkOrder(int id, int userId, string memo = "");

        WorkOrderDto GetWorkOrderByID(int id);

        QueryResult<WorkOrderDto> GetWorkOrderList(QueryCondition queryCondition);
        List<WorkOrderAutoCpltDto> GetWorkOrderAutoCpltQty(List<int> ids);

        #endregion

        #region WorkCpltOrder 报工

        void CreateWorkCpltOrder(WorkCpltOrderDto entity);

        void UpdateWorkCpltOrder(WorkCpltOrderDto entity);

        void DeleteWorkCpltOrderByID(int id);

        void CheckWorkCpltOrder(int id, int userId);

        void UnCheckWorkCpltOrder(int id, int userId);

        WorkCpltOrderDto GetWorkCpltOrderByID(int id);

        QueryResult<WorkCpltOrderDto> GetWorkCpltOrderList(QueryCondition queryCondition);

        #endregion

        #region ProdCpltOrder 完工

        int CreateProdCpltOrder(ProdCpltOrderDto entity);

        int UpdateProdCpltOrder(ProdCpltOrderDto entity);

        void DeleteProdCpltOrderByID(int id);

        bool VerifyFQCPassed(int id);

        string CheckProdCpltOrder(List<int> ids, int userId);

        void UnCheckProdCpltOrder(int id, int userId);

        ProdCpltOrderDto GetProdCpltOrderByID(int id);

        QueryResult<ProdCpltOrderDto> GetProdCpltOrderList(QueryCondition queryCondition);

        #endregion

        #region DownTime
        void CreateDowntimeRcd(WorkCenterDowntimeRcdDto entity);
        void CloseDowntimeRcd(WorkCenterDowntimeRcdDto entity);
        void DeleteDowntimeRcdById(int id);
        WorkCenterDowntimeRcdDto GetDowntimeRcdById(int id);
        QueryResult<WorkCenterDowntimeRcdDto> GetDowntimeRcdList(QueryCondition queryCondition);
        List<WorkCenterDowntimeRcdDto> GetWorkCenterLastestDownTimeRcd(List<QueryFilter> filterCondition);
        #endregion

        #region 生产报表

        /// <summary>
        /// 生产达成率明细（已审核 WorkCpltOrder 产量 / 计划量）
        /// </summary>
        QueryResult<MfgOrderRateReportDto> GetMfgAttainmentRateReport(QueryCondition queryCondition);

        /// <summary>
        /// 生产准时率明细（计划时间窗内 WorkCpltOrder 产量 / 计划量）
        /// </summary>
        QueryResult<MfgOrderRateReportDto> GetMfgOnTimeRateReport(QueryCondition queryCondition);

        #endregion

    }
}
