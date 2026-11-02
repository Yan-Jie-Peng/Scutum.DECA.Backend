using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Erp;
using Scutum.Erp.Models;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 生产订单
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "OrderMgmt")]
    public class OrderMgmtController : ControllerBase
    {
        private readonly IOrderMgmtService _Service;
        private readonly IDigiwinGatewayClient _Erp;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        /// <param name="erp">鼎捷 ERP 网关客户端</param>
        public OrderMgmtController(IOrderMgmtService service, IDigiwinGatewayClient erp)
        {
            _Service = service;
            _Erp = erp;
        }

        [HttpPost]
        public ExecResult<List<EnumEntry<WorkOrderType, int>>> GetWorkOrderTypeList()
        {
            var result = _Service.GetWorkOrderTypeList();
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<EnumEntry<ErpOrderStatus, int>>> GetErpOrderStatusList()
        {
            var result = _Service.GetErpOrderStatusList();
            return ExecResult.Success(result);
        }

        #region MfgOrderType

        /// <summary>
        /// 创建生产订单类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateMfgOrderType(MfgOrderTypeDto entity)
        {
            _Service.CreateMfgOrderType(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 修改生产订单类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateMfgOrderType(MfgOrderTypeDto entity)
        {
            _Service.UpdateMfgOrderType(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除生产订单类型
        /// </summary>
        /// <param name="id">�豸ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteMfgOrderTypeById(int id)
        {
            _Service.DeleteMfgOrderTypeByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询生产订单类型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<MfgOrderTypeDto> GetMfgOrderTypeById(int id)
        {
            var result = _Service.GetMfgOrderTypeByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取生产订单类型列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<MfgOrderTypeDto>> GetMfgOrderTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetMfgOrderTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region MfgOrder

        /// <summary>
        /// 创建生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateMfgOrder(MfgOrderDto entity)
        {
            _Service.CreateMfgOrder(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 修改生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateMfgOrder(MfgOrderDto entity)
        {
            _Service.UpdateMfgOrder(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除生产订单
        /// </summary>
        /// <param name="id">生产订单ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteMfgOrderById(int id)
        {
            _Service.DeleteMfgOrderByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取生产订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<MfgOrderDto> GetMfgOrderById(int id)
        {
            var result = _Service.GetMfgOrderByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取生产订单列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<MfgOrderDto>> GetMfgOrderList(QueryCondition queryCondition)
        {
            var result = _Service.GetMfgOrderList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 审核订单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CheckMfgOrder(int id, int userId)
        {
            _Service.CheckMfgOrder(id, userId);
            return ExecResult.Success();
        }
        /// <summary>
        /// 撤审订单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult UnCheckMfgOrder(int id, int userId)
        {
            _Service.UnCheckMfgOrder(id, userId);
            return ExecResult.Success();
        }
        /// <summary>
        /// 关闭订单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CloseMfgOrder(int id, int userId)
        {
            _Service.CloseMfgOrder(id, userId);
            return ExecResult.Success();
        }
        /// <summary>
        /// 订单完工
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CpltMfgOrder(int id, int userId)
        {
            _Service.CpltMfgOrder(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 为制造订单自动复制同区域下已审核制造订单的工艺路线
        /// </summary>
        [HttpPost]
        public ExecResult AutoCloneRoutingForMfgOrder(int id, int userId)
        {
            _Service.AutoCloneRoutingForMfgOrder(id, userId);
            return ExecResult.Success();
        }

        #endregion

        #region WorkOrder

        /// <summary>
        /// 创建工单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateWorkOrder(WorkOrderDto entity)
        {
            _Service.CreateWorkOrder(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 修改工单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateWorkOrder(WorkOrderDto entity)
        {
            _Service.UpdateWorkOrder(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除工单
        /// </summary>
        /// <param name="id">工单ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteWorkOrderById(int id)
        {
            _Service.DeleteWorkOrderByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单发布
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CheckWorkOrder(int id, int userId)
        {
            _Service.CheckWorkOrder(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单取消发布
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult UnCheckWorkOrder(int id, int userId)
        {
            _Service.UnCheckWorkOrder(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单批量取消发布
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UnCheckWorkOrders(List<int> ids, int userId)
        {
            _Service.UnCheckWorkOrders(ids, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单批量发布
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CheckWorkOrders(List<int> ids, int userId)
        {
            _Service.CheckWorkOrders(ids, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单拆分
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult SplitWorkOrder(List<WorkOrderDto> entities)
        {
            _Service.SplitWorkOrder(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单保存
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult SaveWorkOrder(List<WorkOrderDto> entities)
        {
            _Service.SaveWorkOrder(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单启动
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public ExecResult StartWorkOrder(int id, int userId, string memo = "")
        {
            _Service.StartWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单恢复
        /// </summary>
        [HttpGet]
        public ExecResult ResumeWorkOrder(int id, int userId, string memo = "")
        {
            _Service.ResumeWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单挂起（仅 InProcess 可挂起）
        /// </summary>
        [HttpGet]
        public ExecResult SuspendWorkOrder(int id, int userId, string memo = "")
        {
            _Service.SuspendWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单关闭
        /// </summary>
        [HttpGet]
        public ExecResult CloseWorkOrder(int id, int userId, string memo = "")
        {
            _Service.CloseWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消关闭
        /// </summary>
        [HttpGet]
        public ExecResult UnCloseWorkOrder(int id, int userId, string memo = "")
        {
            _Service.UnCloseWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工单完工
        /// </summary>
        [HttpGet]
        public ExecResult CpltWorkOrder(int id, int userId, string memo = "")
        {
            _Service.CpltWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消完工
        /// </summary>
        [HttpGet]
        public ExecResult UnCpltWorkOrder(int id, int userId, string memo = "")
        {
            _Service.UnCpltWorkOrder(id, userId, memo);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询工单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<WorkOrderDto> GetWorkOrderById(int id)
        {
            var result = _Service.GetWorkOrderByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工单列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<WorkOrderDto>> GetWorkOrderList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkOrderList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据工单查询自动采集的产量
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<WorkOrderAutoCpltDto>> GetWorkOrderAutoCpltQty(List<int> ids)
        {
            var result = _Service.GetWorkOrderAutoCpltQty(ids);
            return ExecResult.Success(result);
        }

        #endregion

        #region WorkCpltOrder

        /// <summary>
        /// 创建完工单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateWorkCpltOrder(WorkCpltOrderDto entity)
        {
            _Service.CreateWorkCpltOrder(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 修改完工单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateWorkCpltOrder(WorkCpltOrderDto entity)
        {
            _Service.UpdateWorkCpltOrder(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除完工单
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteWorkCpltOrderById(int id)
        {
            _Service.DeleteWorkCpltOrderByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 完工单发布
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CheckWorkCpltOrder(int id, int userId)
        {
            _Service.CheckWorkCpltOrder(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 完工单取消发布
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult UnCheckWorkCpltOrder(int id, int userId)
        {
            _Service.UnCheckWorkCpltOrder(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询完工单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<WorkCpltOrderDto> GetWorkCpltOrderById(int id)
        {
            var result = _Service.GetWorkCpltOrderByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询完工单列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<WorkCpltOrderDto>> GetWorkCpltOrderList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkCpltOrderList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region ProdCpltOrder

        [HttpPost]
        public ExecResult<int> CreateProdCpltOrder(ProdCpltOrderDto entity)
        {
            var id = _Service.CreateProdCpltOrder(entity);
            return ExecResult.Success(id);
        }

        [HttpPost]
        public ExecResult<int> UpdateProdCpltOrder(ProdCpltOrderDto entity)
        {
            var id = _Service.UpdateProdCpltOrder(entity);
            return ExecResult.Success(id);
        }

        [HttpGet]
        public ExecResult DeleteProdCpltOrderById(int id)
        {
            _Service.DeleteProdCpltOrderByID(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<bool> VerifyFQCPassed(int id)
        {
            var result = _Service.VerifyFQCPassed(id);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<string> CheckProdCpltOrder(List<int> ids, int userId)
        {
            var erpStockInOrderNo = _Service.CheckProdCpltOrder(ids, userId);
            return ExecResult.Success(erpStockInOrderNo);
        }

        [HttpGet]
        public ExecResult UnCheckProdCpltOrder(int id, int userId)
        {
            _Service.UnCheckProdCpltOrder(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult<ProdCpltOrderDto> GetProdCpltOrderById(int id)
        {
            return ExecResult.Success(_Service.GetProdCpltOrderByID(id));
        }

        [HttpPost]
        public ExecResult<QueryResult<ProdCpltOrderDto>> GetProdCpltOrderList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetProdCpltOrderList(queryCondition));
        }

        #endregion

        #region DownTime
        /// <summary>
        /// DownTime开始
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateDowntimeRcd(WorkCenterDowntimeRcdDto entity)
        {
            _Service.CreateDowntimeRcd(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// DownTime结束
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CloseDowntimeRcd(WorkCenterDowntimeRcdDto entity)
        {
            _Service.CloseDowntimeRcd(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除DownTime记录
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteDowntimeRcdById(int id)
        {
            _Service.DeleteDowntimeRcdById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 查询DownTime记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<WorkCenterDowntimeRcdDto> GetDowntimeRcdById(int id)
        {
            var result = _Service.GetDowntimeRcdById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询DownTime列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<WorkCenterDowntimeRcdDto>> GetDowntimeRcdList(QueryCondition queryCondition)
        {
            var result = _Service.GetDowntimeRcdList(queryCondition);
            return ExecResult.Success(result);
        }


        [HttpPost]
        public ExecResult<List<WorkCenterDowntimeRcdDto>> GetWorkCenterLastestDownTimeRcd(List<QueryFilter> filterCondition)
        {
            var result = _Service.GetWorkCenterLastestDownTimeRcd(filterCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 生产报表

        /// <summary>
        /// 生产达成率明细（已审核 WorkCpltOrder 产量 / 计划量）
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<MfgOrderRateReportDto>> GetMfgAttainmentRateReport(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetMfgAttainmentRateReport(queryCondition));
        }

        /// <summary>
        /// 生产准时率明细（计划时间窗内 WorkCpltOrder 产量 / 计划量）
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<MfgOrderRateReportDto>> GetMfgOnTimeRateReport(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetMfgOnTimeRateReport(queryCondition));
        }

        #endregion

        #region ERP 完工入库

        /// <summary>
        /// 推送完工入库单到鼎捷 ERP（CreateWOStockinDataRequest，单头 + 多明细）。
        /// 返回 ERP 判定结果：Success=true 时 ReturnValue 为 ERP 入库单号(sfu01)；
        /// Success=false 时 Code/Description 为 ERP 返回的拒绝原因。
        /// </summary>
        /// <param name="request">完工入库单据内容（日期 yyyy/MM/dd、数量为数字字符串）。</param>
        /// <param name="cancellationToken"></param>
        [HttpPost]
        public async Task<ExecResult<DigiwinCallResult<string>>> CreateErpWoStockin(CreateWoStockinRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _Erp.CreateWoStockinAsync(request, cancellationToken);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
