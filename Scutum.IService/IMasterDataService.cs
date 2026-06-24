using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 主数据服务
    /// </summary>
    public interface IMasterDataService
    {
        #region InventoryClass

        void CreateInventoryClass(InventoryClassDto entity);

        void UpdateInventoryClass(InventoryClassDto entity);

        void DeleteInventoryClassByID(int id);

        InventoryClassDto GetInventoryClassByID(int id);

        QueryResult<InventoryClassDto> GetInventoryClassList(QueryCondition queryCondition);

        #endregion

        #region Inventory

        QueryResult<InventoryTypeDto> GetInventoryTypeList(QueryCondition queryCondition);

        void CreateInventoryList(List<InventoryDto> entities);

        void CreateInventory(InventoryDto entity);

        void UpdateInventory(InventoryDto entity);

        void DeleteInventoryByID(int id);

        InventoryDto GetInventoryByID(int id);

        QueryResult<InventoryDto> GetInventoryList(QueryCondition queryCondition);

        #endregion

        #region UnitGroup

        void CreateUnitGroup(UnitGroupDto entity);

        void UpdateUnitGroup(UnitGroupDto entity);

        void DeleteUnitGroupByID(int id);

        UnitGroupDto GetUnitGroupByID(int id);

        QueryResult<UnitGroupDto> GetUnitGroupList(QueryCondition queryCondition);

        #endregion

        #region Unit

        void CreateUnitList(List<UnitDto> entities);

        void CreateUnit(UnitDto entity);

        void UpdateUnit(UnitDto entity);

        void DeleteUnitByID(int id);

        UnitDto GetUnitByID(int id);

        QueryResult<UnitDto> GetUnitList(QueryCondition queryCondition);

        #endregion

        #region Supplier

        void CreateSupplier(SupplierDto entity);

        void UpdateSupplier(SupplierDto entity);

        void DeleteSupplierByID(int id);

        SupplierDto GetSupplierByID(int id);

        QueryResult<SupplierDto> GetSupplierList(QueryCondition queryCondition);

        #endregion

        #region WorkShift

        void CreateWorkShift(WorkShiftDto entity);

        void UpdateWorkShift(WorkShiftDto entity);

        void DeleteWorkShiftByID(int id);

        WorkShiftDto GetWorkShiftByID(int id);

        QueryResult<WorkShiftDto> GetWorkShiftList(QueryCondition queryCondition);

        #endregion

        #region Customer

        void CreateCustomer(CustomerDto entity);

        void UpdateCustomer(CustomerDto entity);

        void DeleteCustomerByID(int id);

        CustomerDto GetCustomerByID(int id);

        QueryResult<CustomerDto> GetCustomerList(QueryCondition queryCondition);

        #endregion

        #region WorkGroup

        void CreateWorkGroup(WorkGroupDto entity);

        void UpdateWorkGroup(WorkGroupDto entity);

        void DeleteWorkGroupByID(int id);

        WorkGroupDto GetWorkGroupByID(int id);

        QueryResult<WorkGroupDto> GetWorkGroupList(QueryCondition queryCondition);

        #endregion

        #region Employee

        List<EnumEntry<EmpStatus, int>> GetEmpStatusList();

        List<EnumEntry<EmpContractType, int>> GetEmpContractTypeList();

        List<EnumEntry<WorkOrderType, int>> GetWorkOrderTypeList();

        void CreateEmployee(EmployeeDto entity);

        void UpdateEmployee(EmployeeDto entity);

        void DeleteEmployeeByID(int id);

        EmployeeDto GetEmployeeByID(int id);

        QueryResult<EmployeeDto> GetEmployeeList(QueryCondition queryCondition);

        #endregion

        #region Department

        void CreateDepartment(DepartmentDto entity);

        void UpdateDepartment(DepartmentDto entity);

        void DeleteDepartmentByID(int id);

        DepartmentDto GetDepartmentByID(int id);

        QueryResult<DepartmentDto> GetDepartmentList(QueryCondition queryCondition);

        #endregion


    }
}
