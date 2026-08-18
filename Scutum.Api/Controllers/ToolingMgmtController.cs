using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 工装管理接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "ToolingMgmt")]
    public class ToolingMgmtController : ControllerBase
    {
        private readonly IToolingMgmtService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public ToolingMgmtController(IToolingMgmtService service)
        {
            _Service = service;
        }

        #region 枚举

        /// <summary>
        /// 查询工装库存业务类型列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<ToolingStockBizType, int>>> GetToolingStockBizTypeList()
        {
            return ExecResult.Success(_Service.GetToolingStockBizTypeList());
        }

        /// <summary>
        /// 查询工装上下模类型列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<ToolingSetupType, int>>> GetToolingSetupTypeList()
        {
            return ExecResult.Success(_Service.GetToolingSetupTypeList());
        }

        /// <summary>
        /// 查询注塑模具类型列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<InjectionMoldType, int>>> GetInjectionMoldTypeList()
        {
            return ExecResult.Success(_Service.GetInjectionMoldTypeList());
        }

        #endregion

        #region ToolingType

        /// <summary>
        /// 创建工装类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<int> CreateToolingType(ToolingTypeDto entity)
        {
            var id = _Service.CreateToolingType(entity);
            return ExecResult.Success(id);
        }

        /// <summary>
        /// 更新工装类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateToolingType(ToolingTypeDto entity)
        {
            _Service.UpdateToolingType(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除工装类型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteToolingTypeById(int id)
        {
            _Service.DeleteToolingTypeByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取工装类型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<ToolingTypeDto> GetToolingTypeById(int id)
        {
            var result = _Service.GetToolingTypeByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取工装类型列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<ToolingTypeDto>> GetToolingTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Tooling

        [HttpPost]
        public ExecResult CreateToolingList(List<ToolingDto> entities)
        {
            _Service.CreateToolingList(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// 创建工装
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<int> CreateTooling(ToolingDto entity)
        {
            var id = _Service.CreateTooling(entity);
            return ExecResult.Success(id);
        }

        /// <summary>
        /// 更新工装
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateTooling(ToolingDto entity)
        {
            _Service.UpdateTooling(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除工装
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteToolingById(int id)
        {
            _Service.DeleteToolingByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取工装
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<ToolingDto> GetToolingById(int id)
        {
            var result = _Service.GetToolingByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据编号获取工装
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<ToolingDto> GetToolingByCode(string code)
        {
            var result = _Service.GetToolingByCode(code);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取工装列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<ToolingDto>> GetToolingList(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region ToolingSetupRecord

        /// <summary>
        /// 开始工装上下模
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<int> StartToolingSetup(ToolingSetupRecordDto entity)
        {
            var id = _Service.StartToolingSetup(entity);
            return ExecResult.Success(id);
        }

        /// <summary>
        /// 结束工装上下模
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult EndToolingSetup(int id, int userId)
        {
            _Service.EndToolingSetup(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取工装上下模记录
        /// </summary>
        [HttpGet]
        public ExecResult<ToolingSetupRecordDto> GetToolingSetupRecordById(int id)
        {
            var result = _Service.GetToolingSetupRecordByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取工装上下模记录列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<ToolingSetupRecordDto>> GetToolingSetupRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingSetupRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region 工装仓储

        /// <summary>
        /// 工装入库
        /// </summary>
        [HttpPost]
        public ExecResult InboundTooling(ToolingStockRecordDto entity)
        {
            _Service.InboundTooling(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 工装出库
        /// </summary>
        [HttpPost]
        public ExecResult OutboundTooling(ToolingStockRecordDto entity)
        {
            _Service.OutboundTooling(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取工装库存记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<ToolingStockRecordDto> GetToolingStockRecordById(int id)
        {
            var result = _Service.GetToolingStockRecordByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取工装库存记录列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<ToolingStockRecordDto>> GetToolingStockRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingStockRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取工装当前库存列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<ToolingCurrentStockDto>> GetToolingCurrentStock(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingCurrentStock(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
