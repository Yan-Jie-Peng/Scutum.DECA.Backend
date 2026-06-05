using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// ����ģ��ӿ�
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "ProcessMgmt")]
    public class ProcessMgmtController : ControllerBase
    {
        private readonly IProcessMgmtService _Service;

        public ProcessMgmtController(IProcessMgmtService seivice)
        {
            _Service = seivice;
        }

        #region 枚举

        /// <summary>
        /// 查询ToleranceCtlType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetToleranceCtlTypeList()
        {
            var result = _Service.GetToleranceCtlTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询ProductType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetProductTypeList()
        {
            var result = _Service.GetProductTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询WorkCenterType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetProcedureModelTypeList()
        {
            var result = _Service.GetProcedureModelTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询WorkCenterType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetInOutTypeList()
        {
            var result = _Service.GetInOutTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// <summary>
        /// 查询作业规程状态列表
        /// </summary>
        [HttpPost]
        public ExecResult GetSopStatusList()
        {
            var result = _Service.GetSopStatusList();
            return ExecResult.Success(result);
        }

        #endregion

        #region Bom

        /// <summary>
        /// 创建Bom
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateBom(BomDto entity)
        {
            var result = _Service.CreateBom(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑Bom
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateBom(BomDto entity)
        {
            _Service.UpdateBom(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 审核Bom
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult CheckBom(int id, int userId)
        {
            _Service.CheckBom(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 撤审Bom
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult UnCheckBom(int id, int userId)
        {
            _Service.UnCheckBom(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除Bom
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteBomById(int id)
        {
            _Service.DeleteBomById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询Bom
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetBomById(int id)
        {
            var result = _Service.GetBomById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询Bom列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetBomList(QueryCondition queryCondition)
        {
            var result = _Service.GetBomList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Procedure

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateProcedure(ProcedureDto entity)
        {
            var result = _Service.CreateProcedure(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateProcedure(ProcedureDto entity)
        {
            _Service.UpdateProcedure(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteProcedureById(int id)
        {
            _Service.DeleteProcedureByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetProcedureById(int id)
        {
            var result = _Service.GetProcedureByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetProcedureList(QueryCondition queryCondition)
        {
            var result = _Service.GetProcedureList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region UnitProcedure

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateUnitProcedure(UnitProcedureDto entity)
        {
            var result = _Service.CreateUnitProcedure(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateUnitProcedure(UnitProcedureDto entity)
        {
            _Service.UpdateUnitProcedure(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteUnitProcedureById(int id)
        {
            _Service.DeleteUnitProcedureByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetUnitProcedureById(int id)
        {
            var result = _Service.GetUnitProcedureByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetUnitProcedureList(QueryCondition queryCondition)
        {
            var result = _Service.GetUnitProcedureList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region ProcedureTag

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateProcedureTag(ProcedureTagDto entity)
        {
            var result = _Service.CreateProcedureTag(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateProcedureTag(ProcedureTagDto entity)
        {
            _Service.UpdateProcedureTag(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteProcedureTagById(int id)
        {
            _Service.DeleteProcedureTagByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetProcedureTagById(int id)
        {
            var result = _Service.GetProcedureTagByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetProcedureTagList(QueryCondition queryCondition)
        {
            var result = _Service.GetProcedureTagList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion




        #region Routing

        /// <summary>
        /// 获取工艺路线类型
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetRoutingTypeList()
        {
            var result = _Service.GetRoutingTypeList();
            return ExecResult.Success(result);
        }
        /// <summary>
        /// 获取工艺路线作用范围
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetRoutingScopeList()
        {
            var result = _Service.GetRoutingScopeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取工艺路线状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetRoutingStatusList()
        {
            var result = _Service.GetRoutingStatusList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建工艺路线及工序、工步等完整层级数据
        /// </summary>
        /// <param name="entity">包含工序、工步及各类分配的工艺路线DTO</param>
        /// <returns>新创建的工艺路线Id</returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateRouting(RoutingDto entity)
        {
            var result = _Service.CreateRouting(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新工艺路线及工序、工步等完整层级数据（仅编制状态可修改）
        /// </summary>
        /// <param name="entity">包含工序、工步及各类分配的工艺路线DTO</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateRouting(RoutingDto entity)
        {
            _Service.UpdateRouting(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除工艺路线及全部工序、工步等子数据（仅编制状态可删除）
        /// </summary>
        /// <param name="id">工艺路线Id</param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteRoutingById(int id)
        {
            _Service.DeleteRoutingById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工艺路线审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult CheckRouting(int id, int userId)
        {
            _Service.CheckRouting(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工艺路线撤审
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult UnCheckRouting(int id, int userId)
        {
            _Service.UnCheckRouting(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据id获取工艺路线
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetRoutingById(int id)
        {
            var result = _Service.GetRoutingById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取工艺路线列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetRoutingList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region RoutingOperation

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateRoutingOperation(RoutingOperationDto entity)
        {
            var result = _Service.CreateRoutingOperation(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateRoutingOperation(RoutingOperationDto entity)
        {
            _Service.UpdateRoutingOperation(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteRoutingOperationById(int id)
        {
            _Service.DeleteRoutingOperationById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����Id��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetRoutingOperationById(int id)
        {
            var result = _Service.GetRoutingOperationById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetRoutingOperationList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingOperationList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingOperation(int routingId, List<RoutingOperationDto> entities)
        {
            _Service.SaveRoutingOperation(routingId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region OperationStep

        [HttpPost]
        public ExecResult GetWiTypeList()
        {
            var result = _Service.GetWiTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateOperationStep(OperationStepDto entity)
        {
            var result = _Service.CreateOperationStep(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateOperationStep(OperationStepDto entity)
        {
            _Service.UpdateOperationStep(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteOperationStepById(int id)
        {
            _Service.DeleteOperationStepById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����Id��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetOperationStepById(int id)
        {
            var result = _Service.GetOperationStepById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetOperationStepList(QueryCondition queryCondition)
        {
            var result = _Service.GetOperationStepList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveOperationStep(int operationId, List<OperationStepDto> entities)
        {
            _Service.SaveOperationStep(operationId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region RoutingCenterAsgmt

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity)
        {
            _Service.CreateRoutingCenterAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity)
        {
            _Service.UpdateRoutingCenterAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteRoutingCenterAsgmtById(int id)
        {
            _Service.DeleteRoutingCenterAsgmtById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����Id��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetRoutingCenterAsgmtById(int id)
        {
            var result = _Service.GetRoutingCenterAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetRoutingCenterAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingCenterAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingCenterAsgmt(int operationId, List<RoutingCenterAsgmtDto> entities)
        {
            _Service.SaveRoutingCenterAsgmt(operationId, entities);
            return ExecResult.Success();
        }

        #endregion


        #region RoutingParamAsgmt

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateRoutingParamAsgmt(RoutingParamAsgmtDto entity)
        {
            _Service.CreateRoutingParamAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateRoutingParamAsgmt(RoutingParamAsgmtDto entity)
        {
            _Service.UpdateRoutingParamAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteRoutingParamAsgmtById(int id)
        {
            _Service.DeleteRoutingParamAsgmtById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetRoutingParamAsgmtById(int id)
        {
            var result = _Service.GetRoutingParamAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetRoutingParamAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingParamAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingParamAsgmt(int operationId, List<RoutingParamAsgmtDto> entities)
        {
            _Service.SaveRoutingParamAsgmt(operationId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region RoutingUnitAsgmt

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity)
        {
            _Service.CreateRoutingUnitAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity)
        {
            _Service.UpdateRoutingUnitAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteRoutingUnitAsgmtById(int id)
        {
            _Service.DeleteRoutingUnitAsgmtById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����Id��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetRoutingUnitAsgmtById(int id)
        {
            var result = _Service.GetRoutingUnitAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetRoutingUnitAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingUnitAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingUnitAsgmt(int stepId, List<RoutingUnitAsgmtDto> entities)
        {
            _Service.SaveRoutingUnitAsgmt(stepId, entities);
            return ExecResult.Success();
        }

        #endregion



        #region RoutingToolingAsgmt

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity)
        {
            _Service.CreateRoutingToolingAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity)
        {
            _Service.UpdateRoutingToolingAsgmt(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteRoutingToolingAsgmtById(int id)
        {
            _Service.DeleteRoutingToolingAsgmtById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����Id��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetRoutingToolingAsgmtById(int id)
        {
            var result = _Service.GetRoutingToolingAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetRoutingToolingAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingToolingAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingToolingAsgmt(int stepId, List<RoutingToolingAsgmtDto> entities)
        {
            _Service.SaveRoutingToolingAsgmt(stepId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region Sop

        [HttpPost]
        public ExecResult CreateSop(SopDto entity)
        {
            var result = _Service.CreateSop(entity);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult UpdateSop(SopDto entity)
        {
            _Service.UpdateSop(entity);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult CheckSop(int id, int userId)
        {
            _Service.CheckSop(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult UnCheckSop(int id, int userId)
        {
            _Service.UnCheckSop(id, userId);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult DeleteSopById(int id)
        {
            _Service.DeleteSopById(id);
            return ExecResult.Success();
        }

        [HttpGet]
        public ExecResult GetSopById(int id)
        {
            return ExecResult.Success(_Service.GetSopById(id));
        }

        [HttpPost]
        public ExecResult GetSopList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetSopList(queryCondition));
        }

        #endregion

        #region WorkInstruction

        /// <summary>
        /// ��������
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateWorkInstruction(WorkInstructionDto entity)
        {
            _Service.CreateWorkInstruction(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// �༭����
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateWorkInstruction(WorkInstructionDto entity)
        {
            _Service.UpdateWorkInstruction(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ɾ������
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteWorkInstructionById(int id)
        {
            _Service.DeleteWorkInstructionById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����Id��ȡ����
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult GetWorkInstructionById(int id)
        {
            var result = _Service.GetWorkInstructionById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ����������ȡ����
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetWorkInstructionList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkInstructionList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveWorkInstruction(int sopId, List<WorkInstructionDto> entities)
        {
            _Service.SaveWorkInstruction(sopId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region TuningOrder

        ///// <summary>
        ///// 创建EqTuningOrder
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public ExecResult CreateEqTuningOrder(EqTuningOrderDto entity)
        //{
        //    _Service.CreateEqTuningOrder(entity);
        //    return ExecResult.Success();
        //}

        ///// <summary>
        ///// 编辑EqTuningOrder
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public ExecResult UpdateEqTuningOrder(EqTuningOrderDto entity)
        //{
        //    _Service.UpdateEqTuningOrder(entity);
        //    return ExecResult.Success();
        //}

        ///// <summary>
        ///// 删除EqTuningOrder
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public ExecResult DeleteEqTuningOrderById(int id)
        //{
        //    _Service.DeleteEqTuningOrderByID(id);
        //    return ExecResult.Success();
        //}

        ///// <summary>
        ///// 根据ID查询EqTuningOrder
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public ExecResult GetEqTuningOrderById(int id)
        //{
        //    var result = _Service.GetEqTuningOrderByID(id);
        //    return ExecResult.Success(result);
        //}

        ///// <summary>
        ///// 查询EqTuningOrder列表
        ///// </summary>
        ///// <param name="queryCondition"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public ExecResult GetEqTuningOrderList(QueryCondition queryCondition)
        //{
        //    var result = _Service.GetEqTuningOrderList(queryCondition);
        //    return ExecResult.Success(result);
        //}

        #endregion
    }
}