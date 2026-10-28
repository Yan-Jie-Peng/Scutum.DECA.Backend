using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IIoT;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 系统字典接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SystemMgmt")]
    public class SystemMgmtController : ControllerBase
    {
        private readonly ISystemMgmtService _Service;
        private readonly DataSupervisor _DataSupervisor;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public SystemMgmtController(ISystemMgmtService service, DataSupervisor dataSupervisor)
        {
            _Service = service;
            _DataSupervisor = dataSupervisor;
        }

        #region User

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="entity">用户实体</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<int> CreateUser(UserDto entity)
        {
            var result = _Service.CreateUser(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑用户
        /// </summary>
        /// <param name="entity">用户实体</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateUser(UserDto entity)
        {
            _Service.UpdateUser(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteUserById(int id)
        {
            _Service.DeleteUserById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 停用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DisableUserById(int id)
        {
            _Service.DisableUser(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 启用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult EnableUserById(int id)
        {
            _Service.EnableUser(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<UserDto> GetUserById(int id)
        {
            var result = _Service.GetUserById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据编码查询用户
        /// </summary>
        /// <param name="code">用户编码</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<UserDto> GetUserByCode(string code)
        {
            var result = _Service.GetUserByCode(code);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 条件查询用户
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<UserDto>> GetUserList(QueryCondition queryCondition)
        {
            var result = _Service.GetUserList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="userCode">支持用户编码/手机号码/邮箱</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<UserLoginDto> Login(string userCode, string password)
        {
            var result = _Service.Login(userCode, password);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="oldPwd">旧密码</param>
        /// <param name="newPwd">新密码</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult ChangePassword(int id, string oldPwd, string newPwd)
        {
            _Service.ChangePassword(id, oldPwd, newPwd);
            return ExecResult.Success();
        }

        /// <summary>
        /// 重置密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="defaultPwd">默认密码</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult ResetPassword(int id, string defaultPwd)
        {
            _Service.ResetPassword(id, defaultPwd);
            return ExecResult.Success();
        }

        #endregion

        #region Role

        /// <summary>
        /// 创建角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<int> CreateRole(RoleDto entity)
        {
            var result = _Service.CreateRole(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateRole(RoleDto entity)
        {
            _Service.UpdateRole(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteRoleById(int id)
        {
            _Service.DeleteRoleByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询角色
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<RoleDto> GetRoleById(int id)
        {
            var result = _Service.GetRoleByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 条件查询角色
        /// </summary>
        /// <param name="queryCondition">过滤、排序、分页</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<RoleDto>> GetRoleList(QueryCondition queryCondition)
        {
            var result = _Service.GetRoleList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Acl

        /// <summary>
        /// 获取所有系统访问者，包括用户和角色
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<IList<VisitorDto>> GetVisitors()
        {
            var result = _Service.GetVisitors();
            return ExecResult.Success(result);

        }

        /// <summary>
        /// 设置访问者权限
        /// </summary>
        /// <param name="visitorType">访问类型</param>
        /// <param name="visitorId">访问者ID</param>
        /// <param name="rights">权限集合</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult SetSystemFunctionPermission(string visitorType, int visitorId, List<AclDto> rights)
        {
            _Service.SetSystemFunctionPermission(visitorType, visitorId, rights);
            return ExecResult.Success();
        }

        /// <summary>
        /// 获取访问者权限
        /// </summary>
        /// <param name="visitorType">访问类型</param>
        /// <param name="visitorId">访问者ID</param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<IList<AclSystemFunctionDto>> GetSystemFunctionPermission(string visitorType, int visitorId)
        {
            var result = _Service.GetSystemFunctionPermission(visitorType, visitorId);
            return ExecResult.Success(result);

        }

        [HttpPost]
        public ExecResult SetDataPermission(List<RoleDataRightDto> rights, int roleId)
        {
            _Service.SetDataPermission(rights, roleId);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult<IList<RoleDataRightDto>> GetDataPermissionByRoleId(int roleId)
        {
            var result = _Service.GetDataPermissionByRoleId(roleId);
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<IList<RoleDataRightDto>> GetDataPermissionByUserId(int userId)
        {
            var result = _Service.GetDataPermissionByUserId(userId);
            return ExecResult.Success(result);
        }
        #endregion

        #region SystemDictionary

        /// <summary>
        /// 根据类型查询系统字典
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<IList<SystemDictionaryDto>> GetDictionaryByEnumType(string type)
        {
            var result = _Service.GetDictionaryByEnumType(type);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询ValueType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.ValueType, int>>> GetValueTypeList()
        {
            var result = _Service.GetValueTypeList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询RwType列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.RwType, int>>> GetRwTypeList()
        {
            var result = _Service.GetRwTypeList();
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.DataScopeType, int>>> GetDataScopeTypeList()
        {
            var result = _Service.GetDataScopeTypeList();
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.DataEntityType, int>>> GetDataEntityTypeList()
        {
            var result = _Service.GetDataEntityTypeList();
            return ExecResult.Success(result);
        }

        #endregion

        #region SystemSetting

        /// <summary>
        /// �޸�
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult SetSystemSetting(SystemSettingDto entity)
        {
            _Service.SetSystemSetting(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// ����ID��ѯ
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<SystemSettingDto> GetSystemSettingByID(int id)
        {
            var result = _Service.GetSystemSettingByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// ������ѯ
        /// </summary>
        /// <param name="queryCondition">���ˡ����򡢷�ҳ</param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SystemSettingDto>> GetList(QueryCondition queryCondition)
        {
            var result = _Service.GetSystemSettingList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region SystemModule

        /// <summary>
        /// 获取系统模块
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SystemModuleDto>> GetSystemModules(QueryCondition queryCondition)
        {
            var result = _Service.GetSystemModules(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region SystemFunction

        /// <summary>
        /// 获取系统功能
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<SystemFunctionDto>> GetSystemFunctions(QueryCondition queryCondition)
        {
            var result = _Service.GetSystemFunctions(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region NavItem

        /// <summary>
        /// 创建菜单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateNavItem(NavItemDto entity)
        {
            _Service.CreateNavItem(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑菜单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateNavItem(NavItemDto entity)
        {
            _Service.UpdateNavItem(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteNavItemById(int id)
        {
            _Service.DeleteNavItemByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询菜单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<NavItemDto> GetNavItemById(int id)
        {
            var result = _Service.GetNavItemByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取菜单列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<NavItemDto>> GetNavItemList(QueryCondition queryCondition)
        {
            var result = _Service.GetNavItemList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据用户ID获取菜单列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="systemClient"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<IList<NavItemDto>> GetNavItemListByUserId(int id, string systemClient)
        {
            var result = _Service.GetNavItemListByUserId(id, systemClient);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据父类ID获取菜单列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<IList<NavItemDto>> GetNavItemListByParentId(int id)
        {
            var result = _Service.GetNavItemListByParentId(id);
            return ExecResult.Success(result);
        }

        #endregion

        #region OrderNoCfg

        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.OrderType, int>>> GetOrderTypeList()
        {
            var result = _Service.GetOrderTypeList();
            return ExecResult.Success(result);
        }

        [HttpPost]
        public ExecResult<List<Core.EnumEntry<Core.OrderNoPeriod, int>>> GetOrderNoPeriodList()
        {
            var result = _Service.GetOrderNoPeriodList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建编码规则
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreateOrderNoCfg(OrderNoCfgDto entity)
        {
            _Service.CreateOrderNoCfg(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑编码规则
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdateOrderNoCfg(OrderNoCfgDto entity)
        {
            _Service.UpdateOrderNoCfg(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除编码规则
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeleteOrderNoCfgById(int id)
        {
            _Service.DeleteOrderNoCfgByID(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID获取编码规则
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<OrderNoCfgDto> GetOrderNoCfgById(int id)
        {
            var result = _Service.GetOrderNoCfgByID(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询编码规则列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<QueryResult<OrderNoCfgDto>> GetOrderNoCfgList(QueryCondition queryCondition)
        {
            var result = _Service.GetOrderNoCfgList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 生成编码
        /// </summary>
        /// <param name="orderType"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<string> GetOrderNo(int orderType)
        {
            var result = _Service.GetOrderNo(orderType);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 批量生成编码
        /// </summary>
        /// <param name="orderType"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<IList<string>> GetOrderNos(int orderType, int count)
        {
            var results = _Service.GetOrderNos(orderType, count);
            return ExecResult.Success(results);
        }
        #endregion

        #region Log

        /// <summary>
        /// 获取Log等级
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExecResult<List<LogNameKeyValueDto>>> GetLogLevel()
        {
            var result = await _Service.GetLogLevel();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据Log类型获取Log类别树
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ExecResult<List<LogCategoryDto>>> GetLogCategoryTree(string logType)
        {
            var result = await _Service.GetLogCategoryTree(logType);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询系统日志列表
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExecResult<QueryResult<LogDto>>> GetSystemLogList(QueryCondition condition)
        {
            var result = await _Service.GetSystemLogList(condition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询数采日志列表
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExecResult<QueryResult<LogDto>>> GetDataAcqLogList(QueryCondition condition)
        {
            var result = await _Service.GetDataAcqLogList(condition);
            return ExecResult.Success(result);
        }

        #endregion

        #region DataDaqMonitor

        /// <summary>
        /// 获取数据监控
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<DataAcqMonitorDto> GetDataDaqMonitor()
        {
            var result = DataPool.Instance.DaqMonitor;
            result.PendingTagCount = DataPool.Instance.PendingTagQueue.Count;
            result.BufferTagCount = DataPool.Instance.BufferTagQueue.Count();
            result.OriginalTagCount_IO = DataPool.Instance.OriginalTagList.Where(m => m.TagType == 1100).Count();
            result.OriginalTagCount_Sys = DataPool.Instance.OriginalTagList.Where(m => m.TagType == 1110).Count();
            result.OriginalTagCount_User = DataPool.Instance.OriginalTagList.Where(m => m.TagType == 1120).Count();
            result.OriginalTagCount_Cal = DataPool.Instance.OriginalTagList.Where(m => m.TagType == 1130).Count();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 重启数据监控
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult RestartDataDaqService()
        {
            _DataSupervisor.Shutdown();
            _DataSupervisor.Startup();
            return ExecResult.Success();
        }

        #endregion

        #region Dictionary 用户字典

        /// <summary>
        /// 创建字典分类
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreateDictionaryIndex(DictionaryIndexDto entity)
        {
            var result = _Service.CreateDictionaryIndex(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑字典分类
        /// </summary>
        [HttpPost]
        public ExecResult UpdateDictionaryIndex(DictionaryIndexDto entity)
        {
            _Service.UpdateDictionaryIndex(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除字典分类（存在关联字典项时禁止删除）
        /// </summary>
        [HttpGet]
        public ExecResult DeleteDictionaryIndexById(int id)
        {
            _Service.DeleteDictionaryIndexById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询字典分类（含下属字典项）
        /// </summary>
        [HttpGet]
        public ExecResult<DictionaryIndexDto> GetDictionaryIndexById(int id)
        {
            var result = _Service.GetDictionaryIndexById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询全部字典分类（含下属字典项）
        /// </summary>
        [HttpGet]
        public ExecResult<IList<DictionaryIndexDto>> GetDictionaryIndexList()
        {
            var result = _Service.GetDictionaryIndexList();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 条件查询字典分类列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<DictionaryIndexDto>> GetDictionaryIndexQueryList(QueryCondition queryCondition)
        {
            var result = _Service.GetDictionaryIndexQueryList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 创建字典项
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreateDictionary(DictionaryDto entity)
        {
            var result = _Service.CreateDictionary(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 编辑字典项
        /// </summary>
        [HttpPost]
        public ExecResult UpdateDictionary(DictionaryDto entity)
        {
            _Service.UpdateDictionary(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除字典项
        /// </summary>
        [HttpGet]
        public ExecResult DeleteDictionaryById(int id)
        {
            _Service.DeleteDictionaryById(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询字典项
        /// </summary>
        [HttpGet]
        public ExecResult<DictionaryDto> GetDictionaryById(int id)
        {
            var result = _Service.GetDictionaryById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 条件查询字典项列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<DictionaryDto>> GetDictionaryList(QueryCondition queryCondition)
        {
            var result = _Service.GetDictionaryList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        #region Question

        /// <summary>
        /// 发布问题
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreateQuestion(QuestionDto entity)
        {
            var result = _Service.CreateQuestion(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 条件查询问题列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<QuestionDto>> GetQuestionList(QueryCondition queryCondition)
        {
            var result = _Service.GetQuestionList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 根据ID查询问题详情
        /// </summary>
        [HttpGet]
        public ExecResult<QuestionDto> GetQuestionById(int id)
        {
            var result = _Service.GetQuestionById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 设置问题公开状态
        /// </summary>
        [HttpGet]
        public ExecResult SetQuestionPublic(int id, bool isPublic)
        {
            _Service.SetQuestionPublic(id, isPublic);
            return ExecResult.Success();
        }

        /// <summary>
        /// 启用问题
        /// </summary>
        [HttpGet]
        public ExecResult EnableQuestionById(int id)
        {
            _Service.EnableQuestion(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 停用问题（逻辑删除）
        /// </summary>
        [HttpGet]
        public ExecResult DisableQuestionById(int id)
        {
            _Service.DisableQuestion(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 关注问题
        /// </summary>
        [HttpGet]
        public ExecResult AttendQuestion(int questionId, int userId)
        {
            _Service.AttendQuestion(questionId, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 取消关注问题
        /// </summary>
        [HttpGet]
        public ExecResult CancelAttendQuestion(int questionId, int userId)
        {
            _Service.CancelAttendQuestion(questionId, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 回复问题
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreateAnswer(AnswerDto entity)
        {
            var result = _Service.CreateAnswer(entity);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 删除自己的回复（逻辑删除）
        /// </summary>
        [HttpGet]
        public ExecResult DeleteAnswerById(int id, int userId)
        {
            _Service.DeleteAnswerById(id, userId);
            return ExecResult.Success();
        }

        /// <summary>
        /// 设置/取消标准答案（同一问题仅允许一条标准答案）
        /// </summary>
        [HttpGet]
        public ExecResult SetAnswerStandard(int id, bool isStandardAnswer)
        {
            _Service.SetAnswerStandard(id, isStandardAnswer);
            return ExecResult.Success();
        }

        #endregion
    }
}
