using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 物料控制接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MaterialControl")]
    public class MaterialControlController : ControllerBase
    {
        private readonly IMaterialControlService _Service;

        public MaterialControlController(IMaterialControlService service)
        {
            _Service = service;
        }

        #region MaterialReq 物料需求

        /// <summary>
        /// 创建物料需求
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateMaterialReq(MaterialReqDto entity)
        {
            var result = _Service.CreateMaterialReq(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新物料需求
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateMaterialReq(MaterialReqDto entity)
        {
            _Service.UpdateMaterialReq(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除物料需求
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteMaterialReqById(int id)
        {
            _Service.DeleteMaterialReqByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取物料需求
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetMaterialReqById(int id)
        {
            var result = _Service.GetMaterialReqByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取物料需求列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetMaterialReqList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialReqList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region MaterialReqDetail 物料需求明细

        /// <summary>
        /// 创建物料需求明细
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateMaterialReqDetail(MaterialReqDetailDto entity)
        {
            var result = _Service.CreateMaterialReqDetail(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新物料需求明细
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateMaterialReqDetail(MaterialReqDetailDto entity)
        {
            _Service.UpdateMaterialReqDetail(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除物料需求明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteMaterialReqDetailById(int id)
        {
            _Service.DeleteMaterialReqDetailByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取物料需求明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetMaterialReqDetailById(int id)
        {
            var result = _Service.GetMaterialReqDetailByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取物料需求明细列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetMaterialReqDetailList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialReqDetailList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据物料需求ID获取明细列表
        /// </summary>
        /// <param name="materialReqId"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetMaterialReqDetailListByMaterialReqId(int materialReqId)
        {
            var result = _Service.GetMaterialReqDetailListByMaterialReqId(materialReqId);
            return ExecResult.Success(result);
        }

        #endregion

        #region MaterialReqToOsr 物料需求与现场库存记录关联

        /// <summary>
        /// 创建物料需求与现场库存记录关联
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateMaterialReqToOsr(MaterialReqToOsrDto entity)
        {
            var result = _Service.CreateMaterialReqToOsr(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新物料需求与现场库存记录关联
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateMaterialReqToOsr(MaterialReqToOsrDto entity)
        {
            _Service.UpdateMaterialReqToOsr(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除物料需求与现场库存记录关联
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteMaterialReqToOsrById(int id)
        {
            _Service.DeleteMaterialReqToOsrByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取物料需求与现场库存记录关联
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetMaterialReqToOsrById(int id)
        {
            var result = _Service.GetMaterialReqToOsrByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取物料需求与现场库存记录关联列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetMaterialReqToOsrList(QueryCondition queryCondition)
        {
            var result = _Service.GetMaterialReqToOsrList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteCurrentStock 现场当前库存

        /// <summary>
        /// 创建现场当前库存
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateOnsiteCurrentStock(OnsiteCurrentStockDto entity)
        {
            var result = _Service.CreateOnsiteCurrentStock(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新现场当前库存
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateOnsiteCurrentStock(OnsiteCurrentStockDto entity)
        {
            _Service.UpdateOnsiteCurrentStock(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除现场当前库存
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteOnsiteCurrentStockById(int id)
        {
            _Service.DeleteOnsiteCurrentStockByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取现场当前库存
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetOnsiteCurrentStockById(int id)
        {
            var result = _Service.GetOnsiteCurrentStockByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取现场当前库存列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetOnsiteCurrentStockList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteCurrentStockList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteStockRecord 现场库存记录

        /// <summary>
        /// 创建现场库存记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateOnsiteStockRecord(OnsiteStockRecordDto entity)
        {
            var result = _Service.CreateOnsiteStockRecord(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新现场库存记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateOnsiteStockRecord(OnsiteStockRecordDto entity)
        {
            _Service.UpdateOnsiteStockRecord(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除现场库存记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteOnsiteStockRecordById(int id)
        {
            _Service.DeleteOnsiteStockRecordByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取现场库存记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetOnsiteStockRecordById(int id)
        {
            var result = _Service.GetOnsiteStockRecordByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取现场库存记录列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetOnsiteStockRecordList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteStockRecordList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteStorageMateriaDef 现场存储物料定义

        /// <summary>
        /// 创建现场存储物料定义
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity)
        {
            var result = _Service.CreateOnsiteStorageMateriaDef(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新现场存储物料定义
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity)
        {
            _Service.UpdateOnsiteStorageMateriaDef(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除现场存储物料定义
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteOnsiteStorageMateriaDefById(int id)
        {
            _Service.DeleteOnsiteStorageMateriaDefByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取现场存储物料定义
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetOnsiteStorageMateriaDefById(int id)
        {
            var result = _Service.GetOnsiteStorageMateriaDefByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取现场存储物料定义列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetOnsiteStorageMateriaDefList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteStorageMateriaDefList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region OnsiteStorageZone 现场存储区域

        /// <summary>
        /// 创建现场存储区域
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateOnsiteStorageZone(OnsiteStorageZoneDto entity)
        {
            var result = _Service.CreateOnsiteStorageZone(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 更新现场存储区域
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateOnsiteStorageZone(OnsiteStorageZoneDto entity)
        {
            _Service.UpdateOnsiteStorageZone(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID删除现场存储区域
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteOnsiteStorageZoneById(int id)
        {
            _Service.DeleteOnsiteStorageZoneByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取现场存储区域
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetOnsiteStorageZoneById(int id)
        {
            var result = _Service.GetOnsiteStorageZoneByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据条件获取现场存储区域列表
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetOnsiteStorageZoneList(QueryCondition queryCondition)
        {
            var result = _Service.GetOnsiteStorageZoneList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
