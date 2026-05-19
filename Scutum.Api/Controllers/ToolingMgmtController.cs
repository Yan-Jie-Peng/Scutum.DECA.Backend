using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 工装信息接口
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

        #region ToolingType

        /// <summary>
        /// 创建工装类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateToolingType(ToolingTypeDto entity)
        {
            _Service.CreateToolingType(entity);
            return ExecResult.Success();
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
        public ExecResult GetToolingTypeById(int id)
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
        public ExecResult GetToolingTypeList(QueryCondition queryCondition)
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
        public ExecResult CreateTooling(ToolingDto entity)
        {
            _Service.CreateTooling(entity);
            return ExecResult.Success();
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
        public ExecResult GetToolingById(int id)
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
        public ExecResult GetToolingByCode(string code)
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
        public ExecResult GetToolingList(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region ToolingStorageZone

        /// <summary>
        /// 创建工装存储区域关联
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateToolingStorageZone(ToolingStorageZoneDto entity)
        {
            _Service.CreateToolingStorageZone(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 更新工装存储区域关联
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateToolingStorageZone(ToolingStorageZoneDto entity)
        {
            _Service.UpdateToolingStorageZone(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除工装存储区域关联
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteToolingStorageZoneById(int id)
        {
            _Service.DeleteToolingStorageZoneByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取工装存储区域关联
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetToolingStorageZoneById(int id)
        {
            var result = _Service.GetToolingStorageZoneByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取工装存储区域关联列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetToolingStorageZoneList(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingStorageZoneList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region ToolingStockRecord

        /// <summary>
        /// 创建工装库存记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateToolingStockRecord(ToolingStockRecordDto entity)
        {
            _Service.CreateToolingStockRecord(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 更新工装库存记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateToolingStockRecord(ToolingStockRecordDto entity)
        {
            _Service.UpdateToolingStockRecord(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除工装库存记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteToolingStockRecordById(int id)
        {
            _Service.DeleteToolingStockRecordByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取工装库存记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetToolingStockRecordById(int id)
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
        public ExecResult GetToolingStockRecordList(QueryCondition queryCondition)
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
        public ExecResult GetToolingCurrentStock(QueryCondition queryCondition)
        {
            var result = _Service.GetToolingCurrentStock(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
