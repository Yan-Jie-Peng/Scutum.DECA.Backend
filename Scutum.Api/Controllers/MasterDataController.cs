using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// InventoryClass、Inventory、InventoryType接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "MasterData")]
    public class MasterDataController : ControllerBase
    {
        private readonly IMasterDataService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public MasterDataController(IMasterDataService service)
        {
            _Service = service;
        }

        #region InventoryClass

        /// <summary>
        /// 创建存货分类
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateInventoryClass(InventoryClassDto entity)
        {
            _Service.CreateInventoryClass(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑存货分类
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateInventoryClass(InventoryClassDto entity)
        {
            _Service.UpdateInventoryClass(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除存货分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteInventoryClassById(int id)
        {
            _Service.DeleteInventoryClassByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询存货分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<InventoryClassDto> GetInventoryClassById(int id)
        {
            var result = _Service.GetInventoryClassByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询存货分类列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<InventoryClassDto>> GetInventoryClassList(QueryCondition queryCondition)
        {
            var result = _Service.GetInventoryClassList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Inventory

        /// <summary>
        /// 查询存货类型列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<InventoryTypeDto>> GetInventoryTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetInventoryTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult CreateInventoryList(List<InventoryDto> entities)
        {
            _Service.CreateInventoryList(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// 创建存货
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateInventory(InventoryDto entity)
        {
            _Service.CreateInventory(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑存货
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateInventory(InventoryDto entity)
        {
            _Service.UpdateInventory(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除存货
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteInventoryById(int id)
        {
            _Service.DeleteInventoryByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询存货
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<InventoryDto> GetInventoryById(int id)
        {
            var result = _Service.GetInventoryByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询存货列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<InventoryDto>> GetInventoryList(QueryCondition queryCondition)
        {
            var result = _Service.GetInventoryList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region UnitGroup

        /// <summary>
        /// 创建单位组以及单位组下的单位
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateGroup(UnitGroupDto entity)
        {
            _Service.CreateUnitGroup(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑单位组以及单位组下的单位
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateGroup(UnitGroupDto entity)
        {
            _Service.UpdateUnitGroup(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除单位组以及单位组下的单位
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteGroupById(int id)
        {
            _Service.DeleteUnitGroupByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询单位组信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<UnitGroupDto> GetUnitGroupById(int id)
        {
            var result = _Service.GetUnitGroupByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询单位组信息列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<UnitGroupDto>> GetUnitGroupList(QueryCondition queryCondition)
        {
            var result = _Service.GetUnitGroupList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Unit

        [HttpPost]
        public ExecResult CreateUnitList(List<UnitDto> entities)
        {
            _Service.CreateUnitList(entities);
            return ExecResult.Success();
        }

        /// <summary>
        /// 创建单位
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateUnit(UnitDto entity)
        {
            _Service.CreateUnit(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑单位
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateUnit(UnitDto entity)
        {
            _Service.UpdateUnit(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除单位
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteUnitById(int id)
        {
            _Service.DeleteUnitByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询单位
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<UnitDto> GetUnitById(int id)
        {
            var result = _Service.GetUnitByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询单位列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<UnitDto>> GetUnitList(QueryCondition queryCondition)
        {
            var result = _Service.GetUnitList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Supplier

        /// <summary>
        /// 创建供应商
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateSupplier(SupplierDto entity)
        {
            _Service.CreateSupplier(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑供应商
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateSupplier(SupplierDto entity)
        {
            _Service.UpdateSupplier(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除供应商
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteSupplierById(int id)
        {
            _Service.DeleteSupplierByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询供应商
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<SupplierDto> GetSupplierById(int id)
        {
            var result = _Service.GetSupplierByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询供应商列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SupplierDto>> GetSupplierList(QueryCondition queryCondition)
        {
            var result = _Service.GetSupplierList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region WorkShift

        /// <summary>
        /// 创建班次
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateWorkShift(WorkShiftDto entity)
        {
            _Service.CreateWorkShift(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑班次
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateWorkShift(WorkShiftDto entity)
        {
            _Service.UpdateWorkShift(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除班次
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteWorkShiftById(int id)
        {
            _Service.DeleteWorkShiftByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询班次
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<WorkShiftDto> GetWorkShiftById(int id)
        {
            var result = _Service.GetWorkShiftByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询班次列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<WorkShiftDto>> GetWorkShiftList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkShiftList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Customer

        /// <summary>
        /// 创建客户
        /// </summary>
        [HttpPost]
        public ExecResult CreateCustomer(CustomerDto entity)
        {
            _Service.CreateCustomer(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑客户
        /// </summary>
        [HttpPost]
        public ExecResult UpdateCustomer(CustomerDto entity)
        {
            _Service.UpdateCustomer(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除客户
        /// </summary>
        [HttpGet]
        public ExecResult DeleteCustomerById(int id)
        {
            _Service.DeleteCustomerByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询客户
        /// </summary>
        [HttpGet]
        public ExecResult<CustomerDto> GetCustomerById(int id)
        {
            var result = _Service.GetCustomerByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询客户列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<CustomerDto>> GetCustomerList(QueryCondition queryCondition)
        {
            var result = _Service.GetCustomerList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region WorkGroup

        /// <summary>
        /// 创建班组
        /// </summary>
        [HttpPost]
        public ExecResult CreateWorkGroup(WorkGroupDto entity)
        {
            _Service.CreateWorkGroup(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑班组
        /// </summary>
        [HttpPost]
        public ExecResult UpdateWorkGroup(WorkGroupDto entity)
        {
            _Service.UpdateWorkGroup(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除班组
        /// </summary>
        [HttpGet]
        public ExecResult DeleteWorkGroupById(int id)
        {
            _Service.DeleteWorkGroupByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询班组
        /// </summary>
        [HttpGet]
        public ExecResult<WorkGroupDto> GetWorkGroupById(int id)
        {
            var result = _Service.GetWorkGroupByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询班组列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<WorkGroupDto>> GetWorkGroupList(QueryCondition queryCondition)
        {
            var result = _Service.GetWorkGroupList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Employee

        /// <summary>
        /// 查询人员在职状态列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<EmpStatus, int>>> GetEmpStatusList()
        {
            return ExecResult.Success(_Service.GetEmpStatusList());
        }

        /// <summary>
        /// 查询人员合同类型列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<EmpContractType, int>>> GetEmpContractTypeList()
        {
            return ExecResult.Success(_Service.GetEmpContractTypeList());
        }

        /// <summary>
        /// 查询工单类型列表
        /// </summary>
        [HttpPost]
        public ExecResult<List<EnumEntry<WorkOrderType, int>>> GetWorkOrderTypeList()
        {
            return ExecResult.Success(_Service.GetWorkOrderTypeList());
        }

        /// <summary>
        /// 创建人员
        /// </summary>
        [HttpPost]
        public ExecResult CreateEmployee(EmployeeDto entity)
        {
            _Service.CreateEmployee(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑人员
        /// </summary>
        [HttpPost]
        public ExecResult UpdateEmployee(EmployeeDto entity)
        {
            _Service.UpdateEmployee(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除人员（软删除，标记为离职）
        /// </summary>
        [HttpGet]
        public ExecResult DeleteEmployeeById(int id)
        {
            _Service.DeleteEmployeeByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询人员
        /// </summary>
        [HttpGet]
        public ExecResult<EmployeeDto> GetEmployeeById(int id)
        {
            var result = _Service.GetEmployeeByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询人员列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<EmployeeDto>> GetEmployeeList(QueryCondition queryCondition)
        {
            var result = _Service.GetEmployeeList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Department

        /// <summary>
        /// 创建部门
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreateDepartment(DepartmentDto entity)
        {
            var deptId = _Service.CreateDepartment(entity);
            return ExecResult.Success(deptId);
        }

        /// <summary>
        /// 编辑部门
        /// </summary>
        [HttpPost]
        public ExecResult UpdateDepartment(DepartmentDto entity)
        {
            _Service.UpdateDepartment(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除部门
        /// </summary>
        [HttpGet]
        public ExecResult DeleteDepartmentById(int id)
        {
            _Service.DeleteDepartmentByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询部门
        /// </summary>
        [HttpGet]
        public ExecResult<DepartmentDto> GetDepartmentById(int id)
        {
            var result = _Service.GetDepartmentByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询部门列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<DepartmentDto>> GetDepartmentList(QueryCondition queryCondition)
        {
            var result = _Service.GetDepartmentList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
