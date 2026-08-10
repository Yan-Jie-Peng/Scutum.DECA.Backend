using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "ProcessMgmt")]
    public class ProcessMgmtController : ControllerBase
    {
        private readonly IProcessMgmtService _Service;

        public ProcessMgmtController(IProcessMgmtService service)
        {
            _Service = service;
        }

        #region Bom

        /// <summary>
        /// 查询ToleranceCtlType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EnumEntry<ToleranceCtlType, int>>> GetToleranceCtlTypeList()
        {
            var result = _Service.GetToleranceCtlTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询ProductType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EnumEntry<ProductType, int>>> GetProductTypeList()
        {
            var result = _Service.GetProductTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建Bom
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<int> CreateBom(BomDto entity)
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
        /// 发布Bom
        /// </summary>
        [HttpGet]
        public ExecResult ReleaseBom(int id, int userId)
        {
            _Service.ReleaseBom(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消发布Bom
        /// </summary>
        [HttpGet]
        public ExecResult UnReleaseBom(int id, int userId)
        {
            _Service.UnReleaseBom(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 废止Bom
        /// </summary>
        [HttpGet]
        public ExecResult ObsoleteBom(int id, int userId)
        {
            _Service.ObsoleteBom(id, userId);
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
        public ExecResult<BomDto> GetBomById(int id)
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
        public ExecResult<QueryResult<BomDto>> GetBomList(QueryCondition queryCondition)
        {
            var result = _Service.GetBomList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Sop

        /// <summary>
        /// 查询作业规程状态列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<SopStatus, int>>> GetSopStatusList()
        {
            var result = _Service.GetSopStatusList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建作业规程
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreateSop(SopDto entity)
        {
            var result = _Service.CreateSop(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑作业规程
        /// </summary>
        [HttpPost]
        public ExecResult UpdateSop(SopDto entity)
        {
            _Service.UpdateSop(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 审核作业规程
        /// </summary>
        [HttpGet]
        public ExecResult CheckSop(int id, int userId)
        {
            _Service.CheckSop(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 撤审作业规程
        /// </summary>
        [HttpGet]
        public ExecResult UnCheckSop(int id, int userId)
        {
            _Service.UnCheckSop(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 发布作业规程
        /// </summary>
        [HttpGet]
        public ExecResult ReleaseSop(int id, int userId)
        {
            _Service.ReleaseSop(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消发布作业规程
        /// </summary>
        [HttpGet]
        public ExecResult UnReleaseSop(int id, int userId)
        {
            _Service.UnReleaseSop(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 废止作业规程
        /// </summary>
        [HttpGet]
        public ExecResult ObsoleteSop(int id, int userId)
        {
            _Service.ObsoleteSop(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除作业规程
        /// </summary>
        [HttpGet]
        public ExecResult DeleteSopById(int id)
        {
            _Service.DeleteSopById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据Id获取作业规程
        /// </summary>
        [HttpGet]
        public ExecResult<SopDto> GetSopById(int id)
        {
            return ExecResult.Success(_Service.GetSopById(id));
        }

        /// <summary>
        /// 查询作业规程列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<SopDto>> GetSopList(QueryCondition queryCondition)
        {
            return ExecResult.Success(_Service.GetSopList(queryCondition));
        }

        #endregion

        #region Routing

        /// <summary>
        /// 获取工艺路线类型
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EnumEntry<RoutingType, int>>> GetRoutingTypeList()
        {
            var result = _Service.GetRoutingTypeList();
            return ExecResult.Success(result);
        }
        /// <summary>
        /// 获取工艺路线作用范围
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EnumEntry<RoutingScope, int>>> GetRoutingScopeList()
        {
            var result = _Service.GetRoutingScopeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取工艺路线状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EnumEntry<RoutingStatus, int>>> GetRoutingStatusList()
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
        public ExecResult<int> CreateRouting(RoutingDto entity)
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
        /// 发布工艺路线
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult ReleaseRouting(int id, int userId)
        {
            _Service.ReleaseRouting(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消发布工艺路线
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult UnReleaseRouting(int id, int userId)
        {
            _Service.UnReleaseRouting(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 废止工艺路线
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult ObsoleteRouting(int id, int userId)
        {
            _Service.ObsoleteRouting(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据id获取工艺路线
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<RoutingDto> GetRoutingById(int id)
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
        public ExecResult<QueryResult<RoutingDto>> GetRoutingList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 批量导入工艺路线工序（逐行返回导入结果）
        /// </summary>
        /// <param name="request">导入请求，包含操作人及行数据</param>
        /// <returns>与请求行数一致的结果列表及汇总</returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<RoutingImportBatchResultDto> ImportRoutingRows(RoutingImportRequestDto request)
        {
            var result = _Service.ImportRoutingRows(request);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据车间已有生产计划导出没有工艺路线的产品清单
        /// </summary>
        /// <param name="areaId"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<List<RoutingImportRowDto>> ExportNoRoutingProduct(int areaId)
        {
            var result = _Service.ExportNoRoutingProduct(areaId);
            return ExecResult.Success(result);
        }

        #region RoutingOperation

        /// <summary>
        /// 创建工序
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<int> CreateRoutingOperation(RoutingOperationDto entity)
        {
            var result = _Service.CreateRoutingOperation(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑工序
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
        /// 删除工序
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
        /// 根据Id获取工序
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<RoutingOperationDto> GetRoutingOperationById(int id)
        {
            var result = _Service.GetRoutingOperationById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工序列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<RoutingOperationDto>> GetRoutingOperationList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingOperationList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工艺路线工序列表
        /// </summary>
        /// <param name="routingId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingOperation(int routingId, List<RoutingOperationDto> entities)
        {
            _Service.SaveRoutingOperation(routingId, entities);
            return ExecResult.Success();
        }

        #endregion

        #region OperationStep

        /// <summary>
        /// 查询作业指导类型列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<EnumEntry<WiType, int>>> GetWiTypeList()
        {
            var result = _Service.GetWiTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建工步
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<int> CreateOperationStep(OperationStepDto entity)
        {
            var result = _Service.CreateOperationStep(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑工步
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
        /// 删除工步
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
        /// 根据Id获取工步
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<OperationStepDto> GetOperationStepById(int id)
        {
            var result = _Service.GetOperationStepById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工步列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<OperationStepDto>> GetOperationStepList(QueryCondition queryCondition)
        {
            var result = _Service.GetOperationStepList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工序工步列表
        /// </summary>
        /// <param name="operationId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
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
        /// 创建工作中心指定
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
        /// 编辑工作中心指定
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
        /// 删除工作中心指定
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
        /// 根据Id获取工作中心指定
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<RoutingCenterAsgmtDto> GetRoutingCenterAsgmtById(int id)
        {
            var result = _Service.GetRoutingCenterAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工作中心指定列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<RoutingCenterAsgmtDto>> GetRoutingCenterAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingCenterAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工序工作中心指定列表
        /// </summary>
        /// <param name="operationId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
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
        /// 创建工艺参数指定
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
        /// 编辑工艺参数指定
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
        /// 删除工艺参数指定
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
        /// 根据Id获取工艺参数指定
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<RoutingParamAsgmtDto> GetRoutingParamAsgmtById(int id)
        {
            var result = _Service.GetRoutingParamAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工艺参数指定列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<RoutingParamAsgmtDto>> GetRoutingParamAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingParamAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工序工艺参数指定列表
        /// </summary>
        /// <param name="operationId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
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
        /// 创建工作单元指定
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
        /// 编辑工作单元指定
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
        /// 删除工作单元指定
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
        /// 根据Id获取工作单元指定
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<RoutingUnitAsgmtDto> GetRoutingUnitAsgmtById(int id)
        {
            var result = _Service.GetRoutingUnitAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询工作单元指定列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<RoutingUnitAsgmtDto>> GetRoutingUnitAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingUnitAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工步工作单元指定列表
        /// </summary>
        /// <param name="stepId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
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
        /// 创建加工工具指定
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
        /// 编辑加工工具指定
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
        /// 删除加工工具指定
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
        /// 根据Id获取加工工具指定
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<RoutingToolingAsgmtDto> GetRoutingToolingAsgmtById(int id)
        {
            var result = _Service.GetRoutingToolingAsgmtById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询加工工具指定列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<RoutingToolingAsgmtDto>> GetRoutingToolingAsgmtList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoutingToolingAsgmtList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存工步加工工具指定列表
        /// </summary>
        /// <param name="stepId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult SaveRoutingToolingAsgmt(int stepId, List<RoutingToolingAsgmtDto> entities)
        {
            _Service.SaveRoutingToolingAsgmt(stepId, entities);
            return ExecResult.Success();
        }

        #endregion

        #endregion
    }
}
