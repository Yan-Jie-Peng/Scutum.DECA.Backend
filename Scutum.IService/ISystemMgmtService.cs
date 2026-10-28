using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 系统管理：用户、角色、权限、菜单、多语言、授权、系统初始化等
    /// 跟SystemService的划分在于System关注的是运行环境，指代的是系统运行的这台机器，SystemMgmt关注的是系统本身
    /// </summary>
    public interface ISystemMgmtService
    {
        #region User

        int CreateUser(UserDto entity);

        void UpdateUser(UserDto entity);

        void DeleteUserById(int userId);

        void DisableUser(int userId);

        void EnableUser(int userId);

        UserDto GetUserById(int userId);

        UserDto GetUserByCode(string userCode);

        QueryResult<UserDto> GetUserList(QueryCondition queryCondition);

        UserLoginDto Login(string userCode, string password);

        void ChangePassword(int userId, string oldPwd, string newPwd);

        void ResetPassword(int userId, string defaultPwd);

        #endregion

        #region Role

        int CreateRole(RoleDto entity);

        void UpdateRole(RoleDto entity);

        void DeleteRoleByID(int id);

        RoleDto GetRoleByID(int id);

        QueryResult<RoleDto> GetRoleList(QueryCondition queryCondition);

        #endregion

        #region Acl

        /// <summary>
        /// 获取所有系统访问者，包括用户和角色
        /// </summary>
        /// <returns>访问者列表</returns>
        IList<VisitorDto> GetVisitors();

        /// <summary>
        /// 设置访问者权限
        /// </summary>
        /// <param name="visitorType">访问类型</param>
        /// <param name="visitorId">访问ID</param>
        /// <param name="rights">权限集合</param>
        void SetSystemFunctionPermission(string visitorType, int visitorID, List<AclDto> rights);

        /// <summary>
        /// 获得访问者权限
        /// </summary>
        /// <param name="visitorType">访问类型</param>
        /// <param name="visitorId">访问ID</param>
        /// <returns>权限列表</returns>
        IList<AclSystemFunctionDto> GetSystemFunctionPermission(string visitorType, int visitorID);

        void SetDataPermission(List<RoleDataRightDto> rights, int roleId);

        IList<RoleDataRightDto> GetDataPermissionByRoleId(int roleId);

        IList<RoleDataRightDto> GetDataPermissionByUserId(int userId);

        #endregion

        #region SystemSetting

        void SetSystemSetting(SystemSettingDto entity);

        SystemSettingDto GetSystemSettingByID(int id);

        QueryResult<SystemSettingDto> GetSystemSettingList(QueryCondition queryCondition);

        #endregion

        #region SystemDictionary

        IList<SystemDictionaryDto> GetDictionaryByEnumType(string type);

        List<Core.EnumEntry<Core.ValueType, int>> GetValueTypeList();

        List<Core.EnumEntry<Core.RwType, int>> GetRwTypeList();
        List<Core.EnumEntry<Core.DataScopeType, int>> GetDataScopeTypeList();
        List<Core.EnumEntry<Core.DataEntityType, int>> GetDataEntityTypeList();

        #endregion

        #region SystemModule

        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="sortFilter">过滤、排序</param>
        /// <returns></returns>
        QueryResult<SystemModuleDto> GetSystemModules(QueryCondition queryCondition);

        #endregion

        #region SystemFunction

        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="sortFilter">过滤、排序</param>
        /// <returns></returns>
        QueryResult<SystemFunctionDto> GetSystemFunctions(QueryCondition queryCondition);

        #endregion

        #region NavItem

        /// <summary>
        /// 创建菜单项目
        /// </summary>
        /// <param name="entity"></param>
        void CreateNavItem(NavItemDto entity);

        /// <summary>
        /// 更新菜单项目
        /// </summary>
        /// <param name="entity"></param>
        void UpdateNavItem(NavItemDto entity);

        /// <summary>
        /// 根据ID删除菜单项目
        /// </summary>
        /// <param name="id"></param>
        void DeleteNavItemByID(int id);

        /// <summary>
        /// 根据ID查询菜单项目
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        NavItemDto GetNavItemByID(int id);

        /// <summary>
        /// 根据菜单父级节点查询菜单列表
        /// </summary>
        /// <param name="parentItemID"></param>
        /// <returns></returns>
        IList<NavItemDto> GetNavItemListByParentId(int id);

        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="sortFilter">过滤、排序</param>
        /// <returns></returns>
        QueryResult<NavItemDto> GetNavItemList(QueryCondition queryCondition);

        /// <summary>
        /// 根据用户id及条件查询菜单项目列表
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="sortFilter"></param>
        /// <returns></returns>
        IList<NavItemDto> GetNavItemListByUserId(int id, string sysClient);


        #endregion

        #region OrderNoCfg

        List<Core.EnumEntry<Core.OrderType, int>> GetOrderTypeList();

        List<Core.EnumEntry<Core.OrderNoPeriod, int>> GetOrderNoPeriodList();

        void CreateOrderNoCfg(OrderNoCfgDto entity);

        void UpdateOrderNoCfg(OrderNoCfgDto entity);

        void DeleteOrderNoCfgByID(int id);

        OrderNoCfgDto GetOrderNoCfgByID(int id);

        QueryResult<OrderNoCfgDto> GetOrderNoCfgList(QueryCondition queryCondition);

        string GetOrderNo(int orderType);

        IList<string> GetOrderNos(int orderType, int count);

        #endregion

        #region Log

        Task<List<LogNameKeyValueDto>> GetLogLevel();

        Task<List<LogCategoryDto>> GetLogCategoryTree(string logType);

        Task<QueryResult<LogDto>> GetSystemLogList(QueryCondition condition);

        Task<QueryResult<LogDto>> GetDataAcqLogList(QueryCondition condition);

        #endregion

        #region Dictionary 用户字典

        int CreateDictionaryIndex(DictionaryIndexDto entity);

        void UpdateDictionaryIndex(DictionaryIndexDto entity);

        void DeleteDictionaryIndexById(int id);

        DictionaryIndexDto GetDictionaryIndexById(int id);

        IList<DictionaryIndexDto> GetDictionaryIndexList();

        QueryResult<DictionaryIndexDto> GetDictionaryIndexQueryList(QueryCondition queryCondition);

        int CreateDictionary(DictionaryDto entity);

        void UpdateDictionary(DictionaryDto entity);

        void DeleteDictionaryById(int id);

        DictionaryDto GetDictionaryById(int id);

        QueryResult<DictionaryDto> GetDictionaryList(QueryCondition queryCondition);

        #endregion

        #region Question

        int CreateQuestion(QuestionDto entity);

        QueryResult<QuestionDto> GetQuestionList(QueryCondition queryCondition);

        QuestionDto GetQuestionById(int questionId);

        void SetQuestionPublic(int questionId, bool isPublic);

        void EnableQuestion(int questionId);

        void DisableQuestion(int questionId);

        void AttendQuestion(int questionId, int userId);

        void CancelAttendQuestion(int questionId, int userId);

        int CreateAnswer(AnswerDto entity);

        void DeleteAnswerById(int answerId, int userId);

        void SetAnswerStandard(int answerId, bool isStandardAnswer);

        #endregion
    }
}
